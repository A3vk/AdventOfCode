using AdventOfCode.Core.Math;

namespace AdventOfCode.Core.Common;

/// <summary>A value that knows its position in the grid. Immutable, so it is safe to use in a HashSet or as a dictionary key.</summary>
public record Node<T>(T Value, Vector2Int Position);
