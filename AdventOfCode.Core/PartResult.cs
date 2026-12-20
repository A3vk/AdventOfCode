namespace AdventOfCode.Core;

public enum PartStatus
{
    Solved,
    NotImplemented,
    Failed
}

/// <param name="Name">Display name of the part, e.g. "Part one".</param>
/// <param name="Output">The answer when solved, otherwise a description of what went wrong.</param>
/// <param name="Elapsed">Time spent on the part, including parsing the input.</param>
public record PartResult(string Name, PartStatus Status, string Output, TimeSpan Elapsed);
