using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace AthleteHousing.Reports.Builders;

public sealed class ExcelBuilder
{
    private enum Style : uint { Normal, Title, Text, Header, Body, Date, Total }

    private readonly SheetData _data = new();
    private readonly Columns _columns = new();
    private readonly MergeCells _merged = new();

    public void AddTitle(string title) => AddLine(title, Style.Title, 32);
    public void AddText(string text) => AddLine(text, Style.Text, 24);

    private void AddLine(string text, Style style, double height) =>
        _data.Append(new Row(CellFor(text, style)) { Height = height, CustomHeight = true });

    public void AddTable(double[] widths, string[] headers, IEnumerable<object[]> rows, object[] total)
    {
        if (widths.Length is < 1 or > 26 || widths.Any(w => !double.IsFinite(w) || w <= 0 || w > 255) ||
            headers.Length != widths.Length || headers.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("Проверьте заголовки и ширину столбцов таблицы.");

        for (int i = 0; i < widths.Length; i++)
            _columns.Append(new Column { Min = (uint)i + 1, Max = (uint)i + 1,
                Width = widths[i], CustomWidth = true });

        if (widths.Length > 1)
        {
            char last = (char)('A' + widths.Length - 1);
            for (int i = 1; i <= _data.ChildElements.Count; i++)
                _merged.Append(new MergeCell { Reference = $"A{i}:{last}{i}" });
        }

        void AddRow(object[] values, Style style)
        {
            if (values.Length != widths.Length)
                throw new ArgumentException("Число значений в строке не совпадает с числом столбцов.");
            var row = new Row(values.Select(value => CellFor(value, style)));
            if (style != Style.Body)
            {
                row.Height = 24;
                row.CustomHeight = true;
            }
            _data.Append(row);
        }

        AddRow(headers, Style.Header);
        foreach (var values in rows)
            AddRow(values, Style.Body);
        AddRow(total, Style.Total);
    }

    private static Cell CellFor(object value, Style style) => value switch
    {
        int count => new Cell { DataType = CellValues.Number, CellValue = new CellValue(count),
            StyleIndex = (uint)style },
        DateOnly day => new Cell { DataType = CellValues.Number, StyleIndex = (uint)Style.Date,
            CellValue = new CellValue(day.ToDateTime(TimeOnly.MinValue).ToOADate()) },
        string text => new Cell(new InlineString(new Text(text) { Space = SpaceProcessingModeValues.Preserve }))
            { DataType = CellValues.InlineString, StyleIndex = (uint)style },
        _ => throw new ArgumentException("Неподдерживаемый тип ячейки.")
    };

    private static Stylesheet Styles()
    {
        static Font Typeface(int size, string color, bool bold = false)
        {
            return new Font
            {
                FontName = new FontName { Val = "Arial" }, FontSize = new FontSize { Val = size },
                Color = new Color { Rgb = color }, Bold = bold ? new Bold() : null
            };
        }

        static Fill Solid(string color) => new(new PatternFill(new ForegroundColor { Rgb = color })
            { PatternType = PatternValues.Solid });

        static CellFormat Format(uint font, uint fill, bool border, bool centered = false, uint number = 0) =>
            new(new Alignment { Horizontal = centered ? HorizontalAlignmentValues.Center : HorizontalAlignmentValues.General,
                Vertical = VerticalAlignmentValues.Center, WrapText = border })
            {
                FontId = font, FillId = fill, BorderId = border ? 1u : 0u, NumberFormatId = number,
                ApplyAlignment = true, ApplyFont = true, ApplyFill = true, ApplyBorder = true,
                ApplyNumberFormat = number != 0
            };

        var edges = new Border(new LeftBorder(), new RightBorder(), new TopBorder(), new BottomBorder());
        foreach (var edge in edges.Elements<BorderPropertiesType>())
        {
            edge.Style = BorderStyleValues.Thin;
            edge.Color = new Color { Rgb = "FFB9CDD2" };
        }

        return new Stylesheet(
            new NumberingFormats(new NumberingFormat { NumberFormatId = 164, FormatCode = "dd\\.mm\\.yyyy" }) { Count = 1 },
            new Fonts(Typeface(11, "FF172F40"), Typeface(16, "FF164759", true),
                Typeface(11, "FF425669"), Typeface(11, "FFFFFFFF", true), Typeface(11, "FF164759", true)) { Count = 5 },
            new Fills(new Fill(new PatternFill { PatternType = PatternValues.None }),
                new Fill(new PatternFill { PatternType = PatternValues.Gray125 }),
                Solid("FF164759"), Solid("FFDDF2EE")) { Count = 4 },
            new Borders(new Border(), edges) { Count = 2 },
            new CellStyleFormats(new CellFormat()) { Count = 1 },
            // Индексы стилей соответствуют порядку значений Style.
            new CellFormats(new CellFormat(), Format(1, 0, false), Format(2, 0, false),
                Format(3, 2, true, true), Format(0, 0, true), Format(0, 0, true, true, 164),
                Format(4, 3, true)) { Count = 7 },
            new CellStyles(new CellStyle { Name = "Normal", FormatId = 0, BuiltinId = 0 }) { Count = 1 });
    }

    public void Save(Stream output)
    {
        uint index = 0;
        foreach (var row in _data.Elements<Row>())
        {
            row.RowIndex = ++index;
            char column = 'A';
            foreach (var cell in row.Elements<Cell>())
                cell.CellReference = $"{column++}{index}";
        }

        using var file = SpreadsheetDocument.Create(output, SpreadsheetDocumentType.Workbook);
        var book = file.AddWorkbookPart();
        book.AddNewPart<WorkbookStylesPart>().Stylesheet = Styles();
        var part = book.AddNewPart<WorksheetPart>();
        part.Worksheet = new Worksheet(
            new SheetProperties(new PageSetupProperties { FitToPage = true }),
            new SheetViews(new SheetView { WorkbookViewId = 0, ShowGridLines = false }),
            new SheetFormatProperties { DefaultRowHeight = 21 }, _columns, _data);
        if (_merged.HasChildren) part.Worksheet.Append(_merged);
        part.Worksheet.Append(new PageSetup { FitToWidth = 1, FitToHeight = 0, PaperSize = 9 });
        book.Workbook = new Workbook(new Sheets(new Sheet
            { Id = book.GetIdOfPart(part), SheetId = 1, Name = "Заезды и выезды" }));
    }
}
