using AthleteHousing.Core.Entities;
using AthleteHousing.Core.Repositories;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace AthleteHousing.Data.Repositories;

public sealed class RoomRepository(Func<DataContext> createContext, ILogger log)
    : CatalogRepository<Room>(createContext, log, r => r.Id), IRoomRepository
{
    public IReadOnlyList<Room> GetByHotel(Guid hotelId) =>
        Read("Чтение номеров гостиницы",
            db => OrderBy(db.Rooms.AsNoTracking().Where(r => r.HotelId == hotelId)).ToArray(), hotelId);

    protected override IQueryable<Room> OrderBy(IQueryable<Room> query) =>
        query.OrderBy(r => r.Number);

    protected override void Validate(DataContext db, Room room, Room? current)
    {
        if (!db.Hotels.Any(h => h.Id == room.HotelId))
            throw new InvalidOperationException("Гостиница не найдена.");

        if (db.Rooms.Any(r => r.Id != room.Id && r.HotelId == room.HotelId &&
            r.Number.ToLower() == room.Number.ToLower()))
            throw new InvalidOperationException("В этой гостинице уже есть комната с таким номером.");

        if (current is null)
            return;
        if (current.HotelId != room.HotelId)
            throw new InvalidOperationException("Номер привязан к своей гостинице.");
        if (current.Type != room.Type && db.Placements.Any(p => p.RoomId == room.Id))
            throw new InvalidOperationException("Тип номера нельзя изменить, пока номер указан в журнале.");
    }

    protected override void ValidateDelete(DataContext db, Guid id)
    {
        if (db.Placements.Any(p => p.RoomId == id))
            throw new InvalidOperationException("Номер указан в журнале размещений.");
    }
}
