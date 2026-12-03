using AthleteHousing.Core.Entities;

namespace AthleteHousing.Core.Repositories.Implementations;

public sealed class InMemoryStore
{
    internal Dictionary<Guid, Athlete> Athletes { get; } = new();
    internal Dictionary<Guid, SportType> SportTypes { get; } = new();
    internal Dictionary<Guid, Hotel> Hotels { get; } = new();
    internal Dictionary<Guid, HotelType> HotelTypes { get; } = new();
    internal Dictionary<Guid, Room> Rooms { get; } = new();
    internal List<Placement> Placements { get; } = new();
}
