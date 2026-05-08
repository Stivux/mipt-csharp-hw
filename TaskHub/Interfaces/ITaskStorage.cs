interface ITaskStorage
{
    Task SaveAsync(IEnumerable<TaskItem> tasks);
    Task<IEnumerable<TaskItem>> LoadAsync();
}