using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;

namespace MiniStamp.Data;

/// <summary>
/// Nạp dữ liệu doanh nghiệp Việt Nam phong phú và idempotent (Wave 13):
/// 12+ sản phẩm, 10+ đại lý/khách hàng đa tỉnh thành, 8+ lô tem QR + kích hoạt bảo hành,
/// 8+ phiếu nhập/xuất kho, 6+ đơn đặt hàng tem đại lý, 10+ lịch sử quét GPS,
/// cùng kho Media CKFinder, 6 mẫu hóa đơn và nhật ký email.
/// </summary>
public static class Wave13RichSeeder
{
    /// <summary>Thực thi nạp dữ liệu mẫu phong phú an toàn trên cả SQLite và Neon PostgreSQL.</summary>
    public static async Task SeedAsync(AppDbContext db)
    {
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        // 1. Bổ sung Tỉnh/Thành & Quận/Huyện đa vùng
        var existingProv = (await db.MstProvinces.AsNoTracking().Select(x => x.ProvinceCode).ToListAsync()).ToHashSet();
        var moreProv = new[]
        {
            new MstProvince { ProvinceCode = "48", ProvinceName = "Thành phố Đà Nẵng", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
            new MstProvince { ProvinceCode = "92", ProvinceName = "Thành phố Cần Thơ", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
            new MstProvince { ProvinceCode = "31", ProvinceName = "Thành phố Hải Phòng", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
            new MstProvince { ProvinceCode = "40", ProvinceName = "Tỉnh Nghệ An", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
            new MstProvince { ProvinceCode = "74", ProvinceName = "Tỉnh Bình Dương", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
            new MstProvince { ProvinceCode = "56", ProvinceName = "Tỉnh Khánh Hòa", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
            new MstProvince { ProvinceCode = "66", ProvinceName = "Tỉnh Đắk Lắk", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
            new MstProvince { ProvinceCode = "17", ProvinceName = "Tỉnh Hòa Bình", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
        };
        var addProv = moreProv.Where(p => !existingProv.Contains(p.ProvinceCode)).ToList();
        if (addProv.Count > 0) { db.MstProvinces.AddRange(addProv); await db.SaveChangesAsync(); }

        var existingDist = (await db.MstDistricts.AsNoTracking().Select(x => x.DistrictCode).ToListAsync()).ToHashSet();
        var moreDist = new[]
        {
            new MstDistrict { DistrictCode = "492", ProvinceCode = "48", DistrictName = "Quận Hải Châu", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
            new MstDistrict { DistrictCode = "495", ProvinceCode = "48", DistrictName = "Quận Sơn Trà", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
            new MstDistrict { DistrictCode = "916", ProvinceCode = "92", DistrictName = "Quận Ninh Kiều", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
            new MstDistrict { DistrictCode = "303", ProvinceCode = "31", DistrictName = "Quận Hồng Bàng", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
            new MstDistrict { DistrictCode = "412", ProvinceCode = "40", DistrictName = "Thành phố Vinh", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
            new MstDistrict { DistrictCode = "718", ProvinceCode = "74", DistrictName = "TP Thủ Dầu Một", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
            new MstDistrict { DistrictCode = "568", ProvinceCode = "56", DistrictName = "TP Nha Trang", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
            new MstDistrict { DistrictCode = "643", ProvinceCode = "66", DistrictName = "TP Buôn Ma Thuột", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
        };
        var addDist = moreDist.Where(d => !existingDist.Contains(d.DistrictCode)).ToList();
        if (addDist.Count > 0) { db.MstDistricts.AddRange(addDist); await db.SaveChangesAsync(); }

        // 2. Bổ sung Sản phẩm (đủ 12+ sản phẩm)
        var existingProdCodes = (await db.Products.AsNoTracking().Select(x => x.Code).ToListAsync()).ToHashSet();
        var extraProducts = new (string Code, string Name, string Mfg, string Grp, string GrpName, string Brand, string Unit, decimal Buy, decimal Sell, int Warranty, string Origin)[]
        {
            ("SP004", "Gạo ST25 Ông Cua Đặc Sản 5kg", "DNTN Hồ Quang Trí", "GRP.NONGNGHIEP", "Nông sản đặc sản", "BR.ONGCUA", "BAO", 145000m, 195000m, 0, "Sóc Trăng, Việt Nam"),
            ("SP005", "Cà phê Chế Phin Trung Nguyên 500g", "Trung Nguyên Legend", "GRP.DOUONG", "Đồ uống", "BR.TRUNGNGUYEN", "HOP", 82000m, 118000m, 0, "Đắk Lắk, Việt Nam"),
            ("SP006", "Nước yến sào Khánh Hòa Sanest Hộp 6 lọ", "Yến sào Khánh Hòa", "GRP.DOUONG", "Đồ uống", "BR.SANEST", "HOP", 215000m, 275000m, 0, "Khánh Hòa, Việt Nam"),
            ("SP007", "Sơn ngoại thất Dulux Weathershield 18L", "AkzoNobel Việt Nam", "GRP.XAYDUNG", "Vật liệu xây dựng", "BR.DULUX", "THUNG", 2450000m, 3190000m, 60, "Bình Dương, Việt Nam"),
            ("SP008", "Dầu nhớt Petrolimex PLC Racer 4T 1L", "Petrolimex PLC", "GRP.PHUTUNG", "Dầu nhớt & Phụ tùng", "BR.PLC", "CHAI", 92000m, 135000m, 0, "Hải Phòng, Việt Nam"),
            ("SP009", "Sâm Ngọc Linh Kon Tum Viên nang 60V", "Sâm Ngọc Linh K5", "GRP.DUOCPHAM", "Thực phẩm bảo vệ sức khỏe", "BR.SNLK5", "HOP", 1850000m, 2490000m, 12, "Kon Tum, Việt Nam"),
            ("SP010", "Bình nóng lạnh Ariston Slim2 30L", "Ariston Thermo VN", "GRP.GIADUNG", "Điện gia dụng", "BR.ARISTON", "CAI", 2950000m, 3890000m, 36, "Bắc Ninh, Việt Nam"),
            ("SP011", "Mật ong rừng U Minh Hạ Nguyên chất 500ml", "HTX U Minh Hạ", "GRP.NONGNGHIEP", "Nông sản đặc sản", "BR.UMINH", "CHAI", 190000m, 260000m, 0, "Cà Mau, Việt Nam"),
            ("SP012", "Aptomat chống giật Sino RCBO 40A", "Sino Vanlock", "GRP.GIADUNG", "Điện gia dụng", "BR.SINO", "CAI", 165000m, 235000m, 24, "Hà Nội, Việt Nam"),
        };
        var addProds = new List<Product>();
        foreach (var (code, name, mfg, grp, grpName, brand, unit, buy, sell, war, origin) in extraProducts)
        {
            if (existingProdCodes.Contains(code)) continue;
            addProds.Add(new Product
            {
                Code = code, Name = name, Manufacturer = mfg, WarrantyMonths = war,
                Description = $"Sản phẩm dán tem QR chống giả {name}",
                OrgID = "ORG001", NetworkID = "NET001",
                ProductCode = "PRD." + code, ProductCodeBase = "PRD." + code, ProductCodeRoot = "PRD." + code,
                ProductLevelSys = "ROOTPRD", ProductCodeUser = code, ProductType = "PRODUCT",
                mpt_ProductType = "PRODUCT", mpt_ProductTypeName = "Hàng hóa",
                ProductGrpCode = grp, mpg_ProductGrpName = grpName,
                BrandCode = brand, mb_BrandName = mfg,
                ProductName = name, UnitCode = unit, ValConvert = 1m,
                VATRateCode = "VAT10", mvat_VATRate = 10m, UPBuy = buy, UPSell = sell,
                QtyMinSt = 20, QtyEffSt = 120, QtyMaxSt = 800,
                FlagSell = "1", FlagBuy = "1", FlagLot = "1", FlagSerial = war > 0 ? "1" : "0",
                FlagFG = "1", FlagProduct = "1", FlagActive = "1",
                ProductOrigin = origin, ProductStd = "TCVN / ISO 9001:2015",
                CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc, LogLUBy = "seed", LogLUDTimeUTC = nowUtc
            });
        }
        if (addProds.Count > 0) { db.Products.AddRange(addProds); await db.SaveChangesAsync(); }

        // 3. Bổ sung Đại lý / Khách hàng đa tỉnh thành (đủ 10+ bản ghi)
        var existingCustSys = (await db.Customers.AsNoTracking().Select(x => x.CustomerCodeSys).ToListAsync()).ToHashSet();
        var extraCustomers = new (string Code, string Name, string Prov, string ProvName, string Area, string AreaName, string Addr, string Phone, string Email, string Mst)[]
        {
            ("KH004", "Nhà phân phối Miền Trung Hoàng Gia", "48", "Thành phố Đà Nẵng", "MT", "Miền Trung", "124 Nguyễn Văn Linh, Hải Châu, Đà Nẵng", "02363881122", "hoanggia.dn@gmail.com", "0401234567"),
            ("KH005", "Công ty CP Nông sản Đồng Bằng Tây Đô", "92", "Thành phố Cần Thơ", "MN", "Miền Nam", "56 Đường 30/4, Ninh Kiều, Cần Thơ", "02923819900", "taydo.ct@gmail.com", "1800987654"),
            ("KH006", "Đại lý Vật liệu Xây dựng Đất Cảng", "31", "Thành phố Hải Phòng", "MB", "Miền Bắc", "88 Lạch Tray, Hồng Bàng, Hải Phòng", "02253745566", "datcang.hp@gmail.com", "0200654321"),
            ("KH007", "Trung tâm Phân phối Xứ Nghệ", "40", "Tỉnh Nghệ An", "MT", "Miền Trung", "210 Quang Trung, TP Vinh, Nghệ An", "02383567788", "xunghe.na@gmail.com", "2900778899"),
            ("KH008", "Công ty TNHH Thương mại Nam Việt", "74", "Tỉnh Bình Dương", "MN", "Miền Nam", "15 Đại lộ Bình Dương, Thủ Dầu Một", "02743822334", "namviet.bd@gmail.com", "3701122334"),
            ("KH009", "Hệ thống Cửa hàng Đặc sản Biển Đông", "56", "Tỉnh Khánh Hòa", "MT", "Miền Trung", "42 Trần Phú, TP Nha Trang, Khánh Hòa", "02583521199", "biendong.nt@gmail.com", "4200334455"),
            ("KH010", "Đại lý Nông nghiệp Tây Nguyên Ban Mê", "66", "Tỉnh Đắk Lắk", "MT", "Miền Trung", "105 Phan Chu Trinh, Buôn Ma Thuột", "02623854433", "banme.dl@gmail.com", "6000556677"),
        };
        var addCusts = new List<MstCustomer>();
        foreach (var (code, name, prov, provName, area, areaName, addr, phone, email, mst) in extraCustomers)
        {
            var sys = "CTMSYS." + code;
            if (existingCustSys.Contains(sys)) continue;
            addCusts.Add(new MstCustomer
            {
                OrgID = "ORG001", NetworkID = "NET001", CustomerCodeSys = sys, CustomerCode = code,
                CustomerName = name, CustomerType = "TOCHUC", mct_CustomerTypeName = "Tổ chức",
                CustomerGrpCode = "GRP.DAILY", mcg_CustomerGrpName = "Đại lý cấp 1",
                CustomerSourceCode = "SRC.DIRECT", mcs_CustomerSourceName = "Kinh doanh trực tiếp",
                CustomerPhoneNo = phone, CustomerMobilePhone = phone, CustomerEmail = email,
                ProvinceCode = prov, mp_ProvinceName = provName, AreaCode = area, ma_AreaName = areaName,
                CustomerAddress = addr, MST = mst, TaxCode = mst, InvoiceOrgName = name, InvoiceEmailSend = email,
                FlagDealer = "1", FlagActive = "1", CreateBy = "seed", CreateDTimeUTC = nowUtc,
                LUBy = "seed", LUDTimeUTC = nowUtc, LogLUBy = "seed", LogLUDTimeUTC = nowUtc
            });
        }
        if (addCusts.Count > 0) { db.Customers.AddRange(addCusts); await db.SaveChangesAsync(); }

        // 4. Bổ sung Danh mục Kho (KHO.DN, KHO.CT, KHO.HP)
        var existingInv = (await db.MstInventories.AsNoTracking().Select(x => x.InvCode).ToListAsync()).ToHashSet();
        var extraInvs = new[]
        {
            new MstInventory { OrgID = "ORG001", NetworkID = "NET001", InvCode = "KHO.DN", InvName = "Kho Miền Trung - Đà Nẵng", InvLevelType = "CN", InvType = "KHOTP", InvAddress = "KCN Hòa Khánh, Đà Nẵng", InvContactName = "Trần Văn Nam", InvContactPhone = "0905112233", FlagIn_Out = "1", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
            new MstInventory { OrgID = "ORG001", NetworkID = "NET001", InvCode = "KHO.CT", InvName = "Kho Đồng bằng Sông Cửu Long - Cần Thơ", InvLevelType = "CN", InvType = "KHOTP", InvAddress = "KCN Trà Nóc, Cần Thơ", InvContactName = "Nguyễn Thị Mai", InvContactPhone = "0918223344", FlagIn_Out = "1", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
            new MstInventory { OrgID = "ORG001", NetworkID = "NET001", InvCode = "KHO.HP", InvName = "Kho Cảng Hải Phòng", InvLevelType = "CN", InvType = "KHOTP", InvAddress = "Quận Hồng Bàng, Hải Phòng", InvContactName = "Phạm Văn Hải", InvContactPhone = "0983445566", FlagIn_Out = "1", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
        };
        var addInvs = extraInvs.Where(x => !existingInv.Contains(x.InvCode)).ToList();
        if (addInvs.Count > 0) { db.MstInventories.AddRange(addInvs); await db.SaveChangesAsync(); }

        // 5. Bổ sung Lô tem QR + Tem đã kích hoạt + Tem cảnh báo (đủ 8+ lô)
        var existingBatchCodes = (await db.Batches.AsNoTracking().Select(x => x.Code).ToListAsync()).ToHashSet();
        var allProducts = await db.Products.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
        var batchSpecs = new (string BatchCode, string ProdCode, string LotNo, int Qty, int ActivatedCount, int WarnCount)[]
        {
            ("LOTSEED02", "SP002", "DL2026-02", 20, 6, 1),
            ("LOTSEED03", "SP003", "KRF2026-03", 25, 14, 2),
            ("LOTSEED04", "SP004", "ST25-2026-04", 30, 9, 0),
            ("LOTSEED05", "SP005", "TN-2026-05", 18, 5, 1),
            ("LOTSEED06", "SP006", "SN-2026-06", 22, 8, 0),
            ("LOTSEED07", "SP007", "DLX-2026-07", 15, 7, 1),
            ("LOTSEED08", "SP009", "SNL-2026-08", 20, 11, 2),
        };
        foreach (var (bCode, pCode, lotNo, qty, actCnt, warnCnt) in batchSpecs)
        {
            if (existingBatchCodes.Contains(bCode)) continue;
            var prod = allProducts.FirstOrDefault(p => p.Code == pCode) ?? allProducts.FirstOrDefault();
            if (prod is null) continue;

            var b = new StampBatch
            {
                ProductId = prod.Id,
                Code = bCode,
                LotNo = lotNo,
                MfgDate = DateTime.Today.AddDays(-Random.Shared.Next(3, 35)),
                CreatedBy = "seed",
                Quantity = qty
            };
            for (int i = 0; i < qty; i++)
            {
                var isWarn = i < warnCnt;
                var isAct = !isWarn && i < warnCnt + actCnt;
                b.Stamps.Add(new Stamp
                {
                    ProductId = prod.Id,
                    QrId = $"{bCode[^2..]}{(i + 1):D3}{Guid.NewGuid().ToString("N")[..7].ToUpperInvariant()}",
                    Pin = (100000 + ((i * 7919 + bCode.Length * 131) % 899999)).ToString(),
                    Status = isWarn ? StampStatus.Void : (isAct ? StampStatus.Activated : StampStatus.Generated),
                    ScanCount = isWarn ? 28 : (isAct ? 3 : 0),
                    ActivatedAt = isAct ? DateTime.UtcNow.AddDays(-2) : null,
                    ActivatedPhone = isAct ? $"09{12000000 + i * 12345:D8}"[..10] : null,
                    WarrantyEnd = isAct ? DateTime.UtcNow.AddMonths(Math.Max(12, prod.WarrantyMonths)) : null,
                    FirstScanAt = (isWarn || isAct) ? DateTime.UtcNow.AddDays(-3) : null,
                    LastScanAt = (isWarn || isAct) ? DateTime.UtcNow.AddHours(-2) : null
                });
            }
            db.Batches.Add(b);
        }
        await db.SaveChangesAsync();

        // 6. Bổ sung Phiếu nhập kho (đủ 8+ phiếu)
        var existingInvIn = (await db.InventoryIns.AsNoTracking().Select(x => x.IF_InvInNo).ToListAsync()).ToHashSet();
        for (int i = 3; i <= 8; i++)
        {
            var no = $"PNK2026000{i}";
            if (existingInvIn.Contains(no)) continue;
            var cust = extraCustomers[(i - 3) % extraCustomers.Length];
            var st = i % 3 == 0 ? "PENDING" : "APPROVE";
            db.InventoryIns.Add(new InvFInventoryIn
            {
                IF_InvInNo = no, IF_InvInNo_User = $"NK-2026-00{i}",
                NetworkID = "NET001", OrgID = "ORG001",
                InvInType = "NHAPSX", miit_InvInType = "NHAPSX", miit_InvInTypeName = "Nhập kho thành phẩm sản xuất",
                InvCodeIn = i % 2 == 0 ? "KHO.HCM" : "KHO.HN", mii_InvCode = i % 2 == 0 ? "KHO.HCM" : "KHO.HN",
                mii_InvName = i % 2 == 0 ? "Kho miền Nam TP.HCM" : "Kho tổng Hà Nội",
                InvInDTime = nowUtc, CustomerCode = cust.Code, mct_CustomerCode = cust.Code,
                mct_CustomerCodeSys = "CTMSYS." + cust.Code, mct_CustomerName = cust.Name,
                AreaCode = cust.Area, TotalValIn = 18500000m * i, TotalValInDesc = 500000m,
                TotalValInAfterDesc = 18500000m * i - 500000m, FlagQR = "1", IF_InvInStatus = st,
                Remark = $"Nhập kho lô hàng tem QR đợt {i}", CreateBy = "seed", CreateDTime = nowUtc,
                CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTime = nowUtc, LUDTimeUTC = nowUtc,
                LogLUBy = "seed", LogLUDTime = nowUtc, LogLUDTimeUTC = nowUtc
            });
        }
        await db.SaveChangesAsync();

        // 7. Bổ sung Phiếu xuất kho (đủ 8+ phiếu)
        var existingInvOut = (await db.InventoryOuts.AsNoTracking().Select(x => x.IF_InvOutNo).ToListAsync()).ToHashSet();
        for (int i = 3; i <= 8; i++)
        {
            var no = $"PXK2026000{i}";
            if (existingInvOut.Contains(no)) continue;
            var cust = extraCustomers[(i - 3) % extraCustomers.Length];
            var st = i % 3 == 0 ? "PENDING" : "APPROVE";
            db.InventoryOuts.Add(new InvFInventoryOut
            {
                IF_InvOutNo = no, NetworkID = "NET001", OrgID = "ORG001",
                InvOutType = "XUATBAN", miot_InvOutType = "XUATBAN", miot_InvOutTypeName = "Xuất bán đại lý",
                InvCodeOut = i % 2 == 0 ? "KHO.DN" : "KHO.TONG", mii_InvCode = i % 2 == 0 ? "KHO.DN" : "KHO.TONG",
                mii_InvName = i % 2 == 0 ? "Kho Miền Trung - Đà Nẵng" : "Kho Tổng Công Ty",
                CustomerCode = cust.Code, mct_CustomerCode = cust.Code,
                mct_CustomerCodeSys = "CTMSYS." + cust.Code, mct_CustomerName = cust.Name,
                UseReceive = cust.Name, TotalValOut = 14200000m * i, TotalValOutDesc = 350000m,
                TotalValOutAfterDesc = 14200000m * i - 350000m, ProfileStatus = st == "APPROVE" ? "DONE" : "NEW",
                IF_InvOutStatus = st, AreaCode = cust.Area, FlagCallInBrand = "1", FlagNotify = "1",
                Remark = $"Xuất kho phân phối đại lý {cust.ProvName}",
                CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc,
                LogLUBy = "seed", LogLUDTimeUTC = nowUtc
            });
        }
        await db.SaveChangesAsync();

        // 8. Bổ sung Đơn đặt hàng tem Đại lý (đủ 6+ OrdOrderSR)
        var existingOrders = (await db.OrdOrderSRs.AsNoTracking().Select(x => x.OrderNo).ToListAsync()).ToHashSet();
        for (int i = 3; i <= 6; i++)
        {
            var ono = $"ORD-TEM-2026-0{i}";
            if (existingOrders.Contains(ono)) continue;
            var cust = extraCustomers[(i - 3) % extraCustomers.Length];
            var st = i % 2 == 0 ? "APPROVE" : "PENDING";
            db.OrdOrderSRs.Add(new OrdOrderSR
            {
                OrderSRNoSys = $"OSRSYS-2026-00{i}", OrderNo = ono, NetworkID = "NET001", OrgID = "ORG001",
                OrderType = "MOI", CustomerCodeSys = "CTMSYS." + cust.Code, CustomerCode = cust.Code,
                CustomerName = cust.Name, CustomerContactName = cust.Name, CustomerContactPhone = cust.Phone,
                ct_MST = cust.Mst, EstimatedDeliverDate = DateTime.UtcNow.AddDays(i + 2).ToString("yyyy-MM-dd"),
                TotalValOrderAppr = 1200000m * i, TotalValOrderApprAfterDiffer = 1200000m * i,
                TotalValReceivables = 1200000m * i, TotalValPmt = st == "APPROVE" ? 1200000m * i : 0m,
                TotalValRemain = st == "APPROVE" ? 0m : 1200000m * i,
                OrderStatus = st, DeliverStatus = st == "APPROVE" ? "DELIVERED" : "WAIT",
                PaymentStatus = st == "APPROVE" ? "PAID" : "UNPAID", FlagInvoice = "1", FlagLQ = "1",
                Remark = $"Đơn đặt hàng tem QR chống giả - {cust.ProvName}",
                CreateDTimeUTC = nowUtc, CreateBy = "seed", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
        }
        await db.SaveChangesAsync();

        // 9. Bổ sung Lịch sử Quét GPS (đủ 10+ bản ghi)
        var existingGps = (await db.SearchGPSSearches.AsNoTracking().Select(x => x.AutoID).ToListAsync()).ToHashSet();
        var gpsRows = new (string AutoId, string ProdId, string Phone, string Lat, string Lon, string Loc, string Ip)[]
        {
            ("GPS-003", "ID2026000001", "0905123456", "16.0544", "108.2022", "Hải Châu, TP. Đà Nẵng (Hợp lệ)", "113.160.72.18"),
            ("GPS-004", "ID2026000002", "0918765432", "10.0452", "105.7469", "Ninh Kiều, TP. Cần Thơ (Hợp lệ)", "14.176.231.44"),
            ("GPS-005", "LOTSEED02-01", "0983112233", "20.8449", "106.6881", "Hồng Bàng, TP. Hải Phòng (Hợp lệ)", "171.224.80.12"),
            ("GPS-006", "LOTSEED03-02", "0977665544", "18.6796", "105.6813", "TP. Vinh, Nghệ An (Hợp lệ)", "115.79.134.90"),
            ("GPS-007", "LOTSEED04-03", "0903998877", "10.9804", "106.6519", "Thủ Dầu Một, Bình Dương (Hợp lệ)", "27.72.98.15"),
            ("GPS-008", "LOTSEED05-04", "0935445566", "12.2388", "109.1967", "Nha Trang, Khánh Hòa (Cảnh báo lấn vùng!)", "42.112.19.88"),
            ("GPS-009", "LOTSEED06-05", "0944556677", "12.6667", "108.0500", "Buôn Ma Thuột, Đắk Lắk (Hợp lệ)", "123.21.45.77"),
            ("GPS-010", "LOTSEED07-06", "0966778899", "21.3100", "105.4019", "Việt Trì, Phú Thọ (Hợp lệ)", "113.190.15.63"),
            ("GPS-011", "LOTSEED08-07", "0911223344", "20.8170", "105.3376", "TP. Hòa Bình (Cảnh báo quét lặp!)", "14.232.104.21"),
            ("GPS-012", "ID2026000001", "0908111222", "10.8231", "106.6297", "Tân Bình, TP. Hồ Chí Minh (Hợp lệ)", "171.244.19.33"),
        };
        var addGps = new List<SearchGPSSearch>();
        foreach (var (aid, pid, phone, lat, lon, loc, ip) in gpsRows)
        {
            if (existingGps.Contains(aid)) continue;
            addGps.Add(new SearchGPSSearch
            {
                AutoID = aid, NetworkID = "NET001", ACCCode = "ACC-" + aid[^3..],
                PhoneNumber = phone, ProductID = pid,
                CreateDTimeUTC = nowUtc, CreateBy = "consumer",
                LocationX = lat, LocationY = lon, IPAdress = ip, IPLocation = loc,
                LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
        }
        if (addGps.Count > 0) { db.SearchGPSSearches.AddRange(addGps); await db.SaveChangesAsync(); }

        // 10. Seed SysMediaFiles (CKFinder)
        if (!await db.SysMediaFiles.AnyAsync())
        {
            db.SysMediaFiles.AddRange(
                new SysMediaFile { FileCode = "MED-001", FileName = "tem-qr-npk-40x30.pdf", Folder = "/StampTemplates", MimeType = "application/pdf", SizeBytes = 148200, Url = "/files/tem-npk-40x30.pdf", ThumbUrl = "/images/tem-npk-40x30.png", UploadedBy = "seed", CreatedDTimeUTC = nowUtc, Remark = "Mẫu tem QR phủ cào NPK 20kg" },
                new SysMediaFile { FileCode = "MED-002", FileName = "tem-baohanh-karofi-25x25.pdf", Folder = "/StampTemplates", MimeType = "application/pdf", SizeBytes = 98400, Url = "/files/tem-karofi-25x25.pdf", ThumbUrl = "/images/tem-karofi-25x25.png", UploadedBy = "seed", CreatedDTimeUTC = nowUtc, Remark = "Mẫu tem bảo hành xi bạc Karofi" },
                new SysMediaFile { FileCode = "MED-003", FileName = "npk-lam-thao-20kg.png", Folder = "/ProductImages", MimeType = "image/png", SizeBytes = 245600, Url = "/images/npk-20kg.png", ThumbUrl = "/images/npk-20kg.png", UploadedBy = "seed", CreatedDTimeUTC = nowUtc, Remark = "Ảnh bao phân bón NPK Lâm Thao" },
                new SysMediaFile { FileCode = "MED-004", FileName = "vang-da-lat-750ml.png", Folder = "/ProductImages", MimeType = "image/png", SizeBytes = 192300, Url = "/images/vang-dalat.png", ThumbUrl = "/images/vang-dalat.png", UploadedBy = "seed", CreatedDTimeUTC = nowUtc, Remark = "Ảnh sản phẩm Vang Đà Lạt" },
                new SysMediaFile { FileCode = "MED-005", FileName = "logo-inbrand-shield.svg", Folder = "/Logos", MimeType = "image/svg+xml", SizeBytes = 12800, Url = "/images/logo-lamthao.png", ThumbUrl = "/images/logo-lamthao.png", UploadedBy = "seed", CreatedDTimeUTC = nowUtc, Remark = "Logo thương hiệu chống giả doanh nghiệp" },
                new SysMediaFile { FileCode = "MED-006", FileName = "mau-hoadon-1vat-tt78.html", Folder = "/Invoices", MimeType = "text/html", SizeBytes = 34200, Url = "/Invoice_Invoice/1VAT", ThumbUrl = "/images/invoice-1vat.png", UploadedBy = "seed", CreatedDTimeUTC = nowUtc, Remark = "Khung mẫu hóa đơn điện tử 1VAT" }
            );
            await db.SaveChangesAsync();
        }

        // 11. Seed InvoiceTemplatePresets (1VAT, NVAT, MAU1VAT, MAUBASIC, MAUKHX20, MAUNVAT)
        if (!await db.InvoiceTemplatePresets.AnyAsync())
        {
            db.InvoiceTemplatePresets.AddRange(
                new InvoiceTemplatePreset { PresetCode = "1VAT", PresetName = "Mẫu hóa đơn 1 thuế suất (1VAT)", VATType = "1VAT", FormNo = "01GTKT0/001", SignPattern = "IB/26E", IsDefault = "1", LayoutDescription = "Hóa đơn GTGT một mức thuế suất theo Thông tư 78.", PreviewHtml = "<div><h3>HÓA ĐƠN GIÁ TRỊ GIA TĂNG (1VAT)</h3><p>{{NNTFullName}} · MST: {{MST}}</p><p>{{NNTAddress}}</p><p>Mẫu số: {{FormNo}} · Ký hiệu: {{SignPattern}}</p></div>", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new InvoiceTemplatePreset { PresetCode = "NVAT", PresetName = "Mẫu hóa đơn nhiều thuế suất (NVAT)", VATType = "NVAT", FormNo = "01GTKT0/002", SignPattern = "IB/26E", IsDefault = "0", LayoutDescription = "Hóa đơn GTGT nhiều dòng thuế suất (0%, 5%, 8%, 10%).", PreviewHtml = "<div><h3>HÓA ĐƠN GTGT NHIỀU THUẾ SUẤT (NVAT)</h3><p>{{NNTFullName}} · MST: {{MST}}</p><p>{{NNTAddress}}</p><p>Mẫu số: {{FormNo}} · Ký hiệu: {{SignPattern}}</p></div>", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new InvoiceTemplatePreset { PresetCode = "MAU1VAT", PresetName = "Mẫu đăng ký 1 VAT tiêu chuẩn (Mau1VAT)", VATType = "1VAT", FormNo = "01GTKT0/001", SignPattern = "IB/26E", IsDefault = "0", LayoutDescription = "Mẫu xem trước khi khởi tạo tài khoản phát hành 1VAT.", PreviewHtml = "<div><h3>MẪU ĐĂNG KÝ HÓA ĐƠN 1 VAT</h3><p>{{NNTFullName}} · MST: {{MST}}</p><p>{{NNTAddress}}</p></div>", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new InvoiceTemplatePreset { PresetCode = "MAUBASIC", PresetName = "Mẫu hóa đơn cơ bản (MauBasic)", VATType = "BASIC", FormNo = "02GTTT0/001", SignPattern = "BH/26E", IsDefault = "0", LayoutDescription = "Mẫu hóa đơn bán hàng trực tiếp 02GTTT.", PreviewHtml = "<div><h3>HÓA ĐƠN BÁN HÀNG CƠ BẢN</h3><p>{{NNTFullName}} · MST: {{MST}}</p><p>{{NNTAddress}}</p></div>", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new InvoiceTemplatePreset { PresetCode = "MAUKHX20", PresetName = "Mẫu hóa đơn song ngữ X20 (MauKHX20)", VATType = "1VAT", FormNo = "01GTKT4/003", SignPattern = "GT/26E", IsDefault = "0", LayoutDescription = "Bố cục song ngữ Việt - Anh chuyên biệt cho doanh nghiệp lớn.", PreviewHtml = "<div><h3>V.A.T INVOICE / HÓA ĐƠN GTGT (X20)</h3><p>{{NNTFullName}} · Tax Code: {{MST}}</p><p>{{NNTAddress}}</p></div>", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new InvoiceTemplatePreset { PresetCode = "MAUNVAT", PresetName = "Mẫu đăng ký nhiều thuế suất (MauNVAT)", VATType = "NVAT", FormNo = "01GTKT0/004", SignPattern = "NV/26E", IsDefault = "0", LayoutDescription = "Mẫu xem trước hóa đơn nhiều thuế suất khi đăng ký mới.", PreviewHtml = "<div><h3>MẪU ĐĂNG KÝ HÓA ĐƠN NHIỀU VAT</h3><p>{{NNTFullName}} · MST: {{MST}}</p><p>{{NNTAddress}}</p></div>", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" }
            );
            await db.SaveChangesAsync();
        }

        // 12. Seed SysEmailLogs
        if (!await db.SysEmailLogs.AnyAsync())
        {
            db.SysEmailLogs.AddRange(
                new SysEmailLog { TemplateCode = "SEND_MAIL_INVOICE", MST = "0106881234", RecipientEmail = "ketoan@minhphat.vn", RecipientName = "Công ty TNHH Phân phối Minh Phát", Subject = "Hướng dẫn nhận Hóa đơn điện tử số 0000128 (IB/26E)", BodyHtml = "<p>Hóa đơn 0000128 đã phát hành thành công.</p>", RefNo = "0000128", Status = "SENT", SentBy = "seed", SentDTimeUTC = nowUtc },
                new SysEmailLog { TemplateCode = "SEND_MAIL_ACTIVE", MST = "0106881234", RecipientEmail = "admin@lamthao.vn", RecipientName = "Supe Lâm Thao", Subject = "Kích hoạt tài khoản InBrandCloud — MST 0106881234", BodyHtml = "<p>Tài khoản đã sẵn sàng kích hoạt.</p>", RefNo = "ACT-2026-001", Status = "SENT", SentBy = "seed", SentDTimeUTC = nowUtc },
                new SysEmailLog { TemplateCode = "SEND_MAIL_REGISTER", MST = "0312456789", RecipientEmail = "mn@karofi.vn", RecipientName = "CN Miền Nam Karofi", Subject = "Xác nhận đăng ký gói dịch vụ InBrand Pro", BodyHtml = "<p>Đơn hàng PKG-PRO đã được xác nhận.</p>", RefNo = "LIC-2026-002", Status = "SENT", SentBy = "seed", SentDTimeUTC = nowUtc }
            );
            await db.SaveChangesAsync();
        }
    }
}
