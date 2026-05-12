using System.Text.Json;
using TaskHub.Interfaces;
using TaskHub.Models;

namespace TaskHub.Services;

class FileTaskStorage : ITaskStorage
{
    private readonly string _filePath;

    public FileTaskStorage(string filePath)
    {
        _filePath = filePath;
    }

    public async Task SaveAsync(IEnumerable<TaskItem> tasks)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(tasks, options);
        await File.WriteAllTextAsync(_filePath, json);
    }

    public async Task<IEnumerable<TaskItem>> LoadAsync()
    {
        if (!File.Exists(_filePath))
            return Array.Empty<TaskItem>();

        var json = await File.ReadAllTextAsync(_filePath);
        return JsonSerializer.Deserialize<IEnumerable<TaskItem>>(json) ?? Array.Empty<TaskItem>();
    }
}
