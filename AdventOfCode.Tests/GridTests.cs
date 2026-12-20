using AdventOfCode.Core.Common;
using AdventOfCode.Core.Math;

namespace AdventOfCode.Tests;

[TestClass]
public class GridTests
{
    private readonly Grid<int> _grid = Grid<int>.CreateGridFromString("123\n406", c => c - '0');

    [TestMethod]
    public void OriginIsBottomLeft()
    {
        Assert.AreEqual(new Vector2Int(3, 2), _grid.Size);
        Assert.AreEqual(4, _grid.GetValueOrDefault(0, 0));
        Assert.AreEqual(1, _grid.GetValueOrDefault(Vector2Int.Zero + Vector2Int.Up));
    }

    [TestMethod]
    public void TryGetValueDistinguishesZeroFromOutOfBounds()
    {
        Assert.IsTrue(_grid.TryGetValue(new Vector2Int(1, 0), out var value));
        Assert.AreEqual(0, value);
        Assert.IsFalse(_grid.TryGetValue(new Vector2Int(3, 0), out _));
        Assert.IsFalse(_grid.TryGetValue(new Vector2Int(0, -1), out _));
    }

    [TestMethod]
    public void TrailingLineBreakIsIgnored()
    {
        Assert.AreEqual(new Vector2Int(2, 2), Grid<char>.CreateCharGrid("ab\r\ncd\r\n").Size);
    }

    [TestMethod]
    public void NeighborsStayWithinBounds()
    {
        Assert.AreEqual(2, _grid.GetNeighbors(Vector2Int.Zero).Count);
        Assert.AreEqual(3, _grid.GetNeighbors(Vector2Int.Zero, includeDiagonals: true).Count);
        Assert.AreEqual(5, _grid.GetNeighbors(new Vector2Int(1, 0), includeDiagonals: true).Count);
    }

    [TestMethod]
    public void SubGridIsTakenFromBottomLeft()
    {
        var subGrid = _grid.CreateSubGrid(new Vector2Int(1, 0), new Vector2Int(2, 2));

        Assert.IsNotNull(subGrid);
        Assert.AreEqual(0, subGrid.GetValueOrDefault(0, 0));
        Assert.AreEqual(3, subGrid.GetValueOrDefault(1, 1));
        Assert.IsNull(_grid.CreateSubGrid(new Vector2Int(2, 0), new Vector2Int(2, 2)));
    }
}
