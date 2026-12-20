using System.Collections.ObjectModel;
using System.Numerics;

namespace AdventOfCode.Core.Math;

/// <summary>
/// A position or direction in three dimensions. Use the aliases Vector3Int and Vector3Long, see Directory.Build.props.
/// </summary>
public readonly record struct Vector3<T>(T X, T Y, T Z) where T : struct, INumber<T>
{
    public static readonly Vector3<T> Zero = new(T.Zero, T.Zero, T.Zero);
    public static readonly Vector3<T> One = new(T.One, T.One, T.One);

    /// <summary>The directions to the 6 positions that share a face, e.g. the sides of a cube.</summary>
    public static readonly ReadOnlyCollection<Vector3<T>> CardinalDirections = new([
        new(T.One, T.Zero, T.Zero), new(-T.One, T.Zero, T.Zero),
        new(T.Zero, T.One, T.Zero), new(T.Zero, -T.One, T.Zero),
        new(T.Zero, T.Zero, T.One), new(T.Zero, T.Zero, -T.One)
    ]);

    public static Vector3<T> operator -(Vector3<T> value) => new(-value.X, -value.Y, -value.Z);
    public static Vector3<T> operator -(Vector3<T> a, T b) => new(a.X - b, a.Y - b, a.Z - b);
    public static Vector3<T> operator -(Vector3<T> a, Vector3<T> b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    public static Vector3<T> operator +(Vector3<T> a, T b) => new(a.X + b, a.Y + b, a.Z + b);
    public static Vector3<T> operator +(Vector3<T> a, Vector3<T> b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    public static Vector3<T> operator *(Vector3<T> value, T multiplier) => new(value.X * multiplier, value.Y * multiplier, value.Z * multiplier);
    public static Vector3<T> operator *(Vector3<T> a, Vector3<T> b) => new(a.X * b.X, a.Y * b.Y, a.Z * b.Z);
    public static Vector3<T> operator /(Vector3<T> value, T divider) => new(value.X / divider, value.Y / divider, value.Z / divider);
    public static Vector3<T> operator /(Vector3<T> a, Vector3<T> b) => new(a.X / b.X, a.Y / b.Y, a.Z / b.Z);

    public override string ToString() => $"<{X},{Y},{Z}>";
}
