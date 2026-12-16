using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace AthleteHousing.Reports.Builders;

public sealed class WordBuilder
{
    private readonly Body _body = new();

    public void AddTitle(string title, bool main = false)
    {
        var paragraph = ParagraphOf(title, main ? 38 : 28, true, main ? "111C27" : "135A67");
        paragraph.ParagraphProperties!.PrependChild(new KeepNext());
        paragraph.ParagraphProperties.SpacingBetweenLines = new SpacingBetweenLines
            { Before = main ? "0" : "220", After = "100" };
        _body.Append(paragraph);
    }

    public void AddText(string text) => _body.Append(ParagraphOf(text, 21, false, "425669"));

    // Ширины задаются в двадцатых долях пункта (twips). Первая строка содержит шапку.
    public void AddTable(int[] widths, IReadOnlyList<string[]> rows)
    {
        if (widths.Length == 0 || widths.Any(w => w <= 0) || rows.Count == 0 ||
            rows.Any(row => row.Length != widths.Length))
            throw new ArgumentException("Для каждого столбца укажите заголовок, ширину и значение.");

        var borders = new TableBorders(new TopBorder(), new LeftBorder(), new BottomBorder(),
            new RightBorder(), new InsideHorizontalBorder(), new InsideVerticalBorder());
        foreach (var border in borders.Elements<BorderType>())
        {
            border.Val = BorderValues.Single;
            border.Color = "B9CDD2";
            border.Size = 5;
        }

        var table = new Table(
            new TableProperties(new TableWidth { Type = TableWidthUnitValues.Dxa, Width = widths.Sum().ToString() },
                borders, new TableLayout { Type = TableLayoutValues.Fixed }),
            new TableGrid(widths.Select(w => new GridColumn { Width = w.ToString() })));

        TableRow MakeRow(string[] values, bool header)
        {
            var row = new TableRow(new TableRowProperties(new CantSplit()));
            if (header)
                row.TableRowProperties!.Append(new TableHeader());
            row.Append(values.Select((value, i) => new TableCell(
                new TableCellProperties(new TableCellWidth
                    { Width = widths[i].ToString(), Type = TableWidthUnitValues.Dxa },
                    new Shading { Val = ShadingPatternValues.Clear, Fill = header ? "164759" : "FFFFFF" }),
                ParagraphOf(value, 20, header, header ? "FFFFFF" : "162D3A"))));
            return row;
        }

        table.Append(MakeRow(rows.First(), true));
        table.Append(rows.Skip(1).Select(values => MakeRow(values, false)));
        _body.Append(table);
        if (rows.Count == 1)
            AddText("В справочнике пока нет записей.");
    }

    private static Paragraph ParagraphOf(string text, int size, bool bold, string color) =>
        new(new ParagraphProperties(new SpacingBetweenLines { Before = "60", After = "60" }),
            new Run(new RunProperties(new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
                new Bold { Val = bold }, new Color { Val = color }, new FontSize { Val = size.ToString() }),
                new Text(text) { Space = SpaceProcessingModeValues.Preserve }));

    public void Save(Stream output)
    {
        using var file = WordprocessingDocument.Create(output, WordprocessingDocumentType.Document);
        _body.Append(new SectionProperties(new PageSize { Width = 11906, Height = 16838 },
            new PageMargin { Top = 1000, Bottom = 1000, Left = 1080, Right = 1080,
                Gutter = 0, Header = 500, Footer = 500 }));
        file.AddMainDocumentPart().Document = new Document(_body);
    }
}
