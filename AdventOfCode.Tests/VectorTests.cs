using AdventOfCode.Core.Math;

namespace AdventOfCode.Tests;

[TestClass]
public class VectorTests
{
    [TestMethod]
    public void RotatesInBothDirections()
    {
        Assert.AreEqual(Vector2Int.Right, Vector2Int.Rotate90Degrees(Vector2Int.Up));
        Assert.AreEqual(Vector2Int.Left, Vector2Int.Rotate90Degrees(Vector2Int.Up, rotateClockwise: false));
        Assert.AreEqual(Vector2Long.Right, Vector2Long.Rotate90Degrees(Vector2Long.Up));
        Assert.AreEqual(Vector2Long.Left, Vector2Long.Rotate90Degrees(Vector2Long.Up, rotateClockwise: false));
    }

    [TestMethod]
    public void RotatingInPlaceChangesOnlyTheVariable()
    {
        var direction = Vector2Int.Up;
        direction.Rotate90Degrees();

        Assert.AreEqual(Vector2Int.Right, direction);
        Assert.AreEqual(new Vector2Int(0, 1), Vector2Int.Up);
    }

    [TestMethod]
    public void RotatingAConstantDoesNotChangeIt()
    {
        Vector2Int.Up.Rotate90Degrees();
        Vector2Long.Up.Rotate90Degrees();

        Assert.AreEqual(new Vector2Int(0, 1), Vector2Int.Up);
        Assert.AreEqual(new Vector2Long(0, 1), Vector2Long.Up);
    }
}
