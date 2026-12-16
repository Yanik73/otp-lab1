using AthleteHousing.Core.Repositories;
using AthleteHousing.Reports.Builders;
using Serilog;

namespace AthleteHousing.Reports;

public sealed class MovementReport(IMovementRepository movements, ILogger log) : Report(log)
{
    public void Save(string path, DateOnly start, DateOnly end) =>
        SaveReport(path, new { Start = start, End = end }, output =>
        {
            if (start > end)
                throw new ArgumentException("Начало периода не может быть позже его окончания.");

            var rows = movements.GetForPeriod(start, end)
                .GroupBy(m => new { m.Date, m.RoomId, m.Hotel, m.Number })
                .Select(g => new
                {
                    g.Key.Date, g.Key.Hotel, g.Key.Number,
                    Arrivals = g.Count(m => m.IsCheckIn),
                    Departures = g.Count(m => !m.IsCheckIn)
                })
                .OrderBy(x => x.Date).ThenBy(x => x.Hotel).ThenBy(x => x.Number)
                .ToArray();

            var excel = new ExcelBuilder();
            excel.AddTitle("Заезды и выезды спортсменов");
            excel.AddText($"С {start:dd.MM.yyyy} по {end:dd.MM.yyyy} включительно");
            if (rows.Length == 0)
                excel.AddText("За этот период заездов и выездов нет.");
            excel.AddTable([17, 30, 14, 14, 14],
                ["Дата", "Гостиница", "Номер", "Заезды", "Выезды"],
                rows.Select(r => new object[] { r.Date, r.Hotel, r.Number, r.Arrivals, r.Departures }),
                ["Итого", "", "", rows.Sum(r => r.Arrivals), rows.Sum(r => r.Departures)]);
            excel.Save(output);
        });
}
