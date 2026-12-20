using AdventOfCode.CLI;
using AdventOfCode.Core;

namespace AdventOfCode.Tests;

[TestClass]
public class CliTests
{
    private readonly string _directory = Directory.CreateTempSubdirectory("aoc-tests-").FullName;

    [TestCleanup]
    public void Cleanup() => Directory.Delete(_directory, recursive: true);

    [TestMethod]
    public void SelectDaysUsesNewestDayByDefault()
    {
        SolverDay[] days = [new(2023, 1, "a"), new(2023, 2, "b"), new(2024, 1, "c"), new(2024, 2, "d")];

        CollectionAssert.AreEqual(new[] { days[3] }, RunCommand.SelectDays(days, null, null).ToList());
        CollectionAssert.AreEqual(new[] { days[0], days[1] }, RunCommand.SelectDays(days, 2023, null).ToList());
        CollectionAssert.AreEqual(new[] { days[2] }, RunCommand.SelectDays(days, null, 1).ToList());
        Assert.AreEqual(0, RunCommand.SelectDays(days, 2022, null).Count);
    }

    [TestMethod]
    public void ParsePuzzleReadsTitleAndAllParts()
    {
        var puzzle = AocClient.ParsePuzzle(
            "<article class=\"day-desc\"><h2>--- Day 3: Rock &amp; Roll: Live ---</h2><p>First</p></article>" +
            "<article class=\"day-desc\"><h2>--- Part Two ---</h2><p>Second</p></article>");

        Assert.AreEqual("Rock & Roll: Live", puzzle.Title);
        StringAssert.Contains(puzzle.Description, "First");
        StringAssert.Contains(puzzle.Description, "Second");
    }

    [TestMethod]
    public void TemplateNeverOverwritesExistingWork()
    {
        var folder = new DayFolder(_directory, 2000, 5);
        folder.CreateFromTemplate("Some \"Title\"");

        var solutionPath = Path.Combine(_directory, "2000", "Day05", "Solution.cs");
        var solution = File.ReadAllText(solutionPath);
        StringAssert.Contains(solution, "namespace AdventOfCode._2000.Day05;");
        StringAssert.Contains(solution, "[ProblemName(\"Some \\\"Title\\\"\")]");

        File.WriteAllText(solutionPath, "my work");
        folder.CreateFromTemplate("Other");
        Assert.AreEqual("my work", File.ReadAllText(solutionPath));
    }

    [TestMethod]
    public void FindAllReportsWhatIsMissing()
    {
        new DayFolder(_directory, 2001, 1).CreateFromTemplate("Second");
        var complete = new DayFolder(_directory, 2000, 12);
        complete.CreateFromTemplate("First");
        complete.WriteReadme("text");
        complete.WriteInput("  indented\n");

        var folders = DayFolder.FindAll(_directory);

        Assert.AreEqual(2, folders.Count);
        Assert.AreEqual((2000, 12), (folders[0].Year, folders[0].Day));
        Assert.IsTrue(folders[0].HasInput && folders[0].HasReadme);
        Assert.IsFalse(folders[1].HasInput || folders[1].HasReadme || folders[1].HasSample);
        Assert.AreEqual("  indented", File.ReadAllText(Path.Combine(_directory, "2000", "Day12", "input.txt")));
    }

    [TestMethod]
    public void ParsePuzzleUsesFirstCodeBlockAsSample()
    {
        var puzzle = AocClient.ParsePuzzle(
            "<article class=\"day-desc\"><h2>--- Day 1: A ---</h2><p>Use <code>7</code>:</p>" +
            "<pre><code>  1 &gt; <em>2</em>\n3\n</code></pre><pre><code>other</code></pre></article>");

        Assert.AreEqual("  1 > 2\n3\n", puzzle.Sample);
        Assert.IsTrue(string.IsNullOrEmpty(AocClient.ParsePuzzle("<article class=\"day-desc\"><p>Text</p></article>").Sample));
    }

    [TestMethod]
    public void SampleIsOnlyWrittenWhenEmpty()
    {
        var folder = new DayFolder(_directory, 2000, 5);
        folder.CreateFromTemplate("Title");

        Assert.IsFalse(folder.TryWriteSample(null));
        Assert.IsTrue(folder.TryWriteSample("  1\n2\n"));
        Assert.IsFalse(folder.TryWriteSample("other"));
        Assert.AreEqual("  1\n2", File.ReadAllText(Path.Combine(_directory, "2000", "Day05", "sample.txt")));
    }
}
