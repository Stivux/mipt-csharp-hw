namespace TaskHub.Models;

class TaskItem
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskStatus Status { get; set; } = TaskStatus.New;
    public DateTime Deadline { get; set; } = DateTime.Now.AddDays(1);
    public Priority Priority { get; set; } = Priority.Medium;

    public bool IsOverdue => Deadline < DateTime.Now && Status != TaskStatus.Done;
}
