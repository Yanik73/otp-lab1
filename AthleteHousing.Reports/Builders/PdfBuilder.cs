using System.Globalization;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using PdfSharp.Fonts;

namespace AthleteHousing.Reports.Builders;

public sealed class PdfBuilder
{
    private readonly Document _document = new();
    private readonly Section _section;
    private static readonly Color Ink = Color.FromRgb(22, 71, 89);
    private static readonly Color[] Palette =
        [Color.FromRgb(24, 90, 132), Color.FromRgb(12, 151, 139), Color.FromRgb(232, 150, 43)];

    static PdfBuilder() => GlobalFontSettings.FontResolver ??= new ReportFonts();

    public PdfBuilder()
    {
        var normal = _document.Styles[StyleNames.Normal]!;
        normal.Font.Name = "Arial";
        normal.Font.Size = 12;
        normal.Font.Color = Ink;
        normal.ParagraphFormat.SpaceAfter = 9;
        _section = _document.AddSection();
        _section.PageSetup.PageFormat = PageFormat.A4;
        _section.PageSetup.LeftMargin = _section.PageSetup.RightMargin = Unit.FromCentimeter(2);
        _section.PageSetup.TopMargin = Unit.FromCentimeter(2);
    }

    public void AddTitle(string title)
    {
        _document.Info.Title = title;
        var heading = _section.AddParagraph(title);
        heading.Format.Font.Size = 21;
        heading.Format.Font.Bold = true;
    }

    public void AddText(string text) => _section.AddParagraph(text);

    public void AddPieChart(IReadOnlyList<(string Label, int Count)> slices)
    {
        if (slices.Count == 0 || slices.Count > Palette.Length || slices.Any(s => s.Count <= 0))
            throw new ArgumentException("Для диаграммы нужно от одной до трёх групп с положительными значениями.");

        var chart = _section.AddChart(ChartType.Pie2D);
        chart.Width = Unit.FromCentimeter(16.8);
        chart.Height = Unit.FromCentimeter(10);
        chart.Left = ShapePosition.Center;
        var series = chart.SeriesCollection.AddSeries();
        for (int i = 0; i < slices.Count; i++)
        {
            var point = series.Add(slices[i].Count);
            point.FillFormat.Color = Palette[i];
            point.LineFormat.Color = slices.Count == 1 ? Palette[i] : Colors.White;
        }

        // Легенда с числами остаётся читаемой даже у очень узких секторов.
        _section.AddParagraph().Format.Font.Size = 6;
        var table = _section.AddTable();
        table.AddColumn(Unit.FromCentimeter(0.5));
        table.AddColumn(Unit.FromCentimeter(8));
        table.AddColumn(Unit.FromCentimeter(4.5));
        table.AddColumn(Unit.FromCentimeter(3.5));
        table.TopPadding = table.BottomPadding = 7;

        void Row(Color color, string label, string count, string share, bool header = false)
        {
            var row = table.AddRow();
            row.Format.SpaceAfter = 0;
            row.Format.Font.Bold = header;
            row.Shading.Color = header ? Ink : Color.FromRgb(239, 246, 248);
            if (header) row.Format.Font.Color = Colors.White;
            row.Cells[0].Shading.Color = color;
            row.Cells[1].AddParagraph(label);
            row.Cells[2].AddParagraph(count).Format.Alignment = ParagraphAlignment.Center;
            row.Cells[3].AddParagraph(share).Format.Alignment = ParagraphAlignment.Center;
            row.Borders.Bottom.Width = 2;
            row.Borders.Bottom.Color = Colors.White;
        }

        Row(Ink, "Тип номера", "Спортсменов", "Доля", true);
        int total = slices.Sum(s => s.Count);
        for (int i = 0; i < slices.Count; i++)
        {
            var (label, count) = slices[i];
            string share = (100.0 * count / total).ToString("0.#", CultureInfo.GetCultureInfo("ru-RU"));
            Row(Palette[i], label, count.ToString(), share + " %");
        }
    }

    public void Save(Stream output)
    {
        var renderer = new PdfDocumentRenderer { Document = _document };
        renderer.RenderDocument();
        renderer.PdfDocument.Save(output, closeStream: false);
    }

    private sealed class ReportFonts : IFontResolver
    {
        public FontResolverInfo ResolveTypeface(string familyName, bool bold, bool italic) =>
            new(bold ? "Bold" : "Regular");

        public byte[] GetFont(string faceName)
        {
            string path = OperatingSystem.IsWindows()
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
                    faceName == "Bold" ? "arialbd.ttf" : "arial.ttf")
                : $"/usr/share/fonts/truetype/dejavu/DejaVuSans{(faceName == "Bold" ? "-Bold" : "")}.ttf";
            return File.ReadAllBytes(path);
        }
    }
}
