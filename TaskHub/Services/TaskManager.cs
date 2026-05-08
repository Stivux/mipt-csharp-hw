class TaskManager(IEnumerable<TaskItem> tasks) : IRepository<TaskItem>
{
    private readonly Dictionary<Guid, TaskItem> _tasks = tasks.ToDictionary(t => t.Id);

    public void Add(TaskItem item)
    {
        _tasks[item.Id] = item;
    }

    public void Remove(Guid id) => _tasks.Remove(id);

    public IEnumerable<TaskItem> GetBy(Func<TaskItem, bool> predicate)
        => _tasks.Values.Where(predicate);


}