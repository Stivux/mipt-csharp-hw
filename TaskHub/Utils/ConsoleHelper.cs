using Spectre.Console;
using TaskHub.Models;

namespace TaskHub.Utils;

static class ConsoleHelper
{
    public static string ReadNonEmptyString(string label)
    {
        return AnsiConsole.Prompt(
            new TextPrompt<string>($"{label}:")
                .Validate(value => string.IsNullOrWhiteSpace(value) ? ValidationResult.Error("Значение не может быть пустым") : ValidationResult.Success()));
    }

    public static string ReadOptionalString(string label, string currentValue)
    {
        var result = AnsiConsole.Prompt(
            new TextPrompt<string>($"{label} ([grey]{currentValue}[/]):")
                .AllowEmpty());
        return string.IsNullOrWhiteSpace(result) ? currentValue : result;
    }

    public static DateTime AskForDate(string label, DateTime? currentValue = null)
    {
        var prompt = new TextPrompt<string>($"{label} (yyyy-MM-dd HH:mm){(currentValue.HasValue ? $" [{currentValue:yyyy-MM-dd HH:mm}]" : string.Empty)}:")
            .Validate(date => DateTime.TryParse(date, out _) ? ValidationResult.Success() : ValidationResult.Error("Неверный формат даты"))
            .DefaultValue(currentValue?.ToString("yyyy-MM-dd HH:mm") ?? DateTime.Now.AddDays(1).ToString("yyyy-MM-dd HH:mm"));

        var value = AnsiConsole.Prompt(prompt);
        return DateTime.Parse(value);
    }

    public static T AskForEnum<T>(string label)
        where T : struct, Enum
    {
        var prompt = new SelectionPrompt<T>()
            .Title(label)
            .AddChoices(Enum.GetValues<T>());

        return AnsiConsole.Prompt(prompt);
    }

    public static T AskForEnum<T>(string label, T defaultValue)
        where T : struct, Enum
    {
        var prompt = new SelectionPrompt<T>()
            .Title(label)
            .AddChoices(Enum.GetValues<T>())
            .DefaultValue(defaultValue);

        return AnsiConsole.Prompt(prompt);
    }

    public static bool Confirm(string message)
    {
        return AnsiConsole.Confirm(message);
    }

    public static TaskItem? ChooseTask(IEnumerable<TaskItem> tasks, string title)
    {
        var list = tasks.ToList();
        if (!list.Any())
        {
            AnsiConsole.MarkupLine("[grey]Нет доступных задач.[/]");
            return null;
        }

        return AnsiConsole.Prompt(
            new SelectionPrompt<TaskItem>()
                .Title(title)
                .UseConverter(task => $"{task.Title} [{task.Status}] ({task.Priority}) - дедлайн {task.Deadline:yyyy-MM-dd HH:mm}")
                .AddChoices(list));
    }

    public static void RenderTaskTable(IEnumerable<TaskItem> tasks)
    {
        var list = tasks.OrderBy(t => t.Deadline).ToList();
        if (!list.Any())
        {
            AnsiConsole.MarkupLine("[grey]Задачи не найдены.[/]");
            return;
        }

        var table = new Table().Border(TableBorder.Rounded).AddColumns("Название", "Статус", "Приоритет", "Дедлайн", "Просрочено");

        foreach (var task in list)
        {
            table.AddRow(
                task.Title,
                task.Status.ToString(),
                task.Priority.ToString(),
                task.Deadline.ToString("yyyy-MM-dd HH:mm"),
                task.IsOverdue ? "Да" : "Нет");
        }

        AnsiConsole.Write(table);
    }
}
