using AthleteHousing.Core.Entities.Enums;
using AthleteHousing.Core.Repositories;

namespace AthleteHousing.Core.Services;

public sealed record HotelOccupancySummary(int TotalPlaces, int OccupiedPlaces, RoomTypes Types)
{
    public int FreePlaces => TotalPlaces - OccupiedPlaces;
}

public sealed class HotelOccupancy(IRoomRepository rooms, IPlacementRepository placements)
{
    public IReadOnlyDictionary<Guid, HotelOccupancySummary> CountByHotel(DateOnly date)
    {
        var occupiedByRoom = placements.GetAll().Where(p => p.IsActive(date)).GroupBy(p => p.RoomId)
            .ToDictionary(group => group.Key, group => group.Count());

        return rooms.GetAll().GroupBy(r => r.HotelId).ToDictionary(
            group => group.Key,
            group => new HotelOccupancySummary(
                group.Sum(r => r.Capacity),
                group.Sum(r => occupiedByRoom.GetValueOrDefault(r.Id)),
                group.Aggregate(RoomTypes.None, (types, room) => types | ToFlag(room.Type))));
    }

    private static RoomTypes ToFlag(RoomType type) => type switch
    {
        RoomType.Single => RoomTypes.Single,
        RoomType.Double => RoomTypes.Double,
        RoomType.Triple => RoomTypes.Triple,
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}
