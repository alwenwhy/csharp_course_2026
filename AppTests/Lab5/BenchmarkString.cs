using System.Text;
using App.Lab5;
using App.Lab5.Practice;

namespace AppTests.Lab5;

[TestFixture]
public class RealBenchmarkUsageSample
{
    [Test]
    public void StringConstructorFasterThanStringBuilder()
    {
        var benchmark = new Benchmark();
        var repetitionCount = 10000;
        
        var stringBuilderTask =  new StringBuilderTask();
        var stringConstructorTask = new StringConstructorTask();
        
        var stringBuilderTime = benchmark.MeasureDurationInMs(stringBuilderTask, repetitionCount);
        var stringConstructorTime = benchmark.MeasureDurationInMs(stringConstructorTask, repetitionCount);
        
        Assert.That(stringConstructorTime, Is.LessThan(stringBuilderTime), 
            $"StringConstructor ({stringConstructorTime:F4} ms) must be faster than StringBuilder ({stringBuilderTime:F4} ms)");
    }
}

public class StringBuilderTask : ITask
{
    public void Run()
    {
        var sb = new StringBuilder();
        for (var i = 0; i < 10000; i++)
        {
            sb.Append('a');
        }
        var result =  sb.ToString();
    }
}

public class StringConstructorTask : ITask
{
    public void Run()
    {
        var result = new string('a', 10000);
    }
}