using AthleteHousing.Core.Entities;

namespace AthleteHousing.Core.Repositories.Implementations;

public sealed class PlacementRepository(InMemoryStore store) : IPlacementRepository
{
    public IReadOnlyList<Placement> GetAll() => store.Placements.OrderByDescending(p => p.CheckIn).ToArray();

    public void Add(Placement placement)
    {
        ArgumentNullException.ThrowIfNull(placement);
        if (!store.Athletes.ContainsKey(placement.AthleteId))
            throw new InvalidOperationException("Спортсмен не найден.");
        if (!store.Rooms.TryGetValue(placement.RoomId, out var room))
            throw new InvalidOperationException("Номер не найден.");

        var overlaps = store.Placements.Where(p =>
            p.CheckIn < placement.CheckOut && placement.CheckIn < p.CheckOut).ToArray();
        if (overlaps.Any(p => p.AthleteId == placement.AthleteId))
            throw new InvalidOperationException("У спортсмена уже есть размещение на эти даты.");

        var roomStays = overlaps.Where(p => p.RoomId == room.Id).ToArray();
        var datesToCheck = roomStays.Select(p => p.CheckIn)
            .Where(date => date > placement.CheckIn).Append(placement.CheckIn).Distinct();
        if (datesToCheck.Any(date => roomStays.Count(p => p.IsActive(date)) >= room.Capacity))
            throw new InvalidOperationException("На одну из выбранных дат в этом номере нет свободных мест.");

        store.Placements.Add(placement);
    }
}
