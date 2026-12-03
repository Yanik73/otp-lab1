using AthleteHousing.Core.Entities;

namespace AthleteHousing.Core.Repositories.Implementations;

public sealed class HotelRepository(InMemoryStore store)
    : CatalogRepository<Hotel>(store.Hotels, h => h.Id, h => h.Name), IHotelRepository
{
    protected override void Validate(Hotel hotel)
    {
        if (!store.HotelTypes.ContainsKey(hotel.HotelTypeId))
            throw new InvalidOperationException("Тип гостиницы не найден.");
    }

    protected override void ValidateDelete(Guid id)
    {
        if (store.Rooms.Values.Any(r => r.HotelId == id))
            throw new InvalidOperationException("Сначала удалите номера этой гостиницы.");
    }
}
