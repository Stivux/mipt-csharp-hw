namespace TaskHub.Models;

class TaskItem
{
    private string _title = string.Empty;
    private string _description = string.Empty;

    public Guid Id { get; init; } = Guid.NewGuid();

    public string Title
    {
        get => _title;
        set => _title = NormalizeTitle(value);
    }

    public string Description
    {
        get => _description;
        set => _description = value ?? string.Empty;
    }

    public TaskStatus Status { get; set; } = TaskStatus.New;
    public DateTime Deadline { get; set; } = DateTime.Now.AddDays(1);
    public Priority Priority { get; set; } = Priority.Medium;

    public bool IsOverdue => Deadline < DateTime.Now && Status != TaskStatus.Done;

    public void Update(string title, string description, Priority priority, TaskStatus status, DateTime deadline)
    {
        Title = title;
        Description = description;
        Priority = priority;
        Status = status;
        Deadline = deadline;
    }

    private static string NormalizeTitle(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Название задачи не может быть пустым.", nameof(value));

        return value.Trim();
    }
}
