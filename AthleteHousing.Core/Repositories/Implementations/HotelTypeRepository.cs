using AthleteHousing.Core.Entities;

namespace AthleteHousing.Core.Repositories.Implementations;

public sealed class HotelTypeRepository(InMemoryStore store)
    : CatalogRepository<HotelType>(store.HotelTypes, t => t.Id, t => t.Name), IHotelTypeRepository
{
    protected override void Validate(HotelType type)
    {
        if (store.HotelTypes.Values.Any(t => t.Id != type.Id &&
            string.Equals(t.Name, type.Name, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Этот тип гостиницы уже есть в справочнике.");
    }

    protected override void ValidateDelete(Guid id)
    {
        if (store.Hotels.Values.Any(h => h.HotelTypeId == id))
            throw new InvalidOperationException("Тип используется в справочнике гостиниц.");
    }
}
