using System.Collections.Generic;

namespace Task18;

public class RoundRobinScheduler : IScheduler
{
    private readonly Queue<ICommand> _commands = new();

    public bool HasCommand()
    {
        return _commands.Count > 0;
    }

    public ICommand Select()
    {
        return _commands.Dequeue();
    }

    public void Add(ICommand cmd)
    {
        _commands.Enqueue(cmd);
    }
}