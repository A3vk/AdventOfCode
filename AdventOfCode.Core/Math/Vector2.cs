using System.Collections.ObjectModel;
using System.Numerics;

namespace AdventOfCode.Core.Math;

/// <summary>
/// A position or direction in two dimensions. Use the aliases Vector2Int and Vector2Long, see Directory.Build.props.
/// </summary>
public record struct Vector2<T> : IFormattable where T : struct, INumber<T>
{
    public static readonly Vector2<T> Zero = new(T.Zero, T.Zero);
    public static readonly Vector2<T> One = new(T.One, T.One);
    
    public static readonly Vector2<T> Down = new(T.Zero, -T.One);
    public static readonly Vector2<T> Left = new(-T.One, T.Zero);
    public static readonly Vector2<T> Right = new(T.One, T.Zero);
    public static readonly Vector2<T> Up = new(T.Zero, T.One);

    public static readonly Vector2<T> North = Up;
    public static readonly Vector2<T> East = Right;
    public static readonly Vector2<T> South = Down;
    public static readonly Vector2<T> West = Left;
    
    public static readonly Vector2<T> UpLeft = new(-T.One, T.One);
    public static readonly Vector2<T> UpRight = new(T.One, T.One);
    public static readonly Vector2<T> DownLeft = new(-T.One, -T.One);
    public static readonly Vector2<T> DownRight = new(T.One, -T.One);
    
    public static readonly Vector2<T> NorthEast = UpRight;
    public static readonly Vector2<T> SouthEast = DownRight;
    public static readonly Vector2<T> SouthWest = DownLeft;
    public static readonly Vector2<T> NorthWest = UpLeft;

    public static readonly ReadOnlyCollection<Vector2<T>> CardinalDirections = new([North, East, South, West]);
    public static readonly ReadOnlyCollection<Vector2<T>> OrdinalDirections = new([NorthEast, SouthEast, SouthWest, NorthWest]);
    public static readonly ReadOnlyCollection<Vector2<T>> AllDirections = new([..CardinalDirections, ..OrdinalDirections]);
    
    
    public Vector2(T x, T y)
    {
        X = x;
        Y = y;
    }
    
    public T X { get; private set; }
    public T Y { get; private set; }
        
    public static Vector2<T> operator -(Vector2<T> value) => new(-value.X, -value.Y);
    public static Vector2<T> operator -(Vector2<T> a, T b) => new(a.X - b, a.Y - b);
    public static Vector2<T> operator -(Vector2<T> a, Vector2<T> b) => new(a.X - b.X, a.Y - b.Y);
    public static Vector2<T> operator +(Vector2<T> a, T b) => new(a.X + b, a.Y + b);
    public static Vector2<T> operator +(Vector2<T> a, Vector2<T> b) => new(a.X + b.X, a.Y + b.Y);
    public static Vector2<T> operator *(Vector2<T> value, T multiplier) => new(value.X * multiplier, value.Y * multiplier);
    public static Vector2<T> operator * (Vector2<T> a, Vector2<T> b) => new(a.X * b.X, a.Y * b.Y);
    public static Vector2<T> operator /(Vector2<T> value, T divider) => new(value.X / divider, value.Y / divider);
    public static Vector2<T> operator /(Vector2<T> a, Vector2<T> b) => new(a.X / b.X, a.Y / b.Y);

    public static Vector2<T> Rotate90Degrees(Vector2<T> value, bool rotateClockwise = true)
    {
        var rotationVector = new Vector2<T>(T.Zero, rotateClockwise ? -T.One : T.One);
        var newX = value.X * rotationVector.X - value.Y * rotationVector.Y;
        var newY = value.Y * rotationVector.X + value.X * rotationVector.Y;
        return new Vector2<T>(newX, newY);
    }
    
    public void Rotate90Degrees(bool rotateClockwise = true)
    {
        var rotationVector = new Vector2<T>(T.Zero, rotateClockwise ? -T.One : T.One);
        var newX = X * rotationVector.X - Y * rotationVector.Y;
        var newY = Y * rotationVector.X + X * rotationVector.Y;
        X = newX;
        Y = newY;
    }
    
    // IFormattable
    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        FormattableString formattable = $"<{X},{Y}>";
        return formattable.ToString(formatProvider);
    }

    public override string ToString()
    {
        return $"<{X},{Y}>";
    }
}