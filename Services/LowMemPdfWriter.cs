using PdfSharpCore;
using PdfSharpCore.Drawing;
using PdfSharpCore.Fonts;
using PdfSharpCore.Pdf;

namespace MiniStamp.Services;

/// <summary>
/// Bộ dựng PDF thuần managed C# (PdfSharpCore 1.3.65, 0 MB native SkiaSharp) hỗ trợ đầy đủ Unicode tiếng Việt
/// qua font TrueType hệ thống (DejaVu Sans trên Linux Docker, Arial/Segoe UI trên Windows).
/// Chống OOM tuyệt đối trên container 512MB RAM.
/// </summary>
public sealed class LowMemPdfWriter : IDisposable
{
    private static readonly object FontLock = new();
    private static bool _fontResolverInitialized;
    public const string FontFamilyName = "MiniStampViSans";

    private static readonly XColor Brand = XColor.FromArgb(0xBE, 0x12, 0x3C);
    private static readonly XColor BrandTeal = XColor.FromArgb(0x0F, 0x76, 0x6E);
    private static readonly XColor BrandSoft = XColor.FromArgb(0xFF, 0xF1, 0xF2);
    private static readonly XColor Slate = XColor.FromArgb(0x47, 0x55, 0x69);
    private static readonly XColor Ink = XColor.FromArgb(0x0F, 0x17, 0x2A);
    private static readonly XColor Zebra = XColor.FromArgb(0xF8, 0xFA, 0xFC);
    private static readonly XColor Border = XColor.FromArgb(0xCB, 0xD5, 0xE1);

    private readonly PdfDocument _doc;
    private readonly PageOrientation _orientation;
    private readonly string _topLabel;
    private readonly string _title;
    private readonly string _subtitle;
    private readonly string _metaRight;
    private readonly string _footerLeft;
    private readonly bool _omitStandardHeader;

    private const double Margin = 26;
    private const double FooterHeight = 20;

    private readonly List<PdfPage> _pages = new();
    private XGraphics? _gfx;
    private double _y;
    private double _pageWidth;
    private double _pageHeight;
    private double _contentWidth;
    private double _bottomLimit;

    private readonly XFont _fTop;
    private readonly XFont _fTitle;
    private readonly XFont _fSub;
    private readonly XFont _fMeta;
    private readonly XFont _fSection;
    private readonly XFont _fBody;
    private readonly XFont _fBodyBold;
    private readonly XFont _fTh;
    private readonly XFont _fTd;
    private readonly XFont _fTdBold;
    private readonly XFont _fLabel;
    private readonly XFont _fFooter;

    private readonly XBrush _bBrand = new XSolidBrush(Brand);
    private readonly XBrush _bTeal = new XSolidBrush(BrandTeal);
    private readonly XBrush _bBrandSoft = new XSolidBrush(BrandSoft);
    private readonly XBrush _bSlate = new XSolidBrush(Slate);
    private readonly XBrush _bInk = new XSolidBrush(Ink);
    private readonly XBrush _bWhite = XBrushes.White;
    private readonly XBrush _bZebra = new XSolidBrush(Zebra);
    private readonly XPen _pBrand = new XPen(Brand, 1.3);
    private readonly XPen _pBorder = new XPen(Border, 0.5);

    public LowMemPdfWriter(
        string topLabel,
        string title,
        string subtitle,
        string metaRight,
        string footerLeft,
        bool landscape,
        bool omitStandardHeader = false)
    {
        EnsureFontResolver();
        _doc = new PdfDocument();
        _doc.Info.Title = title;
        _doc.Info.Author = "MiniStamp QR Shield";
        _orientation = landscape ? PageOrientation.Landscape : PageOrientation.Portrait;
        _topLabel = topLabel;
        _title = title;
        _subtitle = subtitle;
        _metaRight = metaRight;
        _footerLeft = footerLeft;
        _omitStandardHeader = omitStandardHeader;

        var opts = new XPdfFontOptions(PdfFontEncoding.Unicode);
        _fTop = new XFont(FontFamilyName, 8.0, XFontStyle.Bold, opts);
        _fTitle = new XFont(FontFamilyName, 12.2, XFontStyle.Bold, opts);
        _fSub = new XFont(FontFamilyName, 8.2, XFontStyle.Regular, opts);
        _fMeta = new XFont(FontFamilyName, 7.8, XFontStyle.Regular, opts);
        _fSection = new XFont(FontFamilyName, 9.6, XFontStyle.Bold, opts);
        _fBody = new XFont(FontFamilyName, 10.0, XFontStyle.Regular, opts);
        _fBodyBold = new XFont(FontFamilyName, 10.0, XFontStyle.Bold, opts);
        _fTh = new XFont(FontFamilyName, 7.6, XFontStyle.Bold, opts);
        _fTd = new XFont(FontFamilyName, 7.6, XFontStyle.Regular, opts);
        _fTdBold = new XFont(FontFamilyName, 7.6, XFontStyle.Bold, opts);
        _fLabel = new XFont(FontFamilyName, 7.2, XFontStyle.Regular, opts);
        _fFooter = new XFont(FontFamilyName, 7.4, XFontStyle.Regular, opts);

        StartNewPage();
    }

    public static void EnsureFontResolver()
    {
        if (_fontResolverInitialized) return;
        lock (FontLock)
        {
            if (_fontResolverInitialized) return;
            try
            {
                GlobalFontSettings.FontResolver = new SystemTrueTypeFontResolver();
            }
            catch (InvalidOperationException ex)
            {
                // Keep existing locked font resolver.
                Console.Error.WriteLine($"[MiniStamp] FontResolver already initialized ({ex.GetType().Name})");
            }
            _fontResolverInitialized = true;
        }
    }

    private void StartNewPage()
    {
        _gfx?.Dispose();
        var page = _doc.AddPage();
        page.Size = PageSize.A4;
        page.Orientation = _orientation;
        _pages.Add(page);

        _pageWidth = page.Width.Point;
        _pageHeight = page.Height.Point;
        _contentWidth = _pageWidth - 2 * Margin;
        _bottomLimit = _pageHeight - Margin - FooterHeight;

        _gfx = XGraphics.FromPdfPage(page);
        if (_omitStandardHeader)
            _y = Margin + 4;
        else
            DrawHeader();
    }

    private void DrawHeader()
    {
        var g = _gfx!;
        double y = Margin;
        double rightW = 190;
        double leftW = _contentWidth - rightW - 10;

        g.DrawString(_topLabel, _fTop, _bBrand, new XRect(Margin, y, leftW, 12), XStringFormats.TopLeft);
        y += 12;
        g.DrawString(Truncate(g, _title, _fTitle, leftW), _fTitle, _bTeal, new XRect(Margin, y, leftW, 16), XStringFormats.TopLeft);
        y += 16;
        g.DrawString(Truncate(g, _subtitle, _fSub, leftW), _fSub, _bSlate, new XRect(Margin, y, leftW, 12), XStringFormats.TopLeft);

        g.DrawString(Truncate(g, _metaRight, _fMeta, rightW), _fMeta, _bSlate, new XRect(Margin + leftW + 10, Margin + 14, rightW, 14), XStringFormats.TopRight);

        y = Math.Max(y + 15, Margin + 43);
        g.DrawLine(_pBrand, Margin, y, Margin + _contentWidth, y);
        _y = y + 9;
    }

    private void EnsureSpace(double needed)
    {
        if (_y + needed > _bottomLimit) StartNewPage();
    }

    public void AddSectionHeading(string text)
    {
        EnsureSpace(22);
        _gfx!.DrawString(text, _fSection, _bTeal, new XRect(Margin, _y, _contentWidth, 14), XStringFormats.TopLeft);
        _y += 16;
    }

    public void AddKpiRow(IReadOnlyList<(string Label, string Value)> items)
    {
        if (items.Count == 0) return;
        EnsureSpace(40);
        var g = _gfx!;
        double gap = 8;
        double w = (_contentWidth - gap * (items.Count - 1)) / items.Count;
        for (int i = 0; i < items.Count; i++)
        {
            double x = Margin + i * (w + gap);
            g.DrawRectangle(_pBorder, _bBrandSoft, x, _y, w, 34);
            g.DrawString(Truncate(g, items[i].Label, _fLabel, w - 10), _fLabel, _bSlate, new XRect(x + 6, _y + 4, w - 12, 10), XStringFormats.TopLeft);
            g.DrawString(Truncate(g, items[i].Value, _fSection, w - 10), _fSection, _bInk, new XRect(x + 6, _y + 16, w - 12, 14), XStringFormats.TopLeft);
        }
        _y += 42;
    }

    public void AddParagraph(string text, bool bold = false, double indent = 0, double spacingAfter = 4)
    {
        var font = bold ? _fBodyBold : _fBody;
        var g = _gfx!;
        var lines = WrapTextUnbounded(g, text, font, Math.Max(80, _contentWidth - indent));
        foreach (var line in lines)
        {
            EnsureSpace(15);
            _gfx!.DrawString(line, font, _bInk, new XRect(Margin + indent, _y, _contentWidth - indent, 14), XStringFormats.TopLeft);
            _y += 14.2;
        }
        _y += spacingAfter;
    }

    public void AddDualHeader(string leftTop, string leftBottom, string rightTop, string rightSub, string rightDate)
    {
        EnsureSpace(54);
        var g = _gfx!;
        double half = _contentWidth / 2;
        g.DrawString(leftTop, _fBodyBold, _bInk, new XRect(Margin, _y, half - 8, 14), XStringFormats.TopCenter);
        g.DrawString(rightTop, _fBodyBold, _bInk, new XRect(Margin + half, _y, half, 14), XStringFormats.TopCenter);
        _y += 15;
        g.DrawString(leftBottom, _fBody, _bInk, new XRect(Margin, _y, half - 8, 14), XStringFormats.TopCenter);
        g.DrawString(rightSub, _fBodyBold, _bInk, new XRect(Margin + half, _y, half, 14), XStringFormats.TopCenter);
        _y += 15;
        g.DrawLine(new XPen(Ink, 0.7), Margin + half + 65, _y, Margin + _contentWidth - 65, _y);
        _y += 6;
        g.DrawString(rightDate, _fSub, _bSlate, new XRect(Margin + half, _y, half, 13), XStringFormats.TopCenter);
        _y += 18;
    }

    public void AddCenteredTitle(string title, string? subtitle = null)
    {
        EnsureSpace(42);
        var g = _gfx!;
        var fBig = new XFont(FontFamilyName, 14.0, XFontStyle.Bold, new XPdfFontOptions(PdfFontEncoding.Unicode));
        g.DrawString(title, fBig, _bInk, new XRect(Margin, _y, _contentWidth, 18), XStringFormats.TopCenter);
        _y += 19;
        if (!string.IsNullOrWhiteSpace(subtitle))
        {
            g.DrawString(subtitle, _fBodyBold, _bSlate, new XRect(Margin, _y, _contentWidth, 14), XStringFormats.TopCenter);
            _y += 17;
        }
        _y += 4;
    }

    public void AddSignatureRow(string leftTitle, string leftNote, string rightTitle, string rightNote, string? rightSigner = null)
    {
        EnsureSpace(72);
        var g = _gfx!;
        double half = _contentWidth / 2;
        g.DrawString(leftTitle, _fBodyBold, _bInk, new XRect(Margin, _y + 4, half, 13), XStringFormats.TopLeft);
        var leftLines = leftNote.Split('\n');
        double ly = _y + 18;
        foreach (var l in leftLines)
        {
            g.DrawString(l.Trim(), _fSub, _bSlate, new XRect(Margin, ly, half, 12), XStringFormats.TopLeft);
            ly += 12;
        }

        g.DrawString(rightTitle, _fBodyBold, _bInk, new XRect(Margin + half, _y + 4, half, 13), XStringFormats.TopCenter);
        g.DrawString(rightNote, _fSub, _bSlate, new XRect(Margin + half, _y + 18, half, 12), XStringFormats.TopCenter);
        if (!string.IsNullOrWhiteSpace(rightSigner))
            g.DrawString(rightSigner, _fBodyBold, _bInk, new XRect(Margin + half, _y + 54, half, 13), XStringFormats.TopCenter);
        _y += 70;
    }

    public void AddTable(
        IReadOnlyList<string> headers,
        IReadOnlyList<double> weightHints,
        IReadOnlyList<IReadOnlyList<string>> rows,
        string emptyText = "Không có dữ liệu.",
        string headerHex = "teal")
    {
        int colCount = headers.Count;
        if (colCount == 0) return;

        var hdrBrush = headerHex == "brand" ? _bBrand : _bTeal;
        double totalWeight = weightHints.Count == colCount ? weightHints.Sum() : colCount;
        var colWidths = new double[colCount];
        for (int i = 0; i < colCount; i++)
        {
            double w = weightHints.Count == colCount && weightHints[i] > 0 ? weightHints[i] : 1.0;
            colWidths[i] = _contentWidth * (w / totalWeight);
        }

        void DrawTableHeader()
        {
            EnsureSpace(22);
            var g = _gfx!;
            double x = Margin;
            g.DrawRectangle(hdrBrush, Margin, _y, _contentWidth, 20);
            for (int c = 0; c < colCount; c++)
            {
                g.DrawString(Truncate(g, headers[c], _fTh, colWidths[c] - 6), _fTh, _bWhite,
                    new XRect(x + 3, _y + 5, colWidths[c] - 6, 12), XStringFormats.TopLeft);
                x += colWidths[c];
            }
            _y += 20;
        }

        DrawTableHeader();

        if (rows.Count == 0)
        {
            EnsureSpace(24);
            var g = _gfx!;
            g.DrawRectangle(_pBorder, _bZebra, Margin, _y, _contentWidth, 22);
            g.DrawString(emptyText, _fTd, _bSlate, new XRect(Margin, _y + 6, _contentWidth, 12), XStringFormats.TopCenter);
            _y += 24;
            return;
        }

        for (int r = 0; r < rows.Count; r++)
        {
            var row = rows[r];
            var g = _gfx!;
            var wrappedCells = new List<List<string>>(colCount);
            int maxLines = 1;
            for (int c = 0; c < colCount; c++)
            {
                var val = c < row.Count ? row[c] : "";
                var lines = WrapText(g, val, _fTd, Math.Max(18, colWidths[c] - 6), 2);
                wrappedCells.Add(lines);
                if (lines.Count > maxLines) maxLines = lines.Count;
            }

            double rowH = Math.Max(17, maxLines * 10.2 + 5.5);
            if (_y + rowH > _bottomLimit)
            {
                StartNewPage();
                DrawTableHeader();
                g = _gfx!;
            }

            if (r % 2 == 1)
                g.DrawRectangle(_bZebra, Margin, _y, _contentWidth, rowH);

            double x = Margin;
            for (int c = 0; c < colCount; c++)
            {
                double cy = _y + 3.2;
                foreach (var line in wrappedCells[c])
                {
                    g.DrawString(line, _fTd, _bInk, new XRect(x + 3, cy, colWidths[c] - 6, 10.2), XStringFormats.TopLeft);
                    cy += 10.2;
                }
                x += colWidths[c];
            }
            g.DrawLine(_pBorder, Margin, _y + rowH, Margin + _contentWidth, _y + rowH);
            _y += rowH;
        }
        _y += 7;
    }

    public void AddThermalQrLabelGrid(IReadOnlyList<(string QrId, string Pin, string Product, string OrderNo, byte[] QrPng)> labels)
    {
        if (labels.Count == 0) return;
        const int cols = 3;
        const double gap = 10;
        double cardW = (_contentWidth - gap * (cols - 1)) / cols;
        double cardH = 88;
        int col = 0;

        for (int i = 0; i < labels.Count; i++)
        {
            if (col == 0) EnsureSpace(cardH + 8);
            var g = _gfx!;
            var item = labels[i];
            double x = Margin + col * (cardW + gap);

            g.DrawRectangle(_pBorder, _bWhite, x, _y, cardW, cardH);
            g.DrawRectangle(_bBrand, x, _y, cardW, 14);
            g.DrawString($"TEM QR CHỐNG GIẢ · {item.OrderNo}", _fLabel, _bWhite, new XRect(x + 6, _y + 2.5, cardW - 12, 10), XStringFormats.TopLeft);

            if (item.QrPng.Length > 0)
            {
                using var img = XImage.FromStream(() => new MemoryStream(item.QrPng));
                g.DrawImage(img, x + 6, _y + 19, 58, 58);
            }

            double tx = x + 70;
            double tw = cardW - 76;
            g.DrawString(Truncate(g, item.Product, _fTdBold, tw), _fTdBold, _bInk, new XRect(tx, _y + 20, tw, 12), XStringFormats.TopLeft);
            g.DrawString($"ID: {item.QrId}", _fTdBold, _bTeal, new XRect(tx, _y + 35, tw, 12), XStringFormats.TopLeft);
            g.DrawString($"PIN: {item.Pin}", _fTdBold, _bBrand, new XRect(tx, _y + 49, tw, 12), XStringFormats.TopLeft);
            g.DrawString("Quét QR xác thực chính hãng", _fLabel, _bSlate, new XRect(tx, _y + 66, tw, 10), XStringFormats.TopLeft);

            col++;
            if (col == cols || i == labels.Count - 1)
            {
                col = 0;
                _y += cardH + gap;
            }
        }
    }

    public byte[] Finish()
    {
        _gfx?.Dispose();
        _gfx = null;

        int total = _pages.Count;
        for (int i = 0; i < total; i++)
        {
            var page = _pages[i];
            using var g = XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Append);
            double pw = page.Width.Point;
            double ph = page.Height.Point;
            double fy = ph - Margin - 11;
            g.DrawLine(_pBorder, Margin, fy - 4, pw - Margin, fy - 4);
            g.DrawString(_footerLeft, _fFooter, _bSlate, new XRect(Margin, fy, pw - 2 * Margin - 90, 12), XStringFormats.TopLeft);
            g.DrawString($"Trang {i + 1} / {total}", _fFooter, _bSlate, new XRect(pw - Margin - 90, fy, 90, 12), XStringFormats.TopRight);
        }

        using var ms = new MemoryStream();
        _doc.Save(ms, false);
        return ms.ToArray();
    }

    public void Dispose()
    {
        _gfx?.Dispose();
        _doc.Dispose();
    }

    private static string Truncate(XGraphics g, string text, XFont font, double maxWidth)
    {
        if (string.IsNullOrEmpty(text)) return "";
        if (g.MeasureString(text, font).Width <= maxWidth) return text;
        int len = text.Length;
        while (len > 1 && g.MeasureString(text[..len] + "…", font).Width > maxWidth) len--;
        return len <= 1 ? text[..1] : text[..len] + "…";
    }

    private static List<string> WrapTextUnbounded(XGraphics g, string text, XFont font, double maxWidth)
    {
        var result = new List<string>();
        if (string.IsNullOrWhiteSpace(text)) return result;
        var clean = text.Replace('\r', ' ').Replace('\n', ' ').Trim();
        var words = clean.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var cur = "";
        foreach (var w in words)
        {
            var candidate = cur.Length == 0 ? w : $"{cur} {w}";
            if (g.MeasureString(candidate, font).Width <= maxWidth) cur = candidate;
            else
            {
                if (cur.Length > 0) result.Add(cur);
                cur = w;
            }
        }
        if (cur.Length > 0) result.Add(cur);
        return result;
    }

    private static List<string> WrapText(XGraphics g, string text, XFont font, double maxWidth, int maxLines)
    {
        var result = new List<string>();
        if (string.IsNullOrWhiteSpace(text)) { result.Add(""); return result; }
        var clean = text.Replace('\r', ' ').Replace('\n', ' ').Trim();
        if (g.MeasureString(clean, font).Width <= maxWidth) { result.Add(clean); return result; }

        var words = clean.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var cur = "";
        foreach (var w in words)
        {
            var candidate = cur.Length == 0 ? w : $"{cur} {w}";
            if (g.MeasureString(candidate, font).Width <= maxWidth) cur = candidate;
            else
            {
                if (cur.Length > 0)
                {
                    result.Add(cur);
                    if (result.Count >= maxLines)
                    {
                        result[^1] = Truncate(g, result[^1] + " " + w, font, maxWidth);
                        return result;
                    }
                    cur = g.MeasureString(w, font).Width <= maxWidth ? w : Truncate(g, w, font, maxWidth);
                }
                else
                {
                    result.Add(Truncate(g, w, font, maxWidth));
                    if (result.Count >= maxLines) return result;
                    cur = "";
                }
            }
        }
        if (cur.Length > 0 && result.Count < maxLines) result.Add(cur);
        return result.Count == 0 ? new List<string> { "" } : result;
    }

    private sealed class SystemTrueTypeFontResolver : IFontResolver
    {
        private readonly byte[] _regular;
        private readonly byte[] _bold;
        private readonly byte[] _italic;

        public string DefaultFontName => FontFamilyName;

        public SystemTrueTypeFontResolver()
        {
            _regular = LoadFirstFont(
                "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf",
                "/usr/share/fonts/truetype/liberation/LiberationSans-Regular.ttf",
                @"C:\Windows\Fonts\arial.ttf",
                @"C:\Windows\Fonts\segoeui.ttf",
                @"C:\Windows\Fonts\tahoma.ttf");

            _bold = LoadFirstFontOrNull(
                "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf",
                "/usr/share/fonts/truetype/liberation/LiberationSans-Bold.ttf",
                @"C:\Windows\Fonts\arialbd.ttf",
                @"C:\Windows\Fonts\segoeuib.ttf",
                @"C:\Windows\Fonts\tahomabd.ttf") ?? _regular;

            _italic = LoadFirstFontOrNull(
                "/usr/share/fonts/truetype/dejavu/DejaVuSans-Oblique.ttf",
                "/usr/share/fonts/truetype/liberation/LiberationSans-Italic.ttf",
                @"C:\Windows\Fonts\ariali.ttf",
                @"C:\Windows\Fonts\segoeuii.ttf") ?? _regular;
        }

        private static byte[] LoadFirstFont(params string[] paths) =>
            LoadFirstFontOrNull(paths) ?? throw new FileNotFoundException($"Không tìm thấy font TrueType Unicode tiếng Việt: {string.Join(", ", paths)}");

        private static byte[]? LoadFirstFontOrNull(params string[] paths)
        {
            foreach (var p in paths)
            {
                if (File.Exists(p)) return File.ReadAllBytes(p);
            }
            return null;
        }

        public byte[] GetFont(string faceName) => faceName switch
        {
            "ms-bold" => _bold,
            "ms-italic" => _italic,
            _ => _regular
        };

        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            if (isBold) return new FontResolverInfo("ms-bold");
            if (isItalic) return new FontResolverInfo("ms-italic");
            return new FontResolverInfo("ms-regular");
        }
    }
}
