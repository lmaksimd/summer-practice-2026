using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Task14;
using ScottPlot;

namespace Task15Console
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Начинаем исследование алгоритма вычисления определенного интеграла...\n");

            Func<double, double> func = Math.Sin;
            double a = -100;
            double b = 100;
            double expectedResult = 0.0; 
            double requiredAccuracy = 1e-4;

            Console.WriteLine("1. Поиск оптимального шага...");
            double[] steps = { 1e-6, 1e-5, 1e-4, 1e-3, 1e-2, 1e-1 };
            double optimalStep = steps.Last();

            foreach (var step in steps)
            {
                double result = SolveSingleThread(a, b, func, step);
                double error = Math.Abs(result - expectedResult);
                
                if (error <= requiredAccuracy)
                {
                    optimalStep = step;
                    Console.WriteLine($"Оптимальный шаг найден: {optimalStep} (Погрешность: {error:E2} <= {requiredAccuracy})");
                    break;
                }
            }

            Console.WriteLine("\n2. Замер времени выполнения для разного количества потоков...");
            int maxThreads = Environment.ProcessorCount * 2;
            
            List<double> executionTimes = new List<double>();
            List<double> threadCounts = new List<double>();
            
            double bestMultiThreadTime = double.MaxValue;
            int optimalThreads = 1;

            for (int t = 1; t <= maxThreads; t++)
            {
                double avgTime = MeasureAverageTime(() => DefiniteIntegral.Solve(a, b, func, optimalStep, t));
                
                executionTimes.Add(avgTime);
                threadCounts.Add(t);

                Console.WriteLine($"Потоков: {t,2} | Время: {avgTime,8:F3} мс");

                if (avgTime < bestMultiThreadTime)
                {
                    bestMultiThreadTime = avgTime;
                    optimalThreads = t;
                }
            }

            var plt = new Plot();
            plt.Add.Scatter(executionTimes.ToArray(), threadCounts.ToArray());
            plt.Title("Зависимость количества потоков от времени выполнения");
            plt.XLabel("Время выполнения функции Solve, мс (Ось OX)");
            plt.YLabel("Количество потоков (Ось OY)");
            
            string chartPath = Path.Combine(Directory.GetCurrentDirectory(), "chart.png");
            plt.SavePng(chartPath, 800, 600);
            Console.WriteLine($"\nГрафик сохранен: {chartPath}");

            Console.WriteLine("\n3. Сравнение с чистой однопоточной реализацией...");
            double singleThreadTime = MeasureAverageTime(() => SolveSingleThread(a, b, func, optimalStep));
            Console.WriteLine($"Время чистой однопоточной версии: {singleThreadTime:F3} мс");
            Console.WriteLine($"Время лучшей многопоточной версии ({optimalThreads} потоков): {bestMultiThreadTime:F3} мс");

            double differencePercent = ((singleThreadTime - bestMultiThreadTime) / singleThreadTime) * 100;
            string optimizationStatus = differencePercent >= 15 
                ? "УСЛОВИЕ ВЫПОЛНЕНО (разница >= 15%)" 
                : "ТРЕБУЕТСЯ ДОП. ОПТИМИЗАЦИЯ (разница < 15%)";

            string report = $@"=== Отчет об исследовании вычисления определенного интеграла ===
Функция: sin(x) на отрезке [-100, 100]
Требуемая точность: {requiredAccuracy}

1. Оптимальный шаг интегрирования: {optimalStep}

2. Оптимальное количество потоков: {optimalThreads}

3. Результаты замеров производительности:
   - Время работы чистой однопоточной версии: {singleThreadTime:F4} мс
   - Время работы многопоточной версии ({optimalThreads} потоков): {bestMultiThreadTime:F4} мс
   - Многопоточная версия быстрее на: {differencePercent:F2}%

4. Статус по критерию приемки: {optimizationStatus}
";
            
            string reportPath = Path.Combine(Directory.GetCurrentDirectory(), "report.txt");
            File.WriteAllText(reportPath, report);
            Console.WriteLine($"Отчет сохранен: {reportPath}");
        }

        static double SolveSingleThread(double a, double b, Func<double, double> func, double step)
        {
            double area = 0.0;
            double currentX = a;

            while (currentX < b)
            {
                double nextX = currentX + step;
                if (nextX > b) nextX = b;

                area += (func(currentX) + func(nextX)) / 2.0 * (nextX - currentX);
                currentX = nextX;
            }

            return area;
        }

        static double MeasureAverageTime(Action action, int iterations = 10)
        {
            action(); 

            var sw = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++)
            {
                action();
            }
            sw.Stop();

            return sw.Elapsed.TotalMilliseconds / iterations;
        }
    }
}