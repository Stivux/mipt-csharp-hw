using System.Text.Json;
using TaskHub.Interfaces;
using TaskHub.Models;

namespace TaskHub.Services;

class FileTaskStorage : ITaskStorage
{
    private static readonly JsonSerializerOptions _serializerOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _filePath;

    public FileTaskStorage(string filePath)
    {
        _filePath = filePath;
    }

    public async Task SaveAsync(IEnumerable<TaskItem> tasks)
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(tasks, _serializerOptions);
        await File.WriteAllTextAsync(_filePath, json);
    }

    public async Task<IEnumerable<TaskItem>> LoadAsync()
    {
        if (!File.Exists(_filePath))
            return Array.Empty<TaskItem>();

        var json = await File.ReadAllTextAsync(_filePath);
        return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? [];
    }
}
