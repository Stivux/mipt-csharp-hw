using Spectre.Console;
using TaskHub.Models;

namespace TaskHub.Utils;

static class ConsoleHelper
{
    public static string ReadNonEmptyString(string label)
    {
        while (true)
        {
            AnsiConsole.Markup($"{label}: ");
            var value = ReadLineWithNavigation();
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            AnsiConsole.MarkupLine("[red]Значение не может быть пустым[/]");
        }
    }

    public static string ReadOptionalString(string label, string currentValue)
    {
        AnsiConsole.Markup($"{label} ([grey]{Markup.Escape(currentValue)}[/]): ");
        var result = ReadLineWithNavigation();
        return string.IsNullOrWhiteSpace(result) ? currentValue : result;
    }

    private static string ReadLineWithNavigation()
    {
        var buffer = new System.Text.StringBuilder();
        int startLeft = Console.CursorLeft;
        int startTop = Console.CursorTop;
        int position = 0;
        int windowWidth = Console.WindowWidth; // фиксируем ширину на момент начала ввода

        while (true)
        {
            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                break;
            }

            if (key.Key == ConsoleKey.Escape)
            {
                Console.WriteLine();
                throw new OperationCanceledException("Пользователь нажал Escape.");
            }

            int oldLength = buffer.Length; // запоминаем длину до изменения

            switch (key.Key)
            {
                case ConsoleKey.LeftArrow:
                    if (position > 0)
                    {
                        position--;
                        // Перемещаем курсор без перерисовки
                        SetCursorVisual(startLeft, startTop, position, windowWidth);
                    }
                    break;

                case ConsoleKey.RightArrow:
                    if (position < buffer.Length)
                    {
                        position++;
                        SetCursorVisual(startLeft, startTop, position, windowWidth);
                    }
                    break;

                case ConsoleKey.Backspace:
                    if (position > 0)
                    {
                        buffer.Remove(position - 1, 1);
                        position--;
                        RedrawBuffer(startLeft, startTop, buffer, position, oldLength, windowWidth);
                    }
                    break;

                case ConsoleKey.Delete:
                    if (position < buffer.Length)
                    {
                        buffer.Remove(position, 1);
                        RedrawBuffer(startLeft, startTop, buffer, position, oldLength, windowWidth);
                    }
                    break;

                case ConsoleKey.Home:
                    position = 0;
                    SetCursorVisual(startLeft, startTop, position, windowWidth);
                    break;

                case ConsoleKey.End:
                    position = buffer.Length;
                    SetCursorVisual(startLeft, startTop, position, windowWidth);
                    break;

                default:
                    if (!char.IsControl(key.KeyChar))
                    {
                        buffer.Insert(position, key.KeyChar);
                        position++;
                        RedrawBuffer(startLeft, startTop, buffer, position, oldLength, windowWidth);
                    }
                    break;
            }
        }

        return buffer.ToString();
    }

    /// <summary>
    /// Перерисовывает буфер начиная с указанной позиции, учитывая возможный перенос строк.
    /// Затирает хвостовые символы, если новая длина меньше старой.
    /// </summary>
    private static void RedrawBuffer(int startLeft, int startTop,
        System.Text.StringBuilder buffer, int position,
        int oldLength, int windowWidth)
    {
        // Выводим текущий буфер
        Console.SetCursorPosition(startLeft, startTop);
        Console.Write(buffer.ToString());

        // Если строка стала короче — затираем лишние символы пробелами
        if (oldLength > buffer.Length)
        {
            int clearCount = oldLength - buffer.Length;
            // Позиция, с которой начинается затирание (после последнего символа буфера)
            int clearLeft = (startLeft + buffer.Length) % windowWidth;
            int clearTop = startTop + (startLeft + buffer.Length) / windowWidth;
            Console.SetCursorPosition(clearLeft, clearTop);

            for (int i = 0; i < clearCount; i++)
            {
                Console.Write(' ');
            }
        }

        // Устанавливаем курсор в позицию position с учётом переносов
        SetCursorVisual(startLeft, startTop, position, windowWidth);
    }

    /// <summary>
    /// Перемещает курсор в визуальную позицию, соответствующую символу с номером pos
    /// (считая от startLeft, startTop) с учётом переносов по ширине консоли.
    /// </summary>
    private static void SetCursorVisual(int startLeft, int startTop, int pos, int windowWidth)
    {
        int col = (startLeft + pos) % windowWidth;
        int row = startTop + (startLeft + pos) / windowWidth;
        Console.SetCursorPosition(col, row);
    }

    public static DateTime AskForDate(string label, DateTime? currentValue = null)
    {
        var prompt = new TextPrompt<string>($"{label} (yyyy-MM-dd HH:mm){(currentValue.HasValue ? $" [[{currentValue:yyyy-MM-dd HH:mm}]]" : string.Empty)}:")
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
        if (!tasks.Any())
        {
            AnsiConsole.MarkupLine("[grey]Нет доступных задач.[/]");
            return null;
        }

        return AnsiConsole.Prompt(
            new SelectionPrompt<TaskItem>()
                .Title(title)
                .UseConverter(task => $"{Markup.Escape(task.Title)} [[{task.Status}]] ({task.Priority}) - дедлайн {task.Deadline:yyyy-MM-dd HH:mm}")
                .AddChoices(tasks));
    }

    public static void RenderTaskTable(IEnumerable<TaskItem> tasks)
    {
        var list = tasks.OrderBy(t => t.Deadline);
        if (!list.Any())
        {
            AnsiConsole.MarkupLine("[grey]Задачи не найдены.[/]");
            return;
        }

        var table = new Table().Border(TableBorder.Rounded).AddColumns("Название", "Статус", "Приоритет", "Дедлайн", "Просрочено");

        foreach (var task in list)
        {
            table.AddRow(
                Markup.Escape(task.Title),
                task.Status.ToString(),
                task.Priority.ToString(),
                task.Deadline.ToString("yyyy-MM-dd HH:mm"),
                task.IsOverdue ? "Да" : "Нет");
        }

        AnsiConsole.Write(table);
    }
}
