using AthleteHousing.Core.Entities;
using AthleteHousing.Core.Repositories;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace AthleteHousing.Data.Repositories;

public sealed class PlacementRepository(Func<DataContext> createContext, ILogger log)
    : DatabaseRepository(createContext, log), IPlacementRepository
{
    public IReadOnlyList<Placement> GetAll() => Read("Чтение журнала размещений",
        db => db.Placements.AsNoTracking().OrderByDescending(p => p.CheckIn).ToArray());

    public void Add(Placement placement)
    {
        ArgumentNullException.ThrowIfNull(placement);
        Log.Information("Запрошено размещение спортсмена {AthleteId} в номере {RoomId} с {CheckIn} до {CheckOut}",
            placement.AthleteId, placement.RoomId, placement.CheckIn, placement.CheckOut);

        Write("Добавление размещения", placement.Id, db =>
        {
            if (!db.Athletes.Any(a => a.Id == placement.AthleteId))
                throw new InvalidOperationException("Спортсмен не найден.");
            var room = db.Rooms.Find(placement.RoomId)
                ?? throw new InvalidOperationException("Номер не найден.");

            var overlaps = db.Placements.AsNoTracking().Where(p =>
                p.CheckIn < placement.CheckOut && placement.CheckIn < p.CheckOut);
            if (overlaps.Any(p => p.AthleteId == placement.AthleteId))
                throw new InvalidOperationException("У спортсмена уже есть размещение на эти даты.");

            var roomStays = overlaps.Where(p => p.RoomId == room.Id).ToArray();
            // Occupancy can increase only at a check-in.
            var datesToCheck = roomStays.Select(p => p.CheckIn)
                .Where(date => date > placement.CheckIn).Append(placement.CheckIn).Distinct();
            if (datesToCheck.Any(date => roomStays.Count(p => p.IsActive(date)) >= room.Capacity))
                throw new InvalidOperationException("На одну из выбранных дат в этом номере нет свободных мест.");

            db.Placements.Add(placement);
        });
    }
}
