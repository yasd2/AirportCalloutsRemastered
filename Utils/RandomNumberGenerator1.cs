using System;

namespace AirportCalloutsRemastered.Utils;

public class RandomNumberGenerator1
{
    private static Random random = new Random();

    /// <summary>
    /// Returns the next random value under a certain value.
    /// </summary>
    public static int Next(int maxValue) => random.Next(maxValue);

    /// <summary>
    /// Returns the next random value within a range.
    /// </summary>
    public static int Next(int minValue, int maxValue)
    {
        if (minValue >= maxValue)
        {
            throw new ArgumentException("minValue must be less than maxValue");
        }

        return random.Next(minValue, maxValue);
    }
}