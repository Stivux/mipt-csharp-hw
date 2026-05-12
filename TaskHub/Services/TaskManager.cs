using TaskHub.Interfaces;
using TaskHub.Models;

namespace TaskHub.Services;

class TaskManager : IRepository<TaskItem>
{
    private readonly Dictionary<Guid, TaskItem> _tasks;

    public TaskManager(IEnumerable<TaskItem> tasks)
    {
        _tasks = tasks.ToDictionary(t => t.Id);
    }

    public void Add(TaskItem item)
    {
        _tasks[item.Id] = item;
    }

    public void Remove(Guid id)
    {
        _tasks.Remove(id);
    }

    public void Update(TaskItem item)
    {
        if (_tasks.ContainsKey(item.Id))
        {
            _tasks[item.Id] = item;
        }
    }

    public TaskItem? GetById(Guid id)
    {
        return _tasks.TryGetValue(id, out var item) ? item : null;
    }

    public IEnumerable<TaskItem> GetBy(Func<TaskItem, bool> predicate)
        => _tasks.Values.Where(predicate);

    public IEnumerable<TaskItem> GetAll() => _tasks.Values.OrderBy(t => t.Deadline);

    public void ReplaceAll(IEnumerable<TaskItem> tasks)
    {
        _tasks.Clear();
        foreach (var task in tasks)
        {
            _tasks[task.Id] = task;
        }
    }
}
