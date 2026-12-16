using AthleteHousing.Core.Entities;

namespace AthleteHousing.Core.Repositories.Implementations;

public abstract class CatalogRepositoryStub<T>(string catalogName) : ICatalogRepository<T> where T : class
{
    public IReadOnlyList<T> GetAll() => [];
    public T? Get(Guid id) => null;
    public void Add(T item) => throw ReadOnlyError();
    public void Update(T item) => throw ReadOnlyError();
    public void Delete(Guid id) => throw ReadOnlyError();

    private InvalidOperationException ReadOnlyError() =>
        new($"Справочник «{catalogName}» подключён в режиме заглушки.");
}

public sealed class AthleteRepositoryStub() : CatalogRepositoryStub<Athlete>("Спортсмены"), IAthleteRepository { }
public sealed class SportTypeRepositoryStub() : CatalogRepositoryStub<SportType>("Виды спорта"), ISportTypeRepository { }
public sealed class HotelRepositoryStub() : CatalogRepositoryStub<Hotel>("Гостиницы"), IHotelRepository { }
public sealed class HotelTypeRepositoryStub() : CatalogRepositoryStub<HotelType>("Типы гостиниц"), IHotelTypeRepository { }

public sealed class RoomRepositoryStub() : CatalogRepositoryStub<Room>("Номера"), IRoomRepository
{
    public IReadOnlyList<Room> GetByHotel(Guid hotelId) => [];
}

public sealed class PlacementRepositoryStub : IPlacementRepository
{
    public IReadOnlyList<Placement> GetAll() => [];

    public void Add(Placement placement) =>
        throw new InvalidOperationException("Журнал размещений подключён в режиме заглушки.");
}

public sealed class MovementRepositoryStub : IMovementRepository
{
    public IReadOnlyList<RoomMovement> GetForPeriod(DateOnly start, DateOnly end) => [];
}
