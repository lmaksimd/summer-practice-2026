using System;
using System.Collections.Generic;
using Task18;
using Xunit;

namespace Task18.Tests;

public class SchedulerTests
{
    private class StepCommand : ICommand
    {
        private readonly IScheduler _scheduler;
        private readonly List<string> _log;
        private readonly string _name;
        private int _steps;

        public StepCommand(IScheduler scheduler, List<string> log, string name, int steps)
        {
            _scheduler = scheduler;
            _log = log;
            _name = name;
            _steps = steps;
        }

        public void Execute()
        {
            _log.Add(_name);
            _steps--;
            if (_steps > 0)
            {
                _scheduler.Add(this);
            }
        }
    }

    [Fact]
    public void Scheduler_ExecutesCommands_InRoundRobinFashion()
    {
        var scheduler = new RoundRobinScheduler();
        var server = new ServerThread(scheduler);
        var log = new List<string>();

        var cmdA = new StepCommand(scheduler, log, "A", 2);
        var cmdB = new StepCommand(scheduler, log, "B", 2);
        var softStop = new SoftStopCommand(server);

        server.AddCommand(cmdA);
        server.AddCommand(cmdB);
        server.AddCommand(softStop);

        server.Start();
        server.WaitUntilCompleted();

        Assert.Equal(4, log.Count);
        Assert.Equal("A", log[0]);
        Assert.Equal("B", log[1]);
        Assert.Equal("A", log[2]);
        Assert.Equal("B", log[3]);
    }
}