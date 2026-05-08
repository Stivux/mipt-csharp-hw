using System.Text.Json;

class FileTaskStorage(string filePath) : ITaskStorage
{
    private readonly string _filePath = filePath;

    public async Task SaveAsync(IEnumerable<TaskItem> tasks)
    {
        var json = JsonSerializer.Serialize(tasks);
        await File.WriteAllTextAsync(_filePath, json);
    }

    public async Task<IEnumerable<TaskItem>> LoadAsync()
    {
        if (!File.Exists(_filePath))
            return [];

        var json = await File.ReadAllTextAsync(_filePath);
        return JsonSerializer.Deserialize<IEnumerable<TaskItem>>(json) ?? [];
    }
}