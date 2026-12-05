namespace App.Lab5.Practice;

public static class RandomExtensions
{
    public static int NextInclusive(this Random random, int min, int max)
    {
        return random.Next(min, max + 1);
    }

    public static double NextDoubleInclusive(this Random random, double min, double max)
    {
        return random.NextDouble() * (max - min) + min;
    }
}