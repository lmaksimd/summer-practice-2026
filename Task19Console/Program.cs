using System;
using System.Collections.Generic;
using System.IO;
using ScottPlot;

namespace Task19
{
    class Program
    {
        static void Main()
        {
            List<double> steps = new List<double>();
            List<double> tasks = new List<double>();
            int stepCounter = 1;

            for (int round = 1; round <= 3; round++)
            {
                for (int taskId = 1; taskId <= 5; taskId++)
                {
                    steps.Add(stepCounter);
                    tasks.Add(taskId);
                    stepCounter++;
                }
            }

            var plt = new Plot();
            var scatter = plt.Add.Scatter(steps.ToArray(), tasks.ToArray());
            scatter.LineWidth = 2;
            scatter.MarkerSize = 8;

            plt.Title("Диаграмма выполнения длительных операций");
            plt.XLabel("Такты выполнения (Шаги процессорного времени)");
            plt.YLabel("Идентификатор команды (ID)");
            
            double[] yPositions = { 1, 2, 3, 4, 5 };
            string[] yLabels = { "ID: 1", "ID: 2", "ID: 3", "ID: 4", "ID: 5" };
            plt.Axes.Left.SetTicks(yPositions, yLabels);

            double[] xPositions = new double[15];
            string[] xLabels = new string[15];
            for(int i = 0; i < 15; i++)
            {
                xPositions[i] = i + 1;
                xLabels[i] = (i + 1).ToString();
            }
            plt.Axes.Bottom.SetTicks(xPositions, xLabels);

            string chartPath = Path.Combine(Directory.GetCurrentDirectory(), "chart_task19.png");
            plt.SavePng(chartPath, 900, 500);
        }
    }
}