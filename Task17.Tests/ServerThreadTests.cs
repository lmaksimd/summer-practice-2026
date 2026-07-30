using System;
using Task17;
using Xunit;

namespace Task17.Tests;

public class ServerThreadTests
{
    private class MockCommand : ICommand
    {
        public bool IsExecuted { get; private set; }

        public void Execute()
        {
            IsExecuted = true;
        }
    }

    [Fact]
    public void HardStop_ImmediatelyStopsThread_IgnoresRemainingCommands()
    {
        var server = new ServerThread();
        var cmd1 = new MockCommand();
        var cmd2 = new MockCommand();
        var hardStop = new HardStopCommand(server);

        server.AddCommand(cmd1);
        server.AddCommand(hardStop);
        server.AddCommand(cmd2);

        server.Start();
        server.WaitUntilCompleted();

        Assert.True(cmd1.IsExecuted);
        Assert.False(cmd2.IsExecuted);
    }

    [Fact]
    public void SoftStop_ExecutesRemainingCommands_ThenStops()
    {
        var server = new ServerThread();
        var cmd1 = new MockCommand();
        var cmd2 = new MockCommand();
        var softStop = new SoftStopCommand(server);

        server.AddCommand(cmd1);
        server.AddCommand(softStop);
        server.AddCommand(cmd2);

        server.Start();
        server.WaitUntilCompleted();

        Assert.True(cmd1.IsExecuted);
        Assert.True(cmd2.IsExecuted);
    }

    [Fact]
    public void StopCommands_ThrowException_IfExecutedFromWrongThread()
    {
        var server = new ServerThread();
        server.Start();

        var softStop = new SoftStopCommand(server);
        var hardStop = new HardStopCommand(server);

        Assert.Throws<InvalidOperationException>(() => softStop.Execute());
        Assert.Throws<InvalidOperationException>(() => hardStop.Execute());

        server.AddCommand(new HardStopCommand(server));
        server.WaitUntilCompleted();
    }
}