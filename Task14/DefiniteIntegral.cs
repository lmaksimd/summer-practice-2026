using System;
using System.Threading;

namespace Task14
{
    public class DefiniteIntegral
    {
        public static double Solve(double a, double b, Func<double, double> function, double step, int threadsNumber)
        {
            double totalArea = 0.0;
            
            Barrier barrier = new Barrier(threadsNumber + 1);
            
            double segmentLength = (b - a) / threadsNumber;

            for (int i = 0; i < threadsNumber; i++)
            {
                int threadIndex = i;

                Thread thread = new Thread(() =>
                {
                    double localA = a + threadIndex * segmentLength;
                    double localB = (threadIndex == threadsNumber - 1) ? b : localA + segmentLength;

                    double localArea = 0.0;
                    double currentX = localA;

                    while (currentX < localB)
                    {
                        double nextX = currentX + step;
                        if (nextX > localB) nextX = localB;

                        localArea += (function(currentX) + function(nextX)) / 2.0 * (nextX - currentX);
                        currentX = nextX;
                    }

                    double initialValue, computedValue;
                    do
                    {
                        initialValue = totalArea;
                        computedValue = initialValue + localArea;
                    }
                    while (initialValue != Interlocked.CompareExchange(ref totalArea, computedValue, initialValue));

                    barrier.SignalAndWait();
                });

                thread.Start();
            }

            barrier.SignalAndWait();

            return totalArea;
        }
    }
}