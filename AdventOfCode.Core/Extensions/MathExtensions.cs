using System.Numerics;

namespace AdventOfCode.Core.Extensions;

public static class MathExtensions
{
    /// <summary>
    /// The remainder that is never negative, unlike the % operator: (-1).Modulo(5) is 4 while -1 % 5 is -1.
    /// </summary>
    public static T Modulo<T>(this T value, T modulus) where T : INumber<T>
    {
        var remainder = value % modulus;
        return T.IsNegative(remainder) ? remainder + T.Abs(modulus) : remainder;
    }

    public static long LeastCommonMultiple(long a, long b)
    {
        if (a == 0 || b == 0) return 0;

        // Divide before multiplying to prevent an unnecessary overflow
        return a / GreatestCommonDivisor(a, b) * b;
    }

    public static long GreatestCommonDivisor(long a, long b)
    {
        return b == 0 ? a : GreatestCommonDivisor(b, a % b);
    }
}