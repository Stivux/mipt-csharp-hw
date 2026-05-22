using System.Globalization;
using Spectre.Console;
using TaskHub.Interfaces;
using TaskHub.Models;
using TaskHub.Utils;

namespace TaskHub.Services;

sealed class TaskHubApp : IDisposable
{
    private readonly ITaskStorage _storage;
    private readonly IRepository<TaskItem> _repository;
    private readonly DeadlineMonitor _deadlineMonitor;
    private readonly string _overdueFormat;

    public TaskHubApp(ITaskStorage storage, IRepository<TaskItem> repository)
    {
        _storage = storage;
        _repository = repository;
        _overdueFormat = $"{CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern} HH:mm";

        AnsiConsole.Write(new FigletText("TaskHub").Centered().Color(Color.Green));
        AnsiConsole.MarkupLine("[grey]Консольный менеджер задач для создания, поиска, редактирования и сохранения.[/]");
        AnsiConsole.WriteLine();

        _deadlineMonitor = new DeadlineMonitor(repository);
        _deadlineMonitor.TaskOverdue += task => AnsiConsole.MarkupLine($"[red]⚠️  Просрочена задача: [u]{Markup.Escape(task.Title)}[/] (дедлайн {task.Deadline.ToString(_overdueFormat, CultureInfo.CurrentCulture)})[/]");
        _deadlineMonitor.Start();
    }

    public async Task RunAsync()
    {
        bool running = true;
        while (running)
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
                        "Выход"
                    ]));

            try
            {
                running = await HandleSelectionAsync(selected);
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
    }

    private async Task<bool> HandleSelectionAsync(string selected)
    {
        switch (selected)
        {
            case "Создать задачу": await CreateTaskAsync(); break;
            case "Просмотреть задачи": ShowTasksMenu(); break;
            case "Редактировать задачу": await EditTaskAsync(); break;
            case "Удалить задачу": DeleteTask(); break;
            case "Поиск задач": SearchTasks(); break;
            case "Статистика": await ShowStatisticsAsync(); break;
            case "Сохранить задачи": await SaveTasksAsync(); break;
            case "Выход": return false;
        }
        return true;
    }

    private async Task CreateTaskAsync()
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

        _repository.Add(newTask);
        AnsiConsole.MarkupLine("[green]Задача добавлена.[/]");
    }

    private void ShowTasksMenu()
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
            "Все задачи" => _repository.GetAll(),
            "Выполненные" => _repository.GetBy(t => t.Status == TaskStatus.Done),
            "Невыполненные" => _repository.GetBy(t => t.Status != TaskStatus.Done),
            "Высокий приоритет" => _repository.GetBy(t => t.Priority == Priority.High),
            _ => _repository.GetAll()
        };

        ConsoleHelper.RenderTaskTable(tasks);
    }

    private async Task EditTaskAsync()
    {
        var task = ConsoleHelper.ChooseTask(_repository.GetAll(), "Выберите задачу для редактирования");
        if (task is null)
            return;

        AnsiConsole.MarkupLine($"[underline yellow]Редактирование задачи: {Markup.Escape(task.Title)}[/]");

        var title = ConsoleHelper.ReadOptionalString("Название", Markup.Escape(task.Title));
        var description = ConsoleHelper.ReadOptionalString("Описание", Markup.Escape(task.Description));
        var priority = ConsoleHelper.AskForEnum("Приоритет", task.Priority);
        var status = ConsoleHelper.AskForEnum("Статус", task.Status);
        var deadline = ConsoleHelper.AskForDate("Дедлайн", task.Deadline);

        task.Update(title, description, priority, status, deadline);
        AnsiConsole.MarkupLine("[green]Задача обновлена.[/]");
    }

    private void DeleteTask()
    {
        var task = ConsoleHelper.ChooseTask(_repository.GetAll(), "Выберите задачу для удаления");
        if (task is null)
            return;

        if (ConsoleHelper.Confirm($"Удалить задачу [yellow]{task.Title}[/]?"))
        {
            _repository.Remove(task.Id);
            AnsiConsole.MarkupLine("[green]Задача удалена.[/]");
        }
    }

    private void SearchTasks()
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
            "По названию" => _repository.GetBy(CreateTitlePredicate()),
            "По статусу" => _repository.GetBy(CreateStatusPredicate()),
            "По приоритету" => _repository.GetBy(CreatePriorityPredicate()),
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

    private async Task ShowStatisticsAsync()
    {
        var stats = await StatisticsService.ComputeAsync(_repository.GetAll());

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

    private async Task SaveTasksAsync()
    {
        await _storage.SaveAsync(_repository.GetAll());
        AnsiConsole.MarkupLine("[green]Задачи успешно сохранены.[/]");
    }

    public void Dispose()
    {
        _deadlineMonitor.Dispose();
    }
}
