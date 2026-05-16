using TaskHub.Models;

namespace TaskHub.Services;

static class StatisticsService
{
    public static TaskStatistics Compute(IEnumerable<TaskItem> tasks)
    {
        var list = tasks.ToList();
        return new TaskStatistics
        (
            Total: list.Count,
            Completed: list.Count(t => t.Status == TaskStatus.Done),
            Overdue: list.Count(t => t.IsOverdue),
            HighPriority: list.Count(t => t.Priority == Priority.High),
            MediumPriority: list.Count(t => t.Priority == Priority.Medium),
            LowPriority: list.Count(t => t.Priority == Priority.Low)
        );
    }

    public static Task<TaskStatistics> ComputeAsync(IEnumerable<TaskItem> tasks)
    {
        return Task.Run(() => Compute(tasks));
    }
}

record TaskStatistics(int Total, int Completed, int Overdue, int HighPriority, int MediumPriority, int LowPriority);
