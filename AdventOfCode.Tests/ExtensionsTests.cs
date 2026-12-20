using AdventOfCode.Core.Extensions;

namespace AdventOfCode.Tests;

[TestClass]
public class ExtensionsTests
{
    [TestMethod]
    public void GetLinesIgnoresTrailingLineBreaks()
    {
        CollectionAssert.AreEqual(new[] { " a", "", "b" }, " a\r\n\r\nb\r\n".GetLines());
    }

    [TestMethod]
    public void SplitOnBlankLinesHandlesWindowsLineBreaks()
    {
        CollectionAssert.AreEqual(new[] { "a\nb", "c" }, "a\r\nb\r\n\r\nc\r\n".SplitOnBlankLines());
    }

    [TestMethod]
    public void GetNumbersIncludesMinusSigns()
    {
        CollectionAssert.AreEqual(new[] { 12, -3, 4 }, "x=12, y=-3 (4)".GetNumbers<int>().ToList());
        CollectionAssert.AreEqual(new[] { 3, -7 }, "3-7".GetNumbers<int>().ToList());
        CollectionAssert.AreEqual(new[] { 10000000000000L }, "10000000000000".GetNumbers<long>().ToList());
    }

    [TestMethod]
    public void SelectTwoCombinesConsecutiveItems()
    {
        CollectionAssert.AreEqual(new[] { 2, 3 }, new[] { 1, 3, 6 }.SelectTwo((a, b) => b - a).ToList());
    }

    [TestMethod]
    public void LeastCommonMultipleDoesNotOverflowEarly()
    {
        Assert.AreEqual(12, MathExtensions.LeastCommonMultiple(4, 6));
        Assert.AreEqual(4_000_000_000, MathExtensions.LeastCommonMultiple(4_000_000_000, 4_000_000_000));
        Assert.AreEqual(0, MathExtensions.LeastCommonMultiple(0, 0));
    }

    [TestMethod]
    public void ModuloIsNeverNegative()
    {
        Assert.AreEqual(4, (-1).Modulo(5));
        Assert.AreEqual(0, (-10).Modulo(5));
        Assert.AreEqual(2, 7.Modulo(5));
        Assert.AreEqual(9_999_999_999, (-1L).Modulo(10_000_000_000));
    }
}
