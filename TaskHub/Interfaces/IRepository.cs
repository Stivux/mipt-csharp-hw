namespace TaskHub.Interfaces;

interface IRepository<T>
{
    void Add(T item);
    void Remove(Guid id);
    void Update(T item);
    void ReplaceAll(IEnumerable<T> items);
    IEnumerable<T> GetBy(Func<T, bool> predicate);
    IEnumerable<T> GetAll() => GetBy(_ => true);
}
