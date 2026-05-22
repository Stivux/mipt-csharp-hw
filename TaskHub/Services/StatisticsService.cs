using TaskHub.Models;

namespace TaskHub.Services;

static class StatisticsService
{
    public static TaskStatistics Compute(IEnumerable<TaskItem> tasks)
    {
        var total = 0;
        var completed = 0;
        var overdue = 0;
        var highPriority = 0;
        var mediumPriority = 0;
        var lowPriority = 0;

        foreach (var task in tasks)
        {
            total++;
            if (task.Status == TaskStatus.Done)
            {
                completed++;
            }

            if (task.IsOverdue)
            {
                overdue++;
            }

            switch (task.Priority)
            {
                case Priority.High:
                    highPriority++;
                    break;
                case Priority.Medium:
                    mediumPriority++;
                    break;
                case Priority.Low:
                    lowPriority++;
                    break;
            }
        }

        return new TaskStatistics
        (
            Total: total,
            Completed: completed,
            Overdue: overdue,
            HighPriority: highPriority,
            MediumPriority: mediumPriority,
            LowPriority: lowPriority
        );
    }

    public static Task<TaskStatistics> ComputeAsync(IEnumerable<TaskItem> tasks)
    {
        return Task.Run(() => Compute(tasks));
    }
}

record TaskStatistics(int Total, int Completed, int Overdue, int HighPriority, int MediumPriority, int LowPriority);
