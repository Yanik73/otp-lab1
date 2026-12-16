using AthleteHousing.Core.Entities;
using AthleteHousing.Core.Entities.Enums;
using AthleteHousing.Core.Repositories;
using AthleteHousing.Core.Repositories.Implementations;
using AthleteHousing.Reports.Builders;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Validation;
using PdfSharp.Pdf.IO;
using Serilog;
using Xunit;
using Word = DocumentFormat.OpenXml.Wordprocessing;

namespace AthleteHousing.Reports.Tests;

public sealed class ReportTests : IDisposable
{
    private static readonly DateOnly Day = new(2026, 12, 12);
    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("housing-tests-");
    private readonly Serilog.Core.Logger _log = new LoggerConfiguration().CreateLogger();

    private string FilePath(string extension) => Path.Combine(_folder.FullName, $"report.{extension}");

    public void Dispose()
    {
        _log.Dispose();
        _folder.Delete(recursive: true);
    }

    private CatalogReport Catalogs() => new(new SportTypeRepositoryStub(), new AthleteRepositoryStub(),
        new HotelTypeRepositoryStub(), new HotelRepositoryStub(), new RoomRepositoryStub(), _log);

    [Fact]
    public void WordIncludesOnlySelectedCatalogsEvenWhenEmpty()
    {
        string path = FilePath("docx");
        Catalogs().Save(path, [Catalog.Athletes, Catalog.Rooms]);
        using var file = WordprocessingDocument.Open(path, false);
        Assert.Empty(new OpenXmlValidator().Validate(file));
        var body = file.MainDocumentPart!.Document!.Body!;
        Assert.Equal(2, body.Elements<Word.Table>().Count());
        Assert.Contains("Спортсмены", body.InnerText);
        Assert.Contains("Номера", body.InnerText);
        Assert.DoesNotContain("Типы гостиниц", body.InnerText);
    }

    [Fact]
    public void EmptySelectionDoesNotOverwriteFile()
    {
        string path = FilePath("docx");
        File.WriteAllText(path, "До выгрузки");
        Assert.Throws<ArgumentException>(() => Catalogs().Save(path, []));
        Assert.Equal("До выгрузки", File.ReadAllText(path));
    }

    private sealed class Movements(params RoomMovement[] data) : IMovementRepository
    {
        public IReadOnlyList<RoomMovement> GetForPeriod(DateOnly start, DateOnly end) =>
            data.Where(x => start <= x.Date && x.Date <= end).ToArray();
    }

    [Fact]
    public void ExcelCountsBothKindsOfEventAndKeepsDistinctRoomsSeparate()
    {
        var entry = new RoomMovement(Guid.NewGuid(), "Волга", "001", Day, true);
        var movements = new Movements(entry, entry, entry with { IsCheckIn = false },
            entry with { RoomId = Guid.NewGuid(), Hotel = "Ока" }, entry with { Date = Day.AddDays(-1) });
        string path = FilePath("xlsx");
        new MovementReport(movements, _log).Save(path, Day, Day);
        using var file = SpreadsheetDocument.Open(path, false);
        Assert.Empty(new OpenXmlValidator().Validate(file));
        var rows = file.WorkbookPart!.WorksheetParts.Single().Worksheet!.Descendants<Row>().ToArray();
        Assert.Equal(6, rows.Length);
        var first = rows[3].Elements<Cell>().ToArray();
        Assert.Equal("001", first[2].InnerText);
        Assert.Equal("2", first[3].InnerText);
        Assert.Equal("1", first[4].InnerText);
        Assert.Equal(CellValues.Number, first[3].DataType!.Value);
        Assert.Equal(["Итого", "", "", "3", "1"], rows.Last().Elements<Cell>().Select(c => c.InnerText));
    }

    [Fact]
    public void ExcelEmptyPeriodHasZeroTotals()
    {
        string path = FilePath("xlsx");
        new MovementReport(new MovementRepositoryStub(), _log).Save(path, Day, Day);
        using var file = SpreadsheetDocument.Open(path, false);
        var rows = file.WorkbookPart!.WorksheetParts.Single().Worksheet!.Descendants<Row>();
        Assert.Equal(["Итого", "", "", "0", "0"], rows.Last().Elements<Cell>().Select(c => c.InnerText));
    }

    [Fact]
    public void ExcelRejectsReversedDates() =>
        Assert.Throws<ArgumentException>(() =>
            new MovementReport(new MovementRepositoryStub(), _log).Save(FilePath("xlsx"), Day.AddDays(1), Day));

    [Fact]
    public void ExcelRejectsMissingColumn() =>
        Assert.Throws<ArgumentException>(() => new ExcelBuilder().AddTable([20, 20],
            ["Номер", "Заезды"], [new object[] { "101" }], ["Итого", 0]));

    [Fact]
    public void PieCountsAthletesAndExcludesTheDayOfDeparture()
    {
        var sport = SportType.CreateEntity("Бокс");
        var hotel = Hotel.CreateEntity("Волга", HotelType.CreateEntity("Спортивная"));
        var room = Room.CreateEntity(hotel, "202", RoomType.Double);
        var a = Athlete.CreateEntity("Анна", sport, "КМС");
        var b = Athlete.CreateEntity("Иван", sport, "КМС");
        var stays = new[]
        {
            Placement.CreateEntity(a, room, Day, Day.AddDays(1)),
            Placement.CreateEntity(b, room, Day, Day.AddDays(2))
        };
        Assert.Equal(("2-местный", 2), Assert.Single(OccupancyReport.CountByRoomType(stays, [room], Day)));
        Assert.Equal(("2-местный", 1), Assert.Single(OccupancyReport.CountByRoomType(stays, [room], Day.AddDays(1))));
        Assert.Empty(OccupancyReport.CountByRoomType(stays, [room], Day.AddDays(2)));
    }

    [Fact]
    public void PdfWithoutActivePlacementsOpens()
    {
        string path = FilePath("pdf");
        new OccupancyReport(new PlacementRepositoryStub(), new RoomRepositoryStub(), _log).Save(path, Day);
        using var pdf = PdfReader.Open(path, PdfDocumentOpenMode.Import);
        Assert.Equal(1, pdf.PageCount);
        Assert.Equal("Проживание спортсменов", pdf.Info.Title);
    }

    [Fact]
    public void PdfWithPieOpens()
    {
        var builder = new PdfBuilder();
        builder.AddTitle("Проживание");
        builder.AddPieChart([("1-местный", 1), ("2-местный", 2), ("3-местный", 3)]);
        using var stream = new MemoryStream();
        builder.Save(stream);
        stream.Position = 0;
        using var pdf = PdfReader.Open(stream, PdfDocumentOpenMode.Import);
        Assert.Equal(1, pdf.PageCount);
    }
}
