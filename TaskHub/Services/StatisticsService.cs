using TaskHub.Models;

namespace TaskHub.Services;

static class StatisticsService
{
    public static TaskStatistics Compute(IEnumerable<TaskItem> tasks)
    {
        return new TaskStatistics
        (
            Completed: tasks.Count(t => t.Status == TaskStatus.Done),
            Overdue: tasks.Count(t => t.IsOverdue),
            HighPriority: tasks.Count(t => t.Priority == Priority.High),
            MediumPriority: tasks.Count(t => t.Priority == Priority.Medium),
            LowPriority: tasks.Count(t => t.Priority == Priority.Low)
        );
    }
}

record TaskStatistics(int Completed, int Overdue, int HighPriority, int MediumPriority, int LowPriority)
{
    public int Total { get; init; } = HighPriority + MediumPriority + LowPriority;
}
