using System.Globalization;
using System.Text.RegularExpressions;

namespace AdventOfCode.Core.Extensions;

public static partial class StringExtensions
{
    public static List<string> GetLines(this string value)
    {
        return value.NormalizeBreaks().TrimEnd('\n').Split('\n').ToList();
    }

    public static List<string> SplitOnBlankLines(this string value)
    {
        return value.NormalizeBreaks().TrimEnd('\n').Split("\n\n").ToList();
    }

    public static string NormalizeBreaks(this string value) => value.Replace("\r", "");

    public static List<int> ToIntList(this string value, string separator = ",")
    {
        return value.Split(separator).Select(int.Parse).ToList();
    }

    public static IEnumerable<T> GetNumbers<T>(this string value) where T : IParsable<T>
    {
        return UnsignedDigitRegex().Matches(value).Select(m => T.Parse(m.Value, new CultureInfo("en-US")));
    }

    [GeneratedRegex(@"-?\d+")]
    private static partial Regex UnsignedDigitRegex();
}