using System.IO.Compression;
using System.Security;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using VinaCore.Core.Pdf;

namespace MiniStamp.Services;

public sealed record QdHddtModel(
    string CompanyName,
    string Mst,
    string Address,
    string DecisionNo,
    string IssueLocation,
    string IssueDateText,
    string EffectiveDate,
    string PortalUrl,
    string CertSubject,
    string CertSerial,
    string ProviderName,
    string InvoiceTypeName,
    string FormNo,
    string SignPattern,
    string TaxAuthority,
    string DirectorName);

public interface ILegalDocService
{
    Task<QdHddtModel> ResolveQdHddtAsync(
        string? mst, string? decisionNo, string? effectiveDate,
        string? certSubject, string? certSerial, string? formNo, string? sign, string? directorName);
    byte[] RenderQdHddtPdf(QdHddtModel m);
    byte[] RenderQdHddtVinaPdf(QdHddtModel m);
    byte[] RenderQdHddtDocx(QdHddtModel m);
}

/// <summary>
/// Chuyển đổi mẫu pháp lý QDSuDungHDDT.docx (GenEngine/V10) sang tài liệu PDF thuần PdfSharpCore
/// và gói Word OOXML (.docx) chuẩn, điền trực tiếp dữ liệu doanh nghiệp từ Mst_NNT.
/// </summary>
public sealed class LegalDocService(AppDbContext db) : ILegalDocService
{
    public async Task<QdHddtModel> ResolveQdHddtAsync(
        string? mst, string? decisionNo, string? effectiveDate,
        string? certSubject, string? certSerial, string? formNo, string? sign, string? directorName)
    {
        var targetMst = string.IsNullOrWhiteSpace(mst) ? "0106881234" : mst.Trim();
        var nnt = await db.MstNNTs.AsNoTracking()
            .FirstOrDefaultAsync(x => x.MST == targetMst)
            ?? await db.MstNNTs.AsNoTracking().OrderBy(x => x.Id).FirstOrDefaultAsync();

        var company = !string.IsNullOrWhiteSpace(nnt?.NNTFullName)
            ? nnt.NNTFullName!
            : "Công ty Cổ phần Supe Phốt phát và Hóa chất Lâm Thao";
        var actualMst = !string.IsNullOrWhiteSpace(nnt?.MST) ? nnt.MST! : targetMst;
        var address = !string.IsNullOrWhiteSpace(nnt?.NNTAddress)
            ? nnt.NNTAddress!
            : "Khu Phương Lai, Thị trấn Lâm Thao, Phú Thọ";
        var now = DateTime.Now;

        return new QdHddtModel(
            CompanyName: company,
            Mst: actualMst,
            Address: address,
            DecisionNo: string.IsNullOrWhiteSpace(decisionNo) ? $"01/{now:yyyy}/QĐ-HĐĐT" : decisionNo.Trim(),
            IssueLocation: "Hà Nội",
            IssueDateText: $"Hà Nội, ngày {now:dd} tháng {now:MM} năm {now:yyyy}",
            EffectiveDate: string.IsNullOrWhiteSpace(effectiveDate) ? now.ToString("dd/MM/yyyy") : effectiveDate.Trim(),
            PortalUrl: "https://qinvoice.vn",
            CertSubject: string.IsNullOrWhiteSpace(certSubject) ? company : certSubject.Trim(),
            CertSerial: string.IsNullOrWhiteSpace(certSerial) ? "5404FF1A89B302C10098E41A2201" : certSerial.Trim(),
            ProviderName: "Hệ thống Hóa đơn điện tử MiniStamp / QInvoice Cloud",
            InvoiceTypeName: "Hóa đơn giá trị gia tăng",
            FormNo: string.IsNullOrWhiteSpace(formNo) ? "1" : formNo.Trim(),
            SignPattern: string.IsNullOrWhiteSpace(sign) ? "1C26TIB" : sign.Trim(),
            TaxAuthority: "Cục Thuế Thành Phố Hà Nội",
            DirectorName: string.IsNullOrWhiteSpace(directorName) ? (nnt?.PresentBy ?? "Nguyễn Văn Minh") : directorName.Trim());
    }

    public byte[] RenderQdHddtPdf(QdHddtModel m)
    {
        using var pdf = new LowMemPdfWriter(
            "VĂN BẢN PHÁP LÝ HÓA ĐƠN ĐIỆN TỬ",
            "QUYẾT ĐỊNH ÁP DỤNG HÓA ĐƠN ĐIỆN TỬ",
            $"MST: {m.Mst}",
            m.DecisionNo,
            $"MiniStamp Legal Docs · Quyết định áp dụng HĐĐT ({m.Mst})",
            landscape: false,
            omitStandardHeader: true);

        pdf.AddDualHeader(
            m.CompanyName.ToUpperInvariant(),
            $"Số: {m.DecisionNo}",
            "CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM",
            "Độc lập - Tự do - Hạnh phúc",
            m.IssueDateText);

        pdf.AddCenteredTitle("QUYẾT ĐỊNH", "V/v: Áp dụng Hóa đơn điện tử");

        pdf.AddParagraph($"- Căn cứ Nghị định số 123/2020/NĐ-CP và Thông tư số 78/2021/TT-BTC (kế thừa Thông tư số 32/2011/TT-BTC ngày 14/3/2011) của Bộ Tài chính hướng dẫn về khởi tạo, phát hành và sử dụng hóa đơn điện tử bán hàng hóa, cung ứng dịch vụ;");
        pdf.AddParagraph($"- Căn cứ Giấy chứng nhận đăng ký doanh nghiệp / Mã số thuế số: {m.Mst} ({m.Address});");
        pdf.AddParagraph($"- Xét đề nghị của Phòng Tài chính Kế toán — {m.CompanyName};", spacingAfter: 8);

        pdf.AddCenteredTitle("QUYẾT ĐỊNH");

        pdf.AddParagraph($"Điều 1: Áp dụng hình thức hóa đơn điện tử trong đơn vị từ ngày {m.EffectiveDate} trên cơ sở hệ thống thiết bị và các bộ phận kỹ thuật liên quan như sau:", bold: true);
        pdf.AddParagraph($"1. Hệ thống thiết bị: Sử dụng hệ thống phần mềm hóa đơn điện tử Q-Invoice tại địa chỉ {m.PortalUrl} và chứng thư số {m.CertSubject}, số seri: {m.CertSerial}.", indent: 12);
        pdf.AddParagraph($"2. Phần mềm ứng dụng: Phần mềm Hóa đơn điện tử chuẩn TT78/2021/TT-BTC được phát triển và vận hành bởi {m.ProviderName}.", indent: 12);
        pdf.AddParagraph($"3. Bộ phận kỹ thuật / Nhà cung ứng dịch vụ chịu trách nhiệm về mặt kỹ thuật hóa đơn điện tử:", indent: 12);
        pdf.AddParagraph($"- {m.ProviderName} chịu trách nhiệm đảm bảo hệ thống phù hợp với các văn bản pháp luật liên quan.", indent: 22);
        pdf.AddParagraph($"- {m.ProviderName} chịu trách nhiệm đảm bảo an toàn hệ thống thiết bị nêu trên; hệ thống được vận hành liên tục 24/24.", indent: 22, spacingAfter: 6);

        pdf.AddParagraph("Điều 2: Danh mục loại hóa đơn điện tử áp dụng:", bold: true);
        pdf.AddTable(
            ["STT", "Tên loại hóa đơn", "Mẫu số", "Ký hiệu"],
            [0.6, 2.8, 1.0, 1.2],
            [new[] { "1", m.InvoiceTypeName, m.FormNo, m.SignPattern }]);
        pdf.AddParagraph("- Mục đích sử dụng: Sử dụng cho mục đích lập hóa đơn điện tử khi cung ứng hàng hóa và dịch vụ.", indent: 12, spacingAfter: 6);

        pdf.AddParagraph("Điều 3: Quy trình khởi tạo, lập, luân chuyển và lưu trữ dữ liệu hóa đơn điện tử.", bold: true);
        pdf.AddParagraph("Định dạng truyền - nhận - lưu trữ của hóa đơn là định dạng XML chuẩn TT78 2.1.0.", indent: 12);
        pdf.AddParagraph("Định dạng hiển thị được quy định bởi XSLT (Extensible Stylesheet Language Transformations).", indent: 12);
        pdf.AddParagraph("Chữ ký số chọn tiêu chuẩn chữ ký điện tử XML (XAdES-BES).", indent: 12);
        pdf.AddParagraph($"Hóa đơn được tạo lập trên hệ thống phần mềm Hóa đơn điện tử của {m.ProviderName}.", indent: 12);
        pdf.AddParagraph("Các hóa đơn sau khi lập sẽ được lưu trữ trên hạ tầng máy chủ bảo mật, có các giải pháp sao lưu đảm bảo chống mất mát và dễ dàng phục hồi.", indent: 12);
        pdf.AddParagraph("Hóa đơn đủ điều kiện hủy sẽ được thực hiện đánh dấu trạng thái hủy trên chương trình Hóa đơn điện tử nhưng vẫn lưu trữ toàn vẹn trong cơ sở dữ liệu.", indent: 12, spacingAfter: 6);

        pdf.AddParagraph("Điều 4: Trách nhiệm của từng bộ phận trực thuộc liên quan việc khởi tạo, lập, xử lý, luân chuyển và lưu trữ dữ liệu hóa đơn điện tử trong nội bộ tổ chức (bao gồm trách nhiệm chuyển đổi hóa đơn điện tử sang hóa đơn giấy):", bold: true);
        pdf.AddParagraph("1. Bộ phận Kế toán: Khởi tạo, lập, xử lý dữ liệu hóa đơn (Điều chỉnh, Thay thế, Hủy, Chuyển đổi hóa đơn).", indent: 12);
        pdf.AddParagraph($"2. Bộ phận Công nghệ thông tin: Phối hợp cùng {m.ProviderName} đảm bảo kết nối hệ thống 24/24; thực hiện lưu trữ và sao lưu dữ liệu định kỳ theo quy định.", indent: 12);
        pdf.AddParagraph($"3. {m.ProviderName}: Hỗ trợ nghiệp vụ, bảo trì, nâng cấp tính năng phù hợp pháp luật hiện hành và kết chuyển dữ liệu hóa đơn lên cổng TVAN phục vụ tra cứu, tải hóa đơn.", indent: 12, spacingAfter: 6);

        pdf.AddParagraph($"Điều 5: Quyết định này có hiệu lực thi hành kể từ ngày {m.EffectiveDate}. Các bộ phận liên quan như Phòng Kế toán, Phòng CNTT chịu trách nhiệm thi hành quyết định này.", bold: true, spacingAfter: 10);

        pdf.AddSignatureRow(
            "Nơi nhận:",
            $"- {m.TaxAuthority};\n- Như Điều 5 (để th/hiện);\n- Lưu VT.",
            "GIÁM ĐỐC",
            "(Ký tên đóng dấu)",
            m.DirectorName);

        return pdf.Finish();
    }

    /// <summary>
    /// Dựng Quyết định áp dụng Hóa đơn điện tử (QDSuDungHDDT) bằng VinaPdfWriter chuẩn A4 tiếng Việt.
    /// </summary>
    public byte[] RenderQdHddtVinaPdf(QdHddtModel m)
    {
        return VinaPdfWriter.Generate(new VinaPdfDocumentRequest
        {
            Title = "QUYẾT ĐỊNH ÁP DỤNG HÓA ĐƠN ĐIỆN TỬ",
            Subtitle = $"{m.CompanyName} · Số: {m.DecisionNo} · CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM (Độc lập - Tự do - Hạnh phúc)",
            SystemName = "MiniStamp · Mẫu Pháp lý TT78/2021/TT-BTC",
            DocumentCode = m.DecisionNo,
            Landscape = false,
            MetaLines =
            [
                $"Đơn vị ban hành: {m.CompanyName}",
                $"Mã số thuế: {m.Mst}",
                $"Địa chỉ: {m.Address}",
                $"Hiệu lực từ: {m.EffectiveDate} · {m.IssueDateText}",
                $"Chứng thư số: {m.CertSubject} (Serial: {m.CertSerial})",
                $"Cơ quan thuế quản lý: {m.TaxAuthority} · Cổng HĐĐT: {m.PortalUrl}"
            ],
            Kpis =
            [
                new VinaPdfKpi("Số Quyết định", m.DecisionNo),
                new VinaPdfKpi("Mã số thuế", m.Mst),
                new VinaPdfKpi("Mẫu số / Ký hiệu", $"{m.FormNo} · {m.SignPattern}"),
                new VinaPdfKpi("Ngày hiệu lực", m.EffectiveDate)
            ],
            Columns =
            [
                new VinaPdfColumn("Điều / Mục", 0.8),
                new VinaPdfColumn("Nội dung Quyết định áp dụng Hóa đơn điện tử (NĐ 123/2020 & TT 78/2021)", 3.8),
                new VinaPdfColumn("Thông số / Áp dụng", 1.4)
            ],
            Rows =
            [
                ["Căn cứ pháp lý", "Nghị định 123/2020/NĐ-CP và Thông tư 78/2021/TT-BTC của Bộ Tài chính hướng dẫn khởi tạo, phát hành và sử dụng hóa đơn điện tử.", "Bắt buộc"],
                ["Điều 1", $"Áp dụng hình thức hóa đơn điện tử trong toàn đơn vị kể từ ngày {m.EffectiveDate} trên hệ thống {m.ProviderName} ({m.PortalUrl}).", $"CTS: {m.CertSerial[..Math.Min(16, m.CertSerial.Length)]}…"],
                ["Điều 2", $"Danh mục loại hóa đơn áp dụng: {m.InvoiceTypeName} — phục vụ bán hàng hóa và cung ứng dịch vụ theo chuẩn XML TT78 2.1.0.", $"Mẫu {m.FormNo} / {m.SignPattern}"],
                ["Điều 3", "Quy trình lập, ký số XAdES-BES, truyền nhận lên CQT/TVAN và lưu trữ an toàn liên tục 24/24 có sao lưu dự phòng.", "XML + XAdES-BES"],
                ["Điều 4", "Trách nhiệm Phòng Tài chính Kế toán (lập, điều chỉnh, thay thế, hủy) và Phòng CNTT (đảm bảo hạ tầng, bảo mật kết nối).", "Phòng KT & CNTT"],
                ["Điều 5", $"Quyết định có hiệu lực từ ngày {m.EffectiveDate}. Nơi nhận: {m.TaxAuthority}, các phòng ban liên quan và Lưu VT.", "Hiệu lực thi hành"]
            ],
            SignOff = new VinaPdfSignOff(
                LeftRole: "Nơi nhận & Kế toán trưởng",
                LeftName: m.TaxAuthority,
                RightRole: "GIÁM ĐỐC (Ký tên, đóng dấu)",
                RightName: m.DirectorName,
                DateLabel: m.IssueDateText),
            FooterNote = $"MiniStamp Legal Template QDSuDungHDDT · MST {m.Mst} · Chuẩn NĐ 123/2020/NĐ-CP & TT 78/2021/TT-BTC"
        });
    }

    public byte[] RenderQdHddtDocx(QdHddtModel m)
    {
        using var ms = new MemoryStream();
        using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
        {
            WriteZipEntry(zip, "[Content_Types].xml", """
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
  <Default Extension="xml" ContentType="application/xml"/>
  <Override PartName="/word/document.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"/>
</Types>
""");
            WriteZipEntry(zip, "_rels/.rels", """
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="word/document.xml"/>
</Relationships>
""");
            WriteZipEntry(zip, "word/_rels/document.xml.rels", """
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"/>
""");
            WriteZipEntry(zip, "word/document.xml", BuildWordDocumentXml(m));
        }
        return ms.ToArray();
    }

    private static void WriteZipEntry(ZipArchive zip, string path, string xml)
    {
        var entry = zip.CreateEntry(path, CompressionLevel.Optimal);
        using var sw = new StreamWriter(entry.Open(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        sw.Write(xml);
    }

    private static string BuildWordDocumentXml(QdHddtModel m)
    {
        static string E(string s) => SecurityElement.Escape(s) ?? "";
        static string P(string text, bool bold = false, string align = "both", int sz = 24)
        {
            var rPr = bold ? $"<w:rPr><w:b/><w:sz w:val=\"{sz}\"/></w:rPr>" : $"<w:rPr><w:sz w:val=\"{sz}\"/></w:rPr>";
            return $"<w:p><w:pPr><w:jc w:val=\"{align}\"/><w:spacing w:after=\"100\"/></w:pPr><w:r>{rPr}<w:t xml:space=\"preserve\">{E(text)}</w:t></w:r></w:p>";
        }
        static string Cell(string text, bool bold = false)
        {
            var b = bold ? "<w:b/>" : "";
            return $"<w:tc><w:tcPr><w:tcBorders><w:top w:val=\"single\" w:sz=\"4\" w:color=\"94A3B8\"/><w:left w:val=\"single\" w:sz=\"4\" w:color=\"94A3B8\"/><w:bottom w:val=\"single\" w:sz=\"4\" w:color=\"94A3B8\"/><w:right w:val=\"single\" w:sz=\"4\" w:color=\"94A3B8\"/></w:tcBorders></w:tcPr><w:p><w:r><w:rPr>{b}<w:sz w:val=\"22\"/></w:rPr><w:t xml:space=\"preserve\">{E(text)}</w:t></w:r></w:p></w:tc>";
        }

        var sb = new StringBuilder();
        sb.Append("""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>""");
        sb.Append("""<w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main"><w:body>""");
        sb.Append(P(m.CompanyName.ToUpperInvariant(), bold: true, align: "left", sz: 24));
        sb.Append(P($"Số: {m.DecisionNo}", bold: false, align: "left", sz: 22));
        sb.Append(P("CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM", bold: true, align: "center", sz: 24));
        sb.Append(P("Độc lập - Tự do - Hạnh phúc", bold: true, align: "center", sz: 24));
        sb.Append(P(m.IssueDateText, bold: false, align: "right", sz: 22));
        sb.Append(P("QUYẾT ĐỊNH", bold: true, align: "center", sz: 30));
        sb.Append(P("V/v: Áp dụng Hóa đơn điện tử", bold: true, align: "center", sz: 24));
        sb.Append(P("- Căn cứ Nghị định số 123/2020/NĐ-CP và Thông tư số 78/2021/TT-BTC (kế thừa Thông tư số 32/2011/TT-BTC ngày 14/3/2011) của Bộ Tài chính hướng dẫn về khởi tạo, phát hành và sử dụng hóa đơn điện tử bán hàng hóa, cung ứng dịch vụ."));
        sb.Append(P($"- Căn cứ Giấy đăng ký kinh doanh / Mã số thuế số: {m.Mst} ({m.Address})."));
        sb.Append(P($"- Xét đề nghị của phòng Tài chính Kế toán — {m.CompanyName}."));
        sb.Append(P("QUYẾT ĐỊNH", bold: true, align: "center", sz: 26));
        sb.Append(P($"Điều 1: Áp dụng hình thức hóa đơn điện tử trong đơn vị từ ngày {m.EffectiveDate} trên cơ sở hệ thống thiết bị và các bộ phận kỹ thuật liên quan như sau:", bold: true));
        sb.Append(P($"1. Hệ thống thiết bị: Sử dụng hệ thống phần mềm hóa đơn điện tử Q-Invoice tại địa chỉ {m.PortalUrl} và chứng thư số {m.CertSubject}, seri: {m.CertSerial}."));
        sb.Append(P($"2. Phần mềm ứng dụng: Phần mềm Hóa đơn điện tử được phát triển và vận hành bởi {m.ProviderName}."));
        sb.Append(P($"3. Bộ phận kỹ thuật / Nhà cung ứng dịch vụ chịu trách nhiệm về mặt kỹ thuật hóa đơn điện tử, phần mềm ứng dụng: {m.ProviderName} chịu trách nhiệm đảm bảo hệ thống phù hợp quy định pháp luật và vận hành liên tục 24/24."));
        sb.Append(P("Điều 2: Danh mục loại hóa đơn áp dụng:", bold: true));
        sb.Append("<w:tbl><w:tblPr><w:tblW w:w=\"9000\" w:type=\"dxa\"/></w:tblPr>");
        sb.Append("<w:tr>" + Cell("STT", true) + Cell("Tên loại hóa đơn", true) + Cell("Mẫu số", true) + Cell("Ký hiệu", true) + "</w:tr>");
        sb.Append("<w:tr>" + Cell("1") + Cell(m.InvoiceTypeName) + Cell(m.FormNo) + Cell(m.SignPattern) + "</w:tr>");
        sb.Append("</w:tbl>");
        sb.Append(P("- Mục đích sử dụng: Sử dụng cho mục đích lập hóa đơn điện tử khi cung ứng hàng hóa và dịch vụ."));
        sb.Append(P("Điều 3: Quy trình khởi tạo, lập, luân chuyển và lưu trữ dữ liệu hóa đơn điện tử.", bold: true));
        sb.Append(P("Định dạng truyền - nhận - lưu trữ của hóa đơn là định dạng XML. Định dạng hiển thị được quy định bởi XSLT. Chữ ký số chọn tiêu chuẩn chữ ký điện tử XML (XAdES-BES)."));
        sb.Append(P($"Hóa đơn được tạo lập, lưu trữ an toàn và sao lưu trên hệ thống phần mềm Hóa đơn điện tử của {m.ProviderName}. Hóa đơn đủ điều kiện hủy sẽ được đánh dấu trạng thái hủy nhưng vẫn lưu trữ toàn vẹn trong CSDL."));
        sb.Append(P("Điều 4: Trách nhiệm của từng bộ phận trực thuộc (Bộ phận Kế toán, Bộ phận Công nghệ thông tin) và đơn vị cung ứng dịch vụ kỹ thuật TVAN trong việc khởi tạo, lập, xử lý, luân chuyển, lưu trữ và chuyển đổi hóa đơn điện tử.", bold: true));
        sb.Append(P($"Điều 5: Quyết định này có hiệu lực thi hành kể từ ngày {m.EffectiveDate}. Các bộ phận liên quan như Phòng Kế toán, Phòng CNTT chịu trách nhiệm thi hành quyết định này.", bold: true));
        sb.Append(P($"Nơi nhận: - {m.TaxAuthority}; - Như Điều 5; - Lưu.", align: "left", sz: 22));
        sb.Append(P($"GIÁM ĐỐC — {m.DirectorName} (Ký tên đóng dấu)", bold: true, align: "right", sz: 24));
        sb.Append("""<w:sectPr><w:pgSz w:w="11906" w:h="16838"/></w:sectPr></w:body></w:document>""");
        return sb.ToString();
    }
}
