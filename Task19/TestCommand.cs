using System;

namespace Task19
{
    public interface ICommand
    {
        void Execute();
    }

    public class TestCommand : ICommand
    {
        private readonly int _id;
        private readonly Action<ICommand> _requeueAction;
        private int _counter = 0;

        public TestCommand(int id, Action<ICommand> requeueAction)
        {
            _id = id;
            _requeueAction = requeueAction;
        }

        public void Execute()
        {
            Console.WriteLine($"Поток {_id} вызов {++_counter}");

            if (_counter < 3)
            {
                _requeueAction(this);
            }
        }
    }
}