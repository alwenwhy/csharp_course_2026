using System.Diagnostics;

namespace App.Lab5.Practice;

public class Benchmark : IBenchmark
{
    public double MeasureDurationInMs(ITask task, int repetitionCount)
    {
        GC.Collect();                   // Эти две строчки нужны, чтобы уменьшить вероятность того,
        GC.WaitForPendingFinalizers();  // что Garbadge Collector вызовется в середине измерений
        // и как-то повлияет на них.

        // прогревочные тесты
        for (var i = 0; i < 100; i++)
        {
            task.Run();                                    
        }

        var benchmarkTime = Stopwatch.StartNew();
        for (var i = 0; i < repetitionCount; i++)
        {
            task.Run();
        }
        benchmarkTime.Stop();
        
        return benchmarkTime.Elapsed.TotalMilliseconds / repetitionCount;
    }
}
