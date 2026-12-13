namespace App.Lab5;

public interface IBenchmark
{
    double MeasureDurationInMs(ITask task, int repetitionCount);
}