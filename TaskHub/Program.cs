using System.Globalization;
using Spectre.Console;
using TaskHub.Interfaces;
using TaskHub.Models;
using TaskHub.Services;
using TaskHub.Utils;

const string DataFile = "tasks.json";

AnsiConsole.Write(new FigletText("TaskHub").Centered().Color(Color.Green));
AnsiConsole.MarkupLine("[grey]Консольный менеджер задач для создания, поиска, редактирования и сохранения.[/]");
AnsiConsole.WriteLine();

var fileStorage = new FileTaskStorage(DataFile);
var tasks = await LoadTasksAsync(fileStorage);
var repository = new TaskManager(tasks);

using var deadlineMonitor = new DeadlineMonitor(repository);
var overdueFormat = $"{CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern} HH:mm";
deadlineMonitor.TaskOverdue += task => AnsiConsole.MarkupLine($"[red]⚠️  Просрочена задача: [u]{Markup.Escape(task.Title)}[/] (дедлайн {task.Deadline.ToString(overdueFormat, CultureInfo.CurrentCulture)})[/]");
deadlineMonitor.Start();

while (true)
{
    var selected = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("[yellow]Выберите действие:[/]")
            .AddChoices(
            [
                "Создать задачу",
                "Просмотреть задачи",
                "Редактировать задачу",
                "Удалить задачу",
                "Поиск задач",
                "Статистика",
                "Сохранить задачи",
                "Загрузить задачи",
                "Выход"
            ]));

    try
    {
        switch (selected)
        {
            case "Создать задачу": await CreateTaskAsync(repository); break;
            case "Просмотреть задачи": ShowTasksMenu(repository); break;
            case "Редактировать задачу": await EditTaskAsync(repository); break;
            case "Удалить задачу": DeleteTask(repository); break;
            case "Поиск задач": SearchTasks(repository); break;
            case "Статистика": await ShowStatistics(repository); break;
            case "Сохранить задачи": await SaveTasksAsync(fileStorage, repository); break;
            case "Загрузить задачи": await LoadRepositoryAsync(fileStorage, repository); break;
            case "Выход": return;
        }
    }
    catch (OperationCanceledException)
    {
        AnsiConsole.MarkupLine("[grey]Действие отменено пользователем.[/]");
    }
    catch (Exception ex)
    {
        AnsiConsole.MarkupLine($"[red]Ошибка: {ex.Message}[/]");
    }

    AnsiConsole.WriteLine();
}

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

static async Task LoadRepositoryAsync(ITaskStorage storage, TaskManager repository)
{
    var loaded = await LoadTasksAsync(storage);
    repository.ReplaceAll(loaded);
    AnsiConsole.MarkupLine("[green]Репозиторий задач обновлён из файла.[/]");
}

static async Task SaveTasksAsync(ITaskStorage storage, TaskManager repository)
{
    await storage.SaveAsync(repository.GetAll());
    AnsiConsole.MarkupLine("[green]Задачи успешно сохранены.[/]");
}

static async Task CreateTaskAsync(TaskManager repository)
{
    AnsiConsole.MarkupLine("[underline yellow]Создание новой задачи[/]");

    var title = ConsoleHelper.ReadNonEmptyString("Название");
    var description = ConsoleHelper.ReadNonEmptyString("Описание");
    var priority = ConsoleHelper.AskForEnum<Priority>("Приоритет");
    var deadline = ConsoleHelper.AskForDate("Дедлайн");
    var status = ConsoleHelper.AskForEnum("Статус", TaskStatus.New);

    var newTask = new TaskItem
    {
        Title = title,
        Description = description,
        Priority = priority,
        Deadline = deadline,
        Status = status
    };

    repository.Add(newTask);
    AnsiConsole.MarkupLine("[green]Задача добавлена.[/]");
}

static void ShowTasksMenu(TaskManager repository)
{
    var choice = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("[yellow]Выберите фильтр:[/]")
            .AddChoices(
            [
                "Все задачи",
                "Выполненные",
                "Невыполненные",
                "Высокий приоритет",
            ]).AddCancelResult(""));

    if (string.IsNullOrEmpty(choice))
        return;

    IEnumerable<TaskItem> tasks = choice switch
    {
        "Все задачи" => repository.GetAll(),
        "Выполненные" => repository.GetBy(t => t.Status == TaskStatus.Done),
        "Невыполненные" => repository.GetBy(t => t.Status != TaskStatus.Done),
        "Высокий приоритет" => repository.GetBy(t => t.Priority == Priority.High),
        _ => repository.GetAll()
    };

    ConsoleHelper.RenderTaskTable(tasks);
}

static async Task EditTaskAsync(TaskManager repository)
{
    var task = ConsoleHelper.ChooseTask(repository.GetAll(), "Выберите задачу для редактирования");
    if (task is null)
        return;

    AnsiConsole.MarkupLine($"[underline yellow]Редактирование задачи: {Markup.Escape(task.Title)}[/]");

    task.Title = ConsoleHelper.ReadOptionalString("Название", Markup.Escape(task.Title));
    task.Description = ConsoleHelper.ReadOptionalString("Описание", Markup.Escape(task.Description));
    task.Priority = ConsoleHelper.AskForEnum("Приоритет", task.Priority);
    task.Status = ConsoleHelper.AskForEnum("Статус", task.Status);
    task.Deadline = ConsoleHelper.AskForDate("Дедлайн", task.Deadline);

    repository.Update(task);
    AnsiConsole.MarkupLine("[green]Задача обновлена.[/]");
}

static void DeleteTask(TaskManager repository)
{
    var task = ConsoleHelper.ChooseTask(repository.GetAll(), "Выберите задачу для удаления");
    if (task is null)
        return;

    if (ConsoleHelper.Confirm($"Удалить задачу [yellow]{task.Title}[/]?"))
    {
        repository.Remove(task.Id);
        AnsiConsole.MarkupLine("[green]Задача удалена.[/]");
    }
}

static void SearchTasks(TaskManager repository)
{
    var searchType = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("[yellow]Выберите способ поиска:[/]")
            .AddChoices(
            [
                "По названию",
                "По статусу",
                "По приоритету"
            ])
            .AddCancelResult(""));

    var result = searchType switch
    {
        "По названию" => repository.GetBy(CreateTitlePredicate()),
        "По статусу" => repository.GetBy(CreateStatusPredicate()),
        "По приоритету" => repository.GetBy(CreatePriorityPredicate()),
        _ => []
    };

    ConsoleHelper.RenderTaskTable(result);

    Func<TaskItem, bool> CreateTitlePredicate()
    {
        var query = ConsoleHelper.ReadNonEmptyString("Фраза для поиска");
        return t => t.Title.Contains(query, StringComparison.OrdinalIgnoreCase);
    }

    Func<TaskItem, bool> CreateStatusPredicate()
    {
        var status = ConsoleHelper.AskForEnum<TaskStatus>("Статус");
        return t => t.Status == status;
    }

    Func<TaskItem, bool> CreatePriorityPredicate()
    {
        var priority = ConsoleHelper.AskForEnum<Priority>("Приоритет");
        return t => t.Priority == priority;
    }
}

static async Task ShowStatistics(TaskManager repository)
{
    var stats = await StatisticsService.ComputeAsync(repository.GetAll());

    AnsiConsole.MarkupLine("[underline yellow]Статистика задач[/]");
    var grid = new Grid().AddColumn().AddColumn().Expand();
    grid.AddRow("Всего задач", stats.Total.ToString());
    grid.AddRow("Выполнено", stats.Completed.ToString());
    grid.AddRow("Просрочено", stats.Overdue.ToString());
    grid.AddRow("Высокий приоритет", stats.HighPriority.ToString());
    grid.AddRow("Средний приоритет", stats.MediumPriority.ToString());
    grid.AddRow("Низкий приоритет", stats.LowPriority.ToString());

    AnsiConsole.Write(grid);
}
