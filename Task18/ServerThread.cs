using System;
using System.Collections.Concurrent;
using System.Threading;

namespace Task18;

public class ServerThread
{
    private readonly BlockingCollection<ICommand> _queue = new();
    private readonly IScheduler _scheduler;
    private readonly Action<Exception> _exceptionHandler;
    private Thread _thread;
    private volatile bool _isHardStopped;
    private volatile bool _isSoftStopped;

    public int ManagedThreadId => _thread?.ManagedThreadId ?? -1;

    public ServerThread(IScheduler scheduler, Action<Exception> exceptionHandler = null)
    {
        _scheduler = scheduler;
        _exceptionHandler = exceptionHandler;
    }

    public void Start()
    {
        _thread = new Thread(Run);
        _thread.Start();
    }

    public void AddCommand(ICommand command)
    {
        if (!_queue.IsAddingCompleted && !_isHardStopped)
        {
            _queue.Add(command);
        }
    }

    public void WaitUntilCompleted()
    {
        _thread?.Join();
    }

    internal void ExecuteHardStop()
    {
        CheckThreadAffinity();
        _isHardStopped = true;
        _queue.CompleteAdding();
    }

    internal void ExecuteSoftStop()
    {
        CheckThreadAffinity();
        _isSoftStopped = true;
        _queue.CompleteAdding();
    }

    private void CheckThreadAffinity()
    {
        if (Thread.CurrentThread.ManagedThreadId != ManagedThreadId)
        {
            throw new InvalidOperationException();
        }
    }

    private void Run()
    {
        while (!_isHardStopped)
        {
            if (_isSoftStopped && _queue.Count == 0 && !_scheduler.HasCommand())
            {
                break;
            }

            int timeout = _scheduler.HasCommand() ? 0 : -1;

            try
            {
                if (_queue.TryTake(out var cmd, timeout))
                {
                    cmd?.Execute();
                }
                else if (_scheduler.HasCommand())
                {
                    var scheduledCmd = _scheduler.Select();
                    scheduledCmd?.Execute();
                }
            }
            catch (InvalidOperationException)
            {
            }
            catch (Exception ex)
            {
                _exceptionHandler?.Invoke(ex);
            }
        }
    }
}