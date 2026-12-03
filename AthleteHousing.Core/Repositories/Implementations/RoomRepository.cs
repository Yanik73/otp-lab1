using AthleteHousing.Core.Entities;

namespace AthleteHousing.Core.Repositories.Implementations;

public sealed class RoomRepository(InMemoryStore store)
    : CatalogRepository<Room>(store.Rooms, r => r.Id, r => r.Number), IRoomRepository
{
    public IReadOnlyList<Room> GetByHotel(Guid hotelId) => GetAll().Where(r => r.HotelId == hotelId).ToArray();

    protected override void Validate(Room room)
    {
        if (!store.Hotels.ContainsKey(room.HotelId))
            throw new InvalidOperationException("Гостиница не найдена.");

        if (store.Rooms.Values.Any(r => r.Id != room.Id && r.HotelId == room.HotelId &&
            string.Equals(r.Number, room.Number, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("В этой гостинице уже есть комната с таким номером.");

        if (Get(room.Id) is not Room previous)
            return;
        if (previous.HotelId != room.HotelId)
            throw new InvalidOperationException("Номер привязан к своей гостинице.");
        if (previous.Type != room.Type && store.Placements.Any(p => p.RoomId == room.Id))
            throw new InvalidOperationException("Тип номера нельзя изменить, пока номер указан в журнале.");
    }

    protected override void ValidateDelete(Guid id)
    {
        if (store.Placements.Any(p => p.RoomId == id))
            throw new InvalidOperationException("Номер указан в журнале размещений.");
    }
}
