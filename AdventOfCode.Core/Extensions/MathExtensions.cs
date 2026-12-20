namespace AdventOfCode.Core.Extensions;

public static class MathExtensions
{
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