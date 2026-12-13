using System.Security.Cryptography;
using App.Lab5;
using App.Lab5.Practice;

namespace App;

public static class Program
{
    public static void Main()
    {
        var benchmark = new Benchmark();
        const int repetitionsCount = 100;

        var arrayResults = EExperiments.BuildChartDataForArrayCreation(benchmark, repetitionsCount);
        PrintResults(arrayResults);

        var methodResults = EExperiments.BuildChartDataForMethodCall(benchmark, repetitionsCount);
        PrintResults(methodResults);
    }

    private static void PrintResults(ChartData data)
    {
        Console.WriteLine(data.Title);
        Console.WriteLine($"{"Fields",10} {"Class (ms)",15} {"Struct (ms)",15}");

        for (var i = 0; i < data.ClassPoints.Count; i++)
        {
            var classPoint = data.ClassPoints[i];
            var structPoint = data.StructPoints[i];

            Console.WriteLine(
                $"{classPoint.FieldsCount,10} " +
                $"{classPoint.AverageTime,15:F6} " +
                $"{structPoint.AverageTime,15:F6}");
        }

        Console.WriteLine();
    }
}