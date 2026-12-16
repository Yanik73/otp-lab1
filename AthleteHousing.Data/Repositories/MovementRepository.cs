using AthleteHousing.Core.Repositories;
using Serilog;

namespace AthleteHousing.Data.Repositories;

public sealed class MovementRepository(Func<DataContext> createContext, ILogger log)
    : DatabaseRepository(createContext, log), IMovementRepository
{
    public IReadOnlyList<RoomMovement> GetForPeriod(DateOnly start, DateOnly end) =>
        Read("Чтение заездов и выездов", db =>
        {
            // Concat даёт UNION ALL. Два спортсмена могут заехать в один номер в один день.
            var entries = db.CheckIns.Select(x => new { x.RoomId, x.Date, IsCheckIn = true });
            var exits = db.CheckOuts.Select(x => new { x.RoomId, x.Date, IsCheckIn = false });

            return (from movement in entries.Concat(exits)
                    where movement.Date >= start && movement.Date <= end
                    join room in db.Rooms on movement.RoomId equals room.Id
                    join hotel in db.Hotels on room.HotelId equals hotel.Id
                    select new RoomMovement(room.Id, hotel.Name, room.Number, movement.Date, movement.IsCheckIn))
                .ToArray();
        });
}
