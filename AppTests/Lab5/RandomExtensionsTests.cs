using App.Lab5.Practice;

namespace AppTests.Lab5;

public class RandomExtensionsTests
{
    [Test]
    public void NextInclusive_WithValidRange_ReturnsValueInRange()
    {
        var random =  new Random();

        for (var i = 0; i < 1000; i++)
        {
            var result = random.NextInclusive(10, 20);
            Assert.That(result, Is.InRange(10, 20));
        }
    }
    
    [Test]
    public void NextInclusive_WithValidNegativeRange_ReturnsValueInRange()
    {
        var random =  new Random();

        for (var i = 0; i < 1000; i++)
        {
            var result = random.NextInclusive(-20, -10);
            Assert.That(result, Is.InRange(-20, -10));
        }
    }

    [Test]
    public void NextExclusive_WithZeroOneRange_CanReturnMinValue()
    {
        var random =  new Random();
        var gotMin = false;

        while (!gotMin)
        {
            gotMin = random.NextInclusive(0, 1) == 0;
        }
        
        Assert.That(gotMin, Is.True);
    }
    
    [Test]
    public void NextExclusive_WithZeroOneRange_CanReturnMaxValue()
    {
        var random =  new Random();
        var gotMax = false;

        while (!gotMax)
        {
            gotMax = random.NextInclusive(0, 1) == 1;
        }
        
        Assert.That(gotMax, Is.True);
    }

    [Test]
    public void NextDoubleInclusive_WithValidRange_ReturnsValueInRange()
    {
        var random =  new Random();

        for (var i = 0; i < 1000; i++)
        {
            var result = random.NextDoubleInclusive(10.0, 20.0);
            Assert.That(result, Is.InRange(10.0, 20.0));
        }
    }
    
    [Test]
    public void NextDoubleInclusive_WithValidNegativeRange_ReturnsValueInRange()
    {
        var random =  new Random();

        for (var i = 0; i < 1000; i++)
        {
            var result = random.NextDoubleInclusive(-20.0, -10.0);
            Assert.That(result, Is.InRange(-20.0, -10.0));
        }
    }
    
    [Test]
    public void NextDoubleInclusive_WithSameMinMax_ReturnsThatValue()
    {
        var random =  new Random();
        var result = random.NextDoubleInclusive(42.0, 42.0);
        Assert.That(result, Is.EqualTo(42.0));
    }
    
    [Test]
    public void NextInclusive_WithSameMinMax_ReturnsThatValue()
    {
        var random =  new Random();
        var result = random.NextInclusive(42, 42);
        Assert.That(result, Is.EqualTo(42));
    }
}