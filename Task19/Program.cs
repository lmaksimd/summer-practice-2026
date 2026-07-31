using System;
using System.Collections.Concurrent;
using System.Threading;

namespace Task19
{
    public class HardStopCommand : ICommand
    {
        private readonly BlockingCollection<ICommand> _queue;

        public HardStopCommand(BlockingCollection<ICommand> queue)
        {
            _queue = queue;
        }

        public void Execute()
        {
            Console.WriteLine("Получена команда HardStop. Остановка очереди...");
            _queue.CompleteAdding(); 
        }
    }

    class Program
    {
        static void Main()
        {
            var queue = new BlockingCollection<ICommand>();
            
            Action<ICommand> enqueue = cmd => 
            {
                if (!queue.IsAddingCompleted) queue.Add(cmd);
            };

            Console.WriteLine("--- Старт иллюстрации ---");

            for (int i = 1; i <= 5; i++)
            {
                queue.Add(new TestCommand(i, enqueue));
            }

            var serverThread = new Thread(() =>
            {
                try
                {
                    foreach (var cmd in queue.GetConsumingEnumerable())
                    {
                        cmd.Execute();
                        Thread.Sleep(10); 
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка в потоке: {ex.Message}");
                }
                finally
                {
                    Console.WriteLine("Серверный поток успешно остановлен.");
                }
            });

            serverThread.Start();

            Thread.Sleep(500); 
            queue.Add(new HardStopCommand(queue));

            serverThread.Join(); 
        }
    }
}