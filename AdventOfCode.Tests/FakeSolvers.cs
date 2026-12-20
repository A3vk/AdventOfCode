using AdventOfCode.Core;

// The year and day of a solver are derived from its namespace
namespace Fake._2000.Day01
{
    [ProblemName("Part one fails")]
    public class Solution : ISolver
    {
        public string PartOne(string input) => throw new InvalidOperationException("broken");
        public string PartTwo(string input) => input;
    }
}

namespace Fake._2000.Day02
{
    [ProblemName("No input")]
    public class Solution : ISolver
    {
        public string PartOne(string input) => input;
        public string PartTwo(string input) => throw new NotImplementedException();
    }
}
