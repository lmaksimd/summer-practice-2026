using System;
using System.Collections.Generic;
using System.IO;
using ScottPlot;
using Task18;

namespace Task18Console
{
    public class LocalStepCommand : ICommand
    {
        private readonly IScheduler _scheduler;
        private readonly List<string> _log;
        private readonly string _name;
        private int _steps;

        public LocalStepCommand(IScheduler scheduler, List<string> log, string name, int steps)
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

    class Program
    {
        static void Main()
        {

            var scheduler = new RoundRobinScheduler();
            var server = new ServerThread(scheduler);
            var log = new List<string>();

            var cmdA = new LocalStepCommand(scheduler, log, "Task A", 2);
            var cmdB = new LocalStepCommand(scheduler, log, "Task B", 2);
            var softStop = new SoftStopCommand(server);

            server.AddCommand(cmdA);
            server.AddCommand(cmdB);
            server.AddCommand(softStop);

            server.Start();
            server.WaitUntilCompleted();

            List<double> steps = new List<double>();
            List<double> tasks = new List<double>();

            for (int i = 0; i < log.Count; i++)
            {
                steps.Add(i + 1);
                tasks.Add(log[i].Contains("A") ? 2.0 : 1.0);
            }

            var plt = new Plot();
            var scatter = plt.Add.Scatter(steps.ToArray(), tasks.ToArray());
            scatter.LineWidth = 2;
            scatter.MarkerSize = 10;

            plt.Title("Порядок выполнения команд (Round Robin)");
            plt.XLabel("Такты выполнения (Шаги)");
            plt.YLabel("Выполняемая задача (2 - Task A, 1 - Task B)");

            string chartPath = Path.Combine(Directory.GetCurrentDirectory(), "chart_task18.png");
            plt.SavePng(chartPath, 800, 600);

            string executionResult = string.Join(" -> ", log);
            string report = 
$@"=== Отчет по задаче №18: Реализация планировщика команд ===

1. Цель работы: 
   Реализация длительных операций в потоке с использованием режима псевдопараллельной обработки (Round Robin).

2. Результаты выполнения:
   В очередь были переданы две команды (Task A и Task B), требующие по 2 шага для завершения.
   Зафиксированный порядок переключения контекста: 
   {executionResult}

3. Вывод:
   Результат доказывает успешную работу планировщика. Процессорное время разбивается на небольшие отрезки, 
   задачи выполняются циклически, уступая место друг другу, что исключает блокировку основного потока.";

            string reportPath = Path.Combine(Directory.GetCurrentDirectory(), "report.txt");
            File.WriteAllText(reportPath, report);
        }
    }
}