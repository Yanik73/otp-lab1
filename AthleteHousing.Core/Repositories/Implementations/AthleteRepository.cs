using AthleteHousing.Core.Entities;

namespace AthleteHousing.Core.Repositories.Implementations;

public sealed class AthleteRepository(InMemoryStore store)
    : CatalogRepository<Athlete>(store.Athletes, a => a.Id, a => a.FullName), IAthleteRepository
{
    protected override void Validate(Athlete athlete)
    {
        if (!store.SportTypes.ContainsKey(athlete.SportTypeId))
            throw new InvalidOperationException("Вид спорта не найден.");
    }

    protected override void ValidateDelete(Guid id)
    {
        if (store.Placements.Any(p => p.AthleteId == id))
            throw new InvalidOperationException("Спортсмен указан в журнале размещений.");
    }
}
