using TaskHub.Interfaces;
using TaskHub.Models;

namespace TaskHub.Services;

internal delegate void TaskOverdueHandler(TaskItem task);

class DeadlineMonitor(IRepository<TaskItem> repository) : IDisposable
{
    const int CheckInterval = 15000;
    private readonly CancellationTokenSource _cts = new();
    private readonly IRepository<TaskItem> _repository = repository;
    private Task? _monitorTask;
    public event TaskOverdueHandler? TaskOverdue;

    public void Start()
    {
        if (_monitorTask != null)
            throw new InvalidOperationException("Monitor is already running.");
        _monitorTask = Task.Run(async () =>
        {
            while (!_cts.Token.IsCancellationRequested)
            {
                try
                {
                    var overdueTasks = _repository.GetBy(t => t.IsOverdue);
                    foreach (var task in overdueTasks)
                    {
                        TaskOverdue?.Invoke(task);
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch { /* keep monitor alive */ }

                try
                {
                    await Task.Delay(CheckInterval, _cts.Token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }, _cts.Token);
    }

    public void Dispose()
    {
        _cts.Cancel();
        try { _monitorTask?.Wait(2000); } catch { /* ignore */ }
        _cts.Dispose();
    }
}
