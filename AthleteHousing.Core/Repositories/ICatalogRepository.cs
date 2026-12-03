namespace AthleteHousing.Core.Repositories;

public interface ICatalogRepository<T> where T : class
{
    IReadOnlyList<T> GetAll();
    T? Get(Guid id);
    void Add(T item);
    void Update(T item);
    void Delete(Guid id);
}
