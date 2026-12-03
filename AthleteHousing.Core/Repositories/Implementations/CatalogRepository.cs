namespace AthleteHousing.Core.Repositories.Implementations;

public abstract class CatalogRepository<T>(Dictionary<Guid, T> items, Func<T, Guid> getId, Func<T, string> orderBy)
    : ICatalogRepository<T> where T : class
{
    public IReadOnlyList<T> GetAll() => items.Values.OrderBy(orderBy).ToArray();
    public T? Get(Guid id) => items.GetValueOrDefault(id);

    public void Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        Validate(item);
        items.Add(getId(item), item);
    }

    public void Update(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        Guid id = getId(item);
        if (!items.ContainsKey(id))
            throw new InvalidOperationException("Запись не найдена.");

        Validate(item);
        items[id] = item;
    }

    public void Delete(Guid id)
    {
        if (items.ContainsKey(id))
        {
            ValidateDelete(id);
            items.Remove(id);
        }
    }

    protected abstract void Validate(T item);
    protected abstract void ValidateDelete(Guid id);
}
