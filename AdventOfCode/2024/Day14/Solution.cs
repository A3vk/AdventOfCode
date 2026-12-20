using AdventOfCode.Core;
using AdventOfCode.Core.Extensions;
using AdventOfCode.Core.Math;

namespace AdventOfCode._2024.Day14;

[ProblemName("Restroom Redoubt")]
public class Solution : SolverBase<string, IEnumerable<Robot>>
{
    private readonly Vector2Int _size = new Vector2Int(101, 103);
    
    protected override string SolvePartOne(IEnumerable<Robot> input)
    {
        throw new NotImplementedException();
    }

    protected override string SolvePartTwo(IEnumerable<Robot> input)
    {
        throw new NotImplementedException();
    }

    protected override IEnumerable<Robot> Parse(string input) => 
        input.GetLines()
            .Select(x => x.GetNumbers<int>().ToList())
            .Select(x => new Robot(new Vector2Int(x[0], x[1]), new Vector2Int(x[2], x[3])));
}

public record struct Robot(Vector2Int Position, Vector2Int Velocity);