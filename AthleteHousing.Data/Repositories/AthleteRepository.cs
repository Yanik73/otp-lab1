using AthleteHousing.Core.Entities;
using AthleteHousing.Core.Repositories;
using Serilog;

namespace AthleteHousing.Data.Repositories;

public sealed class AthleteRepository(Func<DataContext> createContext, ILogger log)
    : CatalogRepository<Athlete>(createContext, log, a => a.Id), IAthleteRepository
{
    protected override IQueryable<Athlete> OrderBy(IQueryable<Athlete> query) =>
        query.OrderBy(a => a.FullName);

    protected override void Validate(DataContext db, Athlete athlete, Athlete? current)
    {
        if (!db.SportTypes.Any(s => s.Id == athlete.SportTypeId))
            throw new InvalidOperationException("Вид спорта не найден.");
    }

    protected override void ValidateDelete(DataContext db, Guid id)
    {
        if (db.Placements.Any(p => p.AthleteId == id))
            throw new InvalidOperationException("Спортсмен указан в журнале размещений.");
    }
}
