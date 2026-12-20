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

    [TestMethod]
    public void Vector3IntCalculatesPerAxis()
    {
        var vector = new Vector3Int(2, 4, 6);

        Assert.AreEqual(new Vector3Int(3, 5, 7), vector + Vector3Int.One);
        Assert.AreEqual(new Vector3Int(1, 2, 3), vector / 2);
        Assert.AreEqual(Vector3Int.Zero, vector - vector);
        Assert.AreEqual("<2,4,6>", vector.ToString());
        Assert.AreEqual(6, Vector3Int.CardinalDirections.Distinct().Count());
    }

    [TestMethod]
    public void DirectionsAreTheSameForIntAndLong()
    {
        CollectionAssert.AreEqual(
            Vector2Int.AllDirections.Select(v => new Vector2Long(v.X, v.Y)).ToList(),
            Vector2Long.AllDirections.ToList());
        Assert.AreEqual(8, Vector2Int.AllDirections.Distinct().Count());
        Assert.AreEqual(new Vector2Int(1, -1), Vector2Int.SouthEast);
    }

    [TestMethod]
    public void LongVectorsDoNotOverflow()
    {
        Assert.AreEqual(new Vector2Long(10_000_000_000, 5), new Vector2Long(5_000_000_000, 2) * 2 + new Vector2Long(0, 1));
        Assert.AreEqual(new Vector3Long(6_000_000_000, 2, 2), new Vector3Long(3_000_000_000, 1, 1) * 2);
    }
}
