using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;
using MstCTE = MiniStamp.Models.MstCte;
using MstKDE = MiniStamp.Models.MstKde;
using CTEKDE = MiniStamp.Models.CteKde;

namespace MiniStamp.Tests;

public class TurboBWave4Tests
{
    private static (AppDbContext db, ITurboBWave4Service w4, ITurboBWave3Service w3, SqliteConnection conn) NewEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        var core = new InBrandBizService(db);
        return (db, new TurboBWave4Service(db), new TurboBWave3Service(db, core), conn);
    }

    // ── 1. Invoice_Invoice/1VAT ──────────────────────────────────────────────
    [Fact]
    public async Task Invoice1Vat_CreateAndGuard_AppliesSingleVatRate()
    {
        var (_, w4, _, conn) = NewEnv(); using (conn)
        {
            var badEmpty = await w4.Create1VatInvoiceAsync(new InvoiceInvoice { InvoiceCode = "INV1V-EMPTY" }, new());
            Assert.False(badEmpty.Ok);
            Assert.Equal("ErridNTVAN.Invoice_Invoice_SaveX_Input_InvoiceDtlTblNotFound", badEmpty.ErrorCode);

            var created = await w4.Create1VatInvoiceAsync(
                new InvoiceInvoice { InvoiceCode = "INV1V-01", CustomerNNTName = "Công ty A", CustomerMST = "0105556667", FlagChange = "1" },
                new List<InvoiceInvoiceDtl>
                {
                    new() { SpecCode = "SP01", SpecName = "Hàng 1", Qty = 2, UnitPrice = 100000, VATRate = 10 },
                    new() { SpecCode = "SP02", SpecName = "Hàng 2", Qty = 1, UnitPrice = 50000, VATRate = 5 } // 1VAT áp chung mức dòng đầu (10%)
                });
            Assert.True(created.Ok);
            Assert.Equal("1VAT", created.Data.Invoice.itg_VATType);
            Assert.Equal(250000m, created.Data.Invoice.TotalValInvoice);
            Assert.Equal(25000m, created.Data.Invoice.TotalValVAT);
            Assert.Equal(275000m, created.Data.Invoice.TotalValPmt);

            var dup = await w4.Create1VatInvoiceAsync(
                new InvoiceInvoice { InvoiceCode = "INV1V-01" },
                new List<InvoiceInvoiceDtl> { new() { SpecCode = "SP01", Qty = 1, UnitPrice = 1000 } });
            Assert.False(dup.Ok);
            Assert.Equal("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceExist", dup.ErrorCode);
        }
    }

    // ── 2. Home/About (Rpt_InvoiceForDashboard) ──────────────────────────────
    [Fact]
    public async Task DashboardAbout_UpsertAndQuery()
    {
        var (_, w4, _, conn) = NewEnv(); using (conn)
        {
            var bad = await w4.UpsertDashboardRowAsync(new RptInvoiceForDashboard { MST = "", ReportType = "InvoiceInvoiceDate" });
            Assert.False(bad.Ok);
            Assert.Equal("ErridInBrand.Mst_NNT_Create_InvalidNNTCode", bad.ErrorCode);

            var ok = await w4.UpsertDashboardRowAsync(new RptInvoiceForDashboard
            {
                MST = "0106881234", ReportType = "InvoiceLicense", TotalQty = 5000, TotalQtyIssued = 2000, TotalQtyUsed = 300
            });
            Assert.True(ok.Ok);
            Assert.Equal(4700m, ok.Data!.QtyRemain);

            var rows = await w4.GetDashboardAboutAsync("0106881234");
            Assert.Single(rows);
        }
    }

    // ── 3. Home/Contact (ContactInquiry) ─────────────────────────────────────
    [Fact]
    public async Task ContactInquiry_CrudPartialPutAndGuard()
    {
        var (_, w4, _, conn) = NewEnv(); using (conn)
        {
            var badEmail = await w4.CreateContactInquiryAsync(new ContactInquiry { FullName = "An", Email = "invalid-email", Message = "Test" });
            Assert.False(badEmail.Ok);
            Assert.Equal("ErridNTVAN.Mst_CustomerNNT_Create_InvalidContactEmail", badEmail.ErrorCode);

            var created = await w4.CreateContactInquiryAsync(new ContactInquiry
            {
                InquiryCode = "CT-W4-01", FullName = "Nguyễn An", Email = "an@example.com",
                Subject = "Hỗ trợ CKS", Message = "Cần hỗ trợ ký số", Phone = "0901234567"
            });
            Assert.True(created.Ok);

            // Partial PUT giữ nguyên Phone & Message
            var upd = await w4.UpdateContactInquiryAsync(created.Data!.Id, new ContactInquiryPatch { Status = "RESOLVED" });
            Assert.True(upd.Ok);
            Assert.Equal("0901234567", upd.Data!.Phone);
            Assert.Equal("RESOLVED", upd.Data.Status);
            Assert.True((await w4.DeleteContactInquiryAsync(created.Data.Id)).Ok);
        }
    }

    // ── 4 & 5. Register/Active & Register/ActiveAccount ──────────────────────
    [Fact]
    public async Task RegisterActive_And_ActiveAccount_GuardsAndActivation()
    {
        var (db, w4, _, conn) = NewEnv(); using (conn)
        {
            var badMst = await w4.ActivateMstAsync("9999999999");
            Assert.False(badMst.Ok);
            Assert.Equal("ErridInBrand.Mst_NNT_CheckDB_NNTNotFound", badMst.ErrorCode);

            db.MstNNTs.Add(new MstNNT { MST = "0109998887", NNTFullName = "Cty W4", RegisterStatus = "PENDING", FlagActive = "0" });
            db.SysUsers.Add(new SysUser { UserCode = "u@w4.vn", UserName = "User W4", MST = "0109998887", NetworkID = "NET001", UUID = "UUID-W4-1", FlagActive = "0" });
            await db.SaveChangesAsync();

            var okMst = await w4.ActivateMstAsync("0109998887");
            Assert.True(okMst.Ok);
            Assert.Equal("APPROVE", okMst.Data!.RegisterStatus);
            Assert.Equal("1", okMst.Data.FlagActive);

            var badUuid = await w4.ActivateAccountAsync("UUID-NOPE", "NET001");
            Assert.False(badUuid.Ok);
            Assert.Equal("ErridInBrand.Sys_User_CheckDB_UserCodeNotFound", badUuid.ErrorCode);

            db.SysUsers.Add(new SysUser { UserCode = "u2@w4.vn", UserName = "User 2", NetworkID = "NET001", UUID = "UUID-W4-2", FlagActive = "0" });
            await db.SaveChangesAsync();
            var okUser = await w4.ActivateAccountAsync("UUID-W4-2", "NET001");
            Assert.True(okUser.Ok);
            Assert.Equal("1", okUser.Data!.FlagActive);
        }
    }

    // ── 6. Invoice_Invoice/AddCustomerNNT ────────────────────────────────────
    [Fact]
    public async Task CustomerNNT_CrudPartialPutAndGuards()
    {
        var (_, w4, _, conn) = NewEnv(); using (conn)
        {
            var badCode = await w4.CreateCustomerNNTAsync(new MstCustomerNNT { CustomerNNTCode = "", CustomerNNTName = "Cty", CustomerNNTType = "TOCHUC", ContactEmail = "a@b.vn" });
            Assert.False(badCode.Ok);
            Assert.Equal("ErridNTVAN.Mst_CustomerNNT_Create_InvalidCustomerNNTCode", badCode.ErrorCode);

            var badEmail = await w4.CreateCustomerNNTAsync(new MstCustomerNNT { CustomerNNTCode = "KH01", CustomerNNTName = "Cty", CustomerNNTType = "TOCHUC", ContactEmail = "bad" });
            Assert.False(badEmail.Ok);
            Assert.Equal("ErridNTVAN.Mst_CustomerNNT_Create_InvalidContactEmail", badEmail.ErrorCode);

            var c = await w4.CreateCustomerNNTAsync(new MstCustomerNNT
            {
                CustomerNNTCode = "KHNNT-T1", MST = "0106881234", CustomerNNTName = "Khách hàng Test",
                CustomerNNTType = "TOCHUC", ContactEmail = "kh@test.vn", CustomerNNTAddress = "Hà Nội", BankName = "VCB"
            });
            Assert.True(c.Ok);

            var upd = await w4.UpdateCustomerNNTAsync(c.Data!.Id, new MstCustomerNNTPatch { CustomerNNTName = "Khách hàng Đã Sửa" });
            Assert.True(upd.Ok);
            Assert.Equal("VCB", upd.Data!.BankName);
            Assert.Equal("Khách hàng Đã Sửa", upd.Data.CustomerNNTName);
            Assert.True((await w4.DeleteCustomerNNTAsync(c.Data.Id)).Ok);
        }
    }

    // ── 7. Mst_NNT/CKS ───────────────────────────────────────────────────────
    [Fact]
    public async Task NntCks_BuildXmlAndSignSubmit()
    {
        var (db, w4, _, conn) = NewEnv(); using (conn)
        {
            var badXml = await w4.BuildStopServiceXmlAsync("0000000000", "1", "test");
            Assert.False(badXml.Ok);
            Assert.Equal("ErridInBrand.Mst_NNT_CheckDB_NNTNotFound", badXml.ErrorCode);

            db.MstNNTs.Add(new MstNNT { MST = "0106881234", NNTFullName = "Supe Lâm Thao", mgt_GovTaxName = "Cục Thuế Phú Thọ", FlagActive = "1" });
            await db.SaveChangesAsync();

            var xml = await w4.BuildStopServiceXmlAsync("0106881234", "2", "Chuyển đổi nhà cung cấp");
            Assert.True(xml.Ok);
            Assert.Contains("03-ĐK/T-VAN", xml.Data);

            var sub = await w4.SignAndSubmitCksStopServiceAsync(new CksSignSubmitRequest
            {
                MST = "0106881234", ServiceStopReason = "2", ServiceStopDetails = "Chuyển đổi nhà cung cấp", FlagKKTDT = "1"
            });
            Assert.True(sub.Ok);
            Assert.Equal("SIGNED_SUBMITTED", sub.Data!.ServiceStopStatus);
            Assert.Contains("<TDonDKyNgungTVAN", sub.Data.StopServiceSignedXml);
        }
    }

    // ── 8 & 9. Ord_OrderTemp & Temp_PrintTemp ────────────────────────────────
    [Fact]
    public async Task OrderTemp_And_PrintTemp_SearchAddAndDeleteMulti()
    {
        var (db, w4, _, conn) = NewEnv(); using (conn)
        {
            db.PrintTemps.AddRange(
                new TempPrintTemp { PrintTempCode = "TMP.A", PrintTempName = "Tem A", t_mpf_UPSell = 500, FlagActive = "1", PrintTempStatus = "PENDING" },
                new TempPrintTemp { PrintTempCode = "TMP.B", PrintTempName = "Tem B", t_mpf_UPSell = 700, FlagActive = "1", PrintTempStatus = "APPROVE" });
            await db.SaveChangesAsync();

            var found = await w4.SearchOrderPrintTempsAsync("Tem A", null);
            Assert.Single(found);

            var item = await w4.AddOrderTempItemAsync(new OrdOrderTempItem { OrderTempNo = "OT-1", PrintTempCode = "TMP.A", QtyOrd = 100 });
            Assert.True(item.Ok);
            Assert.Equal(50000m, item.Data!.TPAppr);

            var updItem = await w4.UpdateOrderTempItemAsync(item.Data.Id, new OrdOrderTempItemPatch { QtyOrd = 200, UPDc = 50 });
            Assert.True(updItem.Ok);
            Assert.Equal(90000m, updItem.Data!.TPAppr);

            // Guard: không được xóa mẫu APPROVE
            var badDel = await w4.DeleteMultiPrintTempsAsync(new[] { "TMP.B" });
            Assert.False(badDel.Ok);
            Assert.Equal("ErridInBrand.Temp_PrintTemp_SaveX_StatusNotMatched", badDel.ErrorCode);

            var okDel = await w4.DeleteMultiPrintTempsAsync(new[] { "TMP.A" });
            Assert.True(okDel.Ok);
            Assert.Equal(1, okDel.Data);
        }
    }

    // ── 10, 11, 12. Mst_CTE, Mst_KDE, CTE_KDE, Event_Event ───────────────────
    [Fact]
    public async Task MstCte_CteKde_And_Event_FullLifecycleAndGuards()
    {
        var (_, w4, _, conn) = NewEnv(); using (conn)
        {
            var cte = await w4.CreateMstCTEAsync(new MstCTE { CTECode = "CTE.TEST", CTEDesc = "Kiểm tra KCS" });
            Assert.True(cte.Ok);

            await w4.CreateMstKDEAsync(new MstKDE { KDECode = "KDE.LOT", KDEDesc = "Số lô", DataType = "TEXT" });
            await w4.CreateMstKDEAsync(new MstKDE { KDECode = "KDE.QTY", KDEDesc = "Số lượng", DataType = "NUMBER" });

            // Phải có ít nhất 1 FlagKey = "1"
            var noKey = await w4.SaveCteKdeMappingsAsync("CTE.TEST", new List<CteKdeMappingItem>
            {
                new() { KDECode = "KDE.LOT", FlagKey = "0" }
            });
            Assert.False(noKey.Ok);
            Assert.Equal("ErridInBrand.CTE_KDE_Save_MustHasAtLeastOneKeyPerCTE", noKey.ErrorCode);

            var mapOk = await w4.SaveCteKdeMappingsAsync("CTE.TEST", new List<CteKdeMappingItem>
            {
                new() { KDECode = "KDE.LOT", FlagKey = "1", FlagOSOrgView = "1" },
                new() { KDECode = "KDE.QTY", FlagKey = "0", FlagOSOrgView = "1" }
            });
            Assert.True(mapOk.Ok);

            // Bắt buộc nhập trường khóa KDE.LOT
            var missingKeyVal = await w4.SaveEventAsync(new EventSaveInput
            {
                Event = new EventEvent { EventNo = "EVT-T1", CTECode = "CTE.TEST" },
                Specs = new List<EventEventSpec> { new() { KDECode = "KDE.QTY", KDEValue = "100" } }
            });
            Assert.False(missingKeyVal.Ok);
            Assert.Equal("ErridInBrand.Event_Event_Save_KDEValueKeyNotAllowNullOrEmpty", missingKeyVal.ErrorCode);

            var evOk = await w4.SaveEventAsync(new EventSaveInput
            {
                Event = new EventEvent { EventNo = "EVT-T1", CTECode = "CTE.TEST", GLNOrgName = "Xưởng 1", Remark = "Ghi chú gốc" },
                Specs = new List<EventEventSpec>
                {
                    new() { KDECode = "KDE.LOT", KDEValue = "LOT-99" },
                    new() { KDECode = "KDE.QTY", KDEValue = "250" }
                }
            });
            Assert.True(evOk.Ok);

            // Partial PUT sự kiện giữ nguyên Remark
            var evPatch = await w4.UpdateEventAsync(evOk.Data.Event.Id, new EventPatch { GLNOrgName = "Xưởng 2" });
            Assert.True(evPatch.Ok);
            Assert.Equal("Ghi chú gốc", evPatch.Data.Event.Remark);

            // Không cho xóa CTE đang có sự kiện sử dụng
            var badDelCte = await w4.DeleteMstCTEAsync(cte.Data!.Id);
            Assert.False(badDelCte.Ok);
            Assert.Equal("ErridInBrand.Mst_CTE_DeleteX_CTECodeNotAllowDelete", badDelCte.ErrorCode);

            Assert.True((await w4.DeleteMultiEventsAsync(new[] { "EVT-T1" })).Ok);
            Assert.True((await w4.DeleteMstCTEAsync(cte.Data.Id)).Ok);
        }
    }

    // ── Audit Fix Queue Wave 3 (5 mục bắt buộc) ──────────────────────────────
    [Fact]
    public async Task Wave3AuditFixes_VnPayGuard_BuyPackagePaymentMethod_TempGroupUpdate_CopyAndCreate()
    {
        var (db, w4, w3, conn) = NewEnv(); using (conn)
        {
            // Mục 1: BuyPackage khi paymentMethod = "false" hoặc rỗng phải fallback "VNPAY"
            await w3.CreatePackageAsync(new OSInosPackage { PackageId = "PKG-W3", Name = "Gói W3", Price = 1000000, FlagActive = "1" });
            var orderRes = await w3.BuyPackageOrderAsync(new BuyPackageRequest
            {
                MST = "0106881234",
                PaymentMethod = "false",
                Packages = new() { new BuyPackageItemInput { PackageId = "PKG-W3", Qty = 1, FlagActive = "1" } }
            });
            Assert.True(orderRes.Ok);
            Assert.Equal("VNPAY", orderRes.Data!.PaymentMethod);

            // Mục 4: ProcessVnPayReturnAsync truyền orderNo không tồn tại -> 404, KHÔNG đánh PAID nhầm đơn khác!
            db.MstNNTs.Add(new MstNNT { MST = "0106881234", NNTFullName = "Lâm Thao", QtyLicense = 100 });
            await db.SaveChangesAsync();

            var notFoundTx = await w3.ProcessVnPayReturnAsync(new VnPayReturnInput
            {
                OrderNo = "ORD-KHONG-TON-TAI",
                vnp_ResponseCode = "00"
            }, "LICENSE_ADD");
            Assert.False(notFoundTx.Ok);
            Assert.Equal(404, notFoundTx.StatusCode);
            Assert.Equal("ErridNTVAN.WAS_OS_Inos_OrderService_CheckOrderStatus", notFoundTx.ErrorCode);

            var untouchedOrder = await db.InosLicOrders.AsNoTracking().FirstAsync(o => o.OrderNo == orderRes.Data.OrderNo);
            Assert.Equal("PENDING", untouchedOrder.PaymentStatus);
            var untouchedNnt = await db.MstNNTs.AsNoTracking().FirstAsync(n => n.MST == "0106881234");
            Assert.Equal(100, untouchedNnt.QtyLicense);

            // Mục 4b: vnp_SecureHash = "INVALID" -> INVALID_SIG
            var invalidSig = await w3.ProcessVnPayReturnAsync(new VnPayReturnInput
            {
                OrderNo = orderRes.Data.OrderNo,
                vnp_ResponseCode = "00",
                vnp_SecureHash = "INVALID"
            }, "REGISTER");
            Assert.True(invalidSig.Ok);
            Assert.Equal("INVALID_SIG", invalidSig.Data.Tx.PaymentStatus);

            // Mục 3: UpdateInvoiceTempGroupAsync dùng mã lỗi Update & lưu đủ 5 cột custom field
            var tg = await w3.CreateInvoiceTempGroupAsync(
                new InvoiceTempGroup { InvoiceTGroupCode = "TGP.W3", MST = "0106881234", InvoiceTGroupName = "Mẫu W3", Spec_Prd_Type = "SPEC", VATType = "1VAT" },
                new List<InvoiceTempGroupField> { new() { DBFieldName = "MST", TCFType = "Master" } });
            Assert.True(tg.Ok);

            var badSpec = await w3.UpdateInvoiceTempGroupAsync(tg.Data.Group.Id, new InvoiceTempGroupPatch { Spec_Prd_Type = "WRONG" });
            Assert.False(badSpec.Ok);
            Assert.Equal("ErridNTVAN.Invoice_TempGroup_Update_InvalidSpec_Prd_Type", badSpec.ErrorCode);

            var updTg = await w3.UpdateInvoiceTempGroupAsync(tg.Data.Group.Id, new InvoiceTempGroupPatch
            {
                Fields = new List<InvoiceTempGroupField>
                {
                    new()
                    {
                        DBFieldName = "InvoiceCF1", TCFType = "Master", DBPhysicalType = "nvarchar(200)",
                        icf_InvoiceCustomFieldCode = "CF01", icf_InvoiceCustomFieldName = "Số hợp đồng",
                        idcf_InvoiceDtlCustomFieldCode = "DCF01", idcf_InvoiceDtlCustomFieldName = "Ghi chú dòng"
                    }
                }
            });
            Assert.True(updTg.Ok);
            Assert.Equal("nvarchar(200)", updTg.Data.Fields[0].DBPhysicalType);
            Assert.Equal("CF01", updTg.Data.Fields[0].icf_InvoiceCustomFieldCode);
            Assert.Equal("DCF01", updTg.Data.Fields[0].idcf_InvoiceDtlCustomFieldCode);

            // Mục 2: CopyAndCreate giữ SourceInvoiceCode = "INVOICEROOT" & cột AttachedDelFileSpec/ChangeBy
            var copyRes = await w3.CopyAndCreateInvoiceAsync(new InvoiceCopyCreateInput
            {
                SourceInvoiceCode = "INV_SRC_DUMMY",
                Invoice = new InvoiceInvoice
                {
                    InvoiceCode = "INV-W3-COPY", InvoiceDateUTC = "2026-12-05",
                    SourceInvoiceCode = "INVOICEROOT", AttachedDelFileSpec = "bbh.xml", ChangeBy = "admin"
                },
                Details = new List<InvoiceInvoiceDtl> { new() { SpecCode = "SP01", Qty = 1, UnitPrice = 10000, VATRate = 10 } }
            });
            Assert.True(copyRes.Ok);
            Assert.Equal("INVOICEROOT", copyRes.Data.Invoice.SourceInvoiceCode);

            // Audit W4 Fix 1 & 2 & 3:
            var badActMst = await w4.ActivateMstAsync("");
            Assert.False(badActMst.Ok);
            Assert.Equal("ErridInBrand.Mst_NNT_Create_InvalidNNTCode", badActMst.ErrorCode);

            var badXmlMst = await w4.BuildStopServiceXmlAsync("", "1", "Test");
            Assert.False(badXmlMst.Ok);
            Assert.Equal("ErridInBrand.Mst_NNT_Create_InvalidNNTCode", badXmlMst.ErrorCode);

            // Fix 2: UpdateEventAsync cập nhật sự kiện đã có không bị EventExist
            var cteRes = await w4.CreateMstCTEAsync(new MstCTE { CTECode = "CTE.W4.FIX", CTEDesc = "CTE Fix" });
            Assert.True(cteRes.Ok);
            await w4.CreateMstKDEAsync(new MstKDE { KDECode = "KDE.LIST1", KDEDesc = "List 1", DataType = "TEXT", FlagList = "1" });
            await w4.CreateMstKDEAsync(new MstKDE { KDECode = "KDE.LIST2", KDEDesc = "List 2", DataType = "TEXT", FlagList = "1" });
            await w4.CreateMstKDEAsync(new MstKDE { KDECode = "KDE.KEY1", KDEDesc = "Key 1", DataType = "TEXT", FlagList = "0" });

            // Fix 3: Tối đa 1 KDE FlagList=1 mỗi CTE
            var badMultiList = await w4.SaveCteKdeMappingsAsync("CTE.W4.FIX", new List<CteKdeMappingItem>
            {
                new() { KDECode = "KDE.KEY1", FlagKey = "1" },
                new() { KDECode = "KDE.LIST1", FlagKey = "0" },
                new() { KDECode = "KDE.LIST2", FlagKey = "0" }
            });
            Assert.False(badMultiList.Ok);
            Assert.Equal("ErridInBrand.CTE_KDE_Save_AllowOnlyOneListPerCTE", badMultiList.ErrorCode);

            var okMap = await w4.SaveCteKdeMappingsAsync("CTE.W4.FIX", new List<CteKdeMappingItem>
            {
                new() { KDECode = "KDE.KEY1", FlagKey = "1" },
                new() { KDECode = "KDE.LIST1", FlagKey = "0" }
            });
            Assert.True(okMap.Ok);

            var evCreated = await w4.SaveEventAsync(new EventSaveInput
            {
                Event = new EventEvent { EventNo = "EVT-W4-FIX-01", CTECode = "CTE.W4.FIX", GLNOrgName = "Kho A" },
                Specs = new List<EventEventSpec> { new() { KDECode = "KDE.KEY1", KDEValue = "VAL1" } }
            });
            Assert.True(evCreated.Ok);
            var evUpdated = await w4.UpdateEventAsync(evCreated.Data.Event.Id, new EventPatch
            {
                GLNOrgName = "Kho B",
                Specs = new List<EventEventSpec> { new() { KDECode = "KDE.KEY1", KDEValue = "VAL2" } }
            });
            Assert.True(evUpdated.Ok);
            Assert.Equal("Kho B", evUpdated.Data.Event.GLNOrgName);
            Assert.Equal("VAL2", evUpdated.Data.Specs.First(s => s.KDECode == "KDE.KEY1").KDEValue);
        }
    }
}
