using AthleteHousing.Core.Entities;
using AthleteHousing.Core.Repositories;
using Serilog;

namespace AthleteHousing.Data.Repositories;

public sealed class HotelTypeRepository(Func<DataContext> createContext, ILogger log)
    : CatalogRepository<HotelType>(createContext, log, t => t.Id), IHotelTypeRepository
{
    protected override IQueryable<HotelType> OrderBy(IQueryable<HotelType> query) =>
        query.OrderBy(t => t.Name);

    protected override void Validate(DataContext db, HotelType type, HotelType? current)
    {
        if (db.HotelTypes.Any(t => t.Id != type.Id && t.Name.ToLower() == type.Name.ToLower()))
            throw new InvalidOperationException("Этот тип гостиницы уже есть в справочнике.");
    }

    protected override void ValidateDelete(DataContext db, Guid id)
    {
        if (db.Hotels.Any(h => h.HotelTypeId == id))
            throw new InvalidOperationException("Тип используется в справочнике гостиниц.");
    }
}
