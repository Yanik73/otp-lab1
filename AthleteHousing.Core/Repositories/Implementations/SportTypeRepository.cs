using AthleteHousing.Core.Entities;

namespace AthleteHousing.Core.Repositories.Implementations;

public sealed class SportTypeRepository(InMemoryStore store)
    : CatalogRepository<SportType>(store.SportTypes, s => s.Id, s => s.Name), ISportTypeRepository
{
    protected override void Validate(SportType sport)
    {
        if (store.SportTypes.Values.Any(s => s.Id != sport.Id &&
            string.Equals(s.Name, sport.Name, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Этот вид спорта уже есть в справочнике.");
    }

    protected override void ValidateDelete(Guid id)
    {
        if (store.Athletes.Values.Any(a => a.SportTypeId == id))
            throw new InvalidOperationException("Вид спорта указан в карточке спортсмена.");
    }
}
