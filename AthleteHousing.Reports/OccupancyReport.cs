using AthleteHousing.Core.Entities;
using AthleteHousing.Core.Repositories;
using AthleteHousing.Reports.Builders;
using Serilog;

namespace AthleteHousing.Reports;

public sealed class OccupancyReport(IPlacementRepository placements, IRoomRepository rooms, ILogger log) : Report(log)
{
    public void Save(string path, DateOnly date) =>
        SaveReport(path, new { Date = date }, output =>
        {
            var slices = CountByRoomType(placements.GetAll(), rooms.GetAll(), date);
            var pdf = new PdfBuilder();
            pdf.AddTitle("Проживание спортсменов");
            pdf.AddText($"На {date:dd.MM.yyyy} в гостиницах проживает {slices.Sum(s => s.Count)} чел.");
            if (slices.Length == 0)
                pdf.AddText("На выбранную дату нет активных размещений.");
            else
            {
                pdf.AddText("Распределение спортсменов по типам номеров");
                pdf.AddPieChart(slices);
            }
            pdf.Save(output);
        });

    public static (string Label, int Count)[] CountByRoomType(IEnumerable<Placement> stays,
        IEnumerable<Room> availableRooms, DateOnly date) =>
        stays.Where(p => p.IsActive(date))
            .Join(availableRooms, p => p.RoomId, r => r.Id, (_, room) => room.Type)
            .GroupBy(type => type)
            .OrderBy(g => g.Key)
            .Select(g => (Label: $"{(int)g.Key}-местный", Count: g.Count()))
            .ToArray();
}
