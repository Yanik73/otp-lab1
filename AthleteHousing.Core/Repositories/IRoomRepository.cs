using AthleteHousing.Core.Entities;

namespace AthleteHousing.Core.Repositories;

public interface IRoomRepository : ICatalogRepository<Room>
{
    IReadOnlyList<Room> GetByHotel(Guid hotelId);
}
