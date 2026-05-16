using Spectre.Console;
using TaskHub.Interfaces;
using TaskHub.Models;
using TaskHub.Services;

var dataFile = args.Length > 0 ? args[0] : "tasks.json";

var storage = new FileTaskStorage(dataFile);
var repository = new TaskManager(await LoadTasksAsync(storage));

using var app = new TaskHubApp(storage, repository);
await app.RunAsync();

static async Task<IEnumerable<TaskItem>> LoadTasksAsync(ITaskStorage storage)
{
    try
    {
        var tasks = (await storage.LoadAsync()).ToList();
        AnsiConsole.MarkupLine($"[green]Загружено {tasks.Count} задач(и).[/]");
        return tasks;
    }
    catch (Exception ex)
    {
        AnsiConsole.MarkupLine($"[red]Не удалось загрузить задачи: {ex.Message}[/]");
        return [];
    }
}
