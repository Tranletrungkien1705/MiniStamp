using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Controllers;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

// Calls the real controller and native EF query, but NEVER the native QR/PIN generator.
public class BatchCreateScopeTests
{
    public class GenerationProbe : DispatchProxy
    {
        public int Calls { get; private set; }
        public StampBatch? Batch { get; private set; }
        public int Quantity { get; private set; }
        protected override object? Invoke(MethodInfo? method, object?[]? args)
        {
            if (method?.Name != nameof(IStampService.GenerateBatchAsync) || args is null)
                throw new InvalidOperationException("Unexpected service call");
            Calls++;
            Batch = Assert.IsType<StampBatch>(args[0]);
            Quantity = Assert.IsType<int>(args[1]);
            return Task.FromResult(777);
        }
    }

    [Theory]
    [InlineData("same", true)]
    [InlineData("foreign", false)]
    [InlineData("missing", false)]
    [InlineData("empty", false)]
    [InlineData("unregistered-org", false)]
    [InlineData("context-mismatch", false)]
    [InlineData("zero", false)]
    public async Task ExactNativeProductBoundaryBeforeGenerator(string scenario, bool allowed)
    {
        using var conn = new SqliteConnection("DataSource=:memory:");
        await conn.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var a = Guid.Parse("10000000-0000-0000-0000-000000000001");
        var b = Guid.Parse("10000000-0000-0000-0000-000000000002");
        var ghost = Guid.Parse("10000000-0000-0000-0000-000000000003");
        AppDbContext New(Guid id) => new(options, new TenantContext { OrgId = id });
        int sameId, foreignId, ghostId;
        await using (var db = New(a))
        {
            await db.Database.EnsureCreatedAsync();
            db.Orgs.AddRange(new Org { Id = a, Name = "FX-A", ApiKey = "FX-KEY-A" }, new Org { Id = b, Name = "FX-B", ApiKey = "FX-KEY-B" });
            var product = new Product { Code = "FX-P", Name = "FX A product" };
            db.Products.Add(product);
            await db.SaveChangesAsync();
            sameId = product.Id;
            Assert.Equal(new[] { nameof(Product.Id) }, db.Model.FindEntityType(typeof(Product))!.FindPrimaryKey()!.Properties.Select(x => x.Name).ToArray());
        }
        await using (var db = New(b))
        {
            var product = new Product { Code = "FX-P", Name = "FX B product" };
            db.Products.Add(product); await db.SaveChangesAsync(); foreignId = product.Id;
        }
        await using (var db = New(ghost))
        {
            var product = new Product { Code = "FX-P", Name = "FX no-org product" };
            db.Products.Add(product); await db.SaveChangesAsync(); ghostId = product.Id;
        }
        Assert.NotEqual(sameId, foreignId);
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "PRAGMA query_only=ON"; await cmd.ExecuteNonQueryAsync();
        cmd.CommandText = "SELECT total_changes()";
        var start = Convert.ToInt64(await cmd.ExecuteScalarAsync());
        var tenant = new TenantContext { OrgId = scenario == "empty" ? Guid.Empty : scenario == "unregistered-org" ? ghost : a };
        await using var current = new AppDbContext(options, tenant);
        if (scenario == "context-mismatch") tenant.OrgId = b;
        var selected = scenario switch { "foreign" => foreignId, "missing" => int.MaxValue, "unregistered-org" => ghostId, "context-mismatch" => foreignId, "zero" => 0, _ => sameId };
        var service = DispatchProxy.Create<IStampService, GenerationProbe>();
        var probe = (GenerationProbe)(object)service;
        var controller = new ApiV1Controller(service, null!, current, null!, tenant);
        var req = new BatchReq { ProductId = selected, LotNo = "FX-LOT", MfgDate = new DateTime(2026, 12, 31), Quantity = 17 };
        var result = await controller.Generate(req);
        if (allowed)
        {
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(777, ok.Value!.GetType().GetProperty("id")!.GetValue(ok.Value));
            Assert.Equal(1, probe.Calls);
            Assert.Equal(selected, probe.Batch!.ProductId);
            Assert.Equal(req.LotNo, probe.Batch.LotNo);
            Assert.Equal(req.MfgDate, probe.Batch.MfgDate);
            Assert.Empty(probe.Batch.Stamps);
            Assert.Equal(17, probe.Quantity);
        }
        else
        {
            Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(0, probe.Calls);
        }
        Assert.Equal(0, await current.Stamps.IgnoreQueryFilters().CountAsync());
        Assert.Equal(0, await current.Batches.IgnoreQueryFilters().CountAsync());
        Assert.Equal(start, Convert.ToInt64(await cmd.ExecuteScalarAsync()));
    }
}
