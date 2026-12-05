using Microsoft.VisualBasic;

namespace App.Lab5.Practice;

public class EExperiments
{
    public static ChartData BuildChartDataForArrayCreation(
        IBenchmark benchmark, int repetitionsCount)
    {
        var classesTimes = new List<ExperimentResult>();
        var structuresTimes = new List<ExperimentResult>();

        BuildChartData(
            ExperimentType.ArrayCreation, 
            benchmark, 
            repetitionsCount, 
            classesTimes, 
            structuresTimes);

        return new ChartData
        {
            Title = "Create array",
            ClassPoints = classesTimes,
            StructPoints = structuresTimes
        };
    }

    public static ChartData BuildChartDataForMethodCall(
        IBenchmark benchmark, int repetitionsCount)
    {
        var classesTimes = new List<ExperimentResult>();
        var structuresTimes = new List<ExperimentResult>();

        BuildChartData(
            ExperimentType.MethodCall, 
            benchmark, 
            repetitionsCount, 
            classesTimes, 
            structuresTimes);

        return new ChartData
        {
            Title = "Call method with argument",
            ClassPoints = classesTimes,
            StructPoints = structuresTimes
        };
    }

    private static void BuildChartData(
        ExperimentType experimentType, 
        IBenchmark benchmark, 
        int repetitionsCount,
        List<ExperimentResult> classesTimes, 
        List<ExperimentResult> structuresTimes)
    {
        foreach (var fieldCount in Constants.FieldCounts)
        {
            ITask classTask;
            ITask structTask;

            if (experimentType == ExperimentType.ArrayCreation)
            {
                classTask = new ClassArrayCreationTask(fieldCount);
                structTask = new StructArrayCreationTask(fieldCount);
            }
            else
            {
                classTask = new MethodCallWithClassArgumentTask(fieldCount);
                structTask = new MethodCallWithStructArgumentTask(fieldCount);
            }

            var classTime = benchmark.MeasureDurationInMs(classTask, repetitionsCount);
            classesTimes.Add(new ExperimentResult(fieldCount, classTime));

            var structTime = benchmark.MeasureDurationInMs(structTask, repetitionsCount);
            structuresTimes.Add(new ExperimentResult(fieldCount, structTime));
        }
    }
}