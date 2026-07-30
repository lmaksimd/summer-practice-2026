using System;
using System.Collections.Concurrent;
using System.Threading;

namespace Task17;

public class ServerThread
{
    private readonly BlockingCollection<ICommand> _queue = new();
    private readonly Action<Exception> _exceptionHandler;
    private Thread _thread;
    private volatile bool _isHardStopped;

    public int ManagedThreadId => _thread?.ManagedThreadId ?? -1;

    public ServerThread(Action<Exception> exceptionHandler = null)
    {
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
        _queue.CompleteAdding();
    }

    private void CheckThreadAffinity()
    {
        if (Thread.CurrentThread.ManagedThreadId != ManagedThreadId)
        {
            throw new InvalidOperationException("Команда остановки должна выполняться только в том потоке, который она останавливает.");
        }
    }

    private void Run()
    {
        try
        {
            foreach (var command in _queue.GetConsumingEnumerable())
            {
                if (_isHardStopped)
                {
                    break;
                }

                try
                {
                    command.Execute();
                }
                catch (Exception ex)
                {
                    _exceptionHandler?.Invoke(ex);
                }

                if (_isHardStopped)
                {
                    break;
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
    }
}