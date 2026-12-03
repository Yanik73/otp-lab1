using AthleteHousing.Core.Entities;
using AthleteHousing.Core.Repositories;
using Serilog;

namespace AthleteHousing.Data.Repositories;

public sealed class HotelRepository(Func<DataContext> createContext, ILogger log)
    : CatalogRepository<Hotel>(createContext, log, h => h.Id), IHotelRepository
{
    protected override IQueryable<Hotel> OrderBy(IQueryable<Hotel> query) =>
        query.OrderBy(h => h.Name);

    protected override void Validate(DataContext db, Hotel hotel, Hotel? current)
    {
        if (!db.HotelTypes.Any(t => t.Id == hotel.HotelTypeId))
            throw new InvalidOperationException("Тип гостиницы не найден.");
    }

    protected override void ValidateDelete(DataContext db, Guid id)
    {
        if (db.Rooms.Any(r => r.HotelId == id))
            throw new InvalidOperationException("Сначала удалите номера этой гостиницы.");
    }
}
