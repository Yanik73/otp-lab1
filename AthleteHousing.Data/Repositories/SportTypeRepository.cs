using AthleteHousing.Core.Entities;
using AthleteHousing.Core.Repositories;
using Serilog;

namespace AthleteHousing.Data.Repositories;

public sealed class SportTypeRepository(Func<DataContext> createContext, ILogger log)
    : CatalogRepository<SportType>(createContext, log, s => s.Id), ISportTypeRepository
{
    protected override IQueryable<SportType> OrderBy(IQueryable<SportType> query) =>
        query.OrderBy(s => s.Name);

    protected override void Validate(DataContext db, SportType sport, SportType? current)
    {
        if (db.SportTypes.Any(s => s.Id != sport.Id && s.Name.ToLower() == sport.Name.ToLower()))
            throw new InvalidOperationException("Этот вид спорта уже есть в справочнике.");
    }

    protected override void ValidateDelete(DataContext db, Guid id)
    {
        if (db.Athletes.Any(a => a.SportTypeId == id))
            throw new InvalidOperationException("Вид спорта указан в карточке спортсмена.");
    }
}
