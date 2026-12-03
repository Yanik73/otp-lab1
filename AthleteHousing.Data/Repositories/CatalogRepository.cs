using AthleteHousing.Core.Repositories;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace AthleteHousing.Data.Repositories;

public abstract class CatalogRepository<T>(Func<DataContext> createContext, ILogger log, Func<T, Guid> getId)
    : DatabaseRepository(createContext, log), ICatalogRepository<T> where T : class
{
    private static readonly string EntityName = typeof(T).Name;

    public IReadOnlyList<T> GetAll() =>
        Read($"Чтение списка {EntityName}", db => OrderBy(db.Set<T>().AsNoTracking()).ToArray());

    public T? Get(Guid id) =>
        Read($"Чтение {EntityName}", db => db.Set<T>().Find(id), id);

    public void Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        Write($"Добавление {EntityName}", getId(item), db =>
        {
            Validate(db, item, null);
            db.Set<T>().Add(item);
        });
    }

    public void Update(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        var id = getId(item);
        Write($"Изменение {EntityName}", id, db =>
        {
            var current = db.Set<T>().Find(id) ?? throw new InvalidOperationException("Запись не найдена.");
            Validate(db, item, current);
            db.Entry(current).CurrentValues.SetValues(item);
        });
    }

    public void Delete(Guid id) =>
        Write($"Удаление {EntityName}", id, db =>
        {
            var current = db.Set<T>().Find(id);
            if (current is null)
                return;
            ValidateDelete(db, id);
            db.Set<T>().Remove(current);
        });

    protected abstract IQueryable<T> OrderBy(IQueryable<T> query);
    protected abstract void Validate(DataContext db, T item, T? current);
    protected abstract void ValidateDelete(DataContext db, Guid id);
}
