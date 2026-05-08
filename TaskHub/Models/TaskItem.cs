record TaskItem
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public TaskStatus Status { get; init; } = TaskStatus.New;
    public DateTime Deadline { get; init; }
    public Priority Priority { get; init; }

    public bool IsOverdue => Deadline < DateTime.Now && Status != TaskStatus.Done;
}