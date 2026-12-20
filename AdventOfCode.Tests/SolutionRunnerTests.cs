using AdventOfCode.Core;

namespace AdventOfCode.Tests;

[TestClass]
public class SolutionRunnerTests
{
    private readonly SolutionRunner _runner = new(typeof(SolutionRunnerTests).Assembly);

    [ClassInitialize]
    public static void CreateInput(TestContext _)
    {
        var directory = Path.Combine(AppContext.BaseDirectory, "2000", "Day01");
        Directory.CreateDirectory(directory);
        File.WriteAllText(Path.Combine(directory, "input.txt"), "answer");
    }

    [TestMethod]
    public void PartTwoRunsWhenPartOneFails()
    {
        List<PartResult> completed = [];
        var result = _runner.RunDay(2000, 1, onPartCompleted: completed.Add);

        Assert.AreEqual(PartStatus.Failed, result.Parts[0].Status);
        Assert.AreEqual(PartStatus.Solved, result.Parts[1].Status);
        Assert.AreEqual("answer", result.Parts[1].Output);
        Assert.IsTrue(result.HasFailed);
        CollectionAssert.AreEqual(result.Parts, completed);
    }

    [TestMethod]
    public void MissingInputDoesNotStopTheYear()
    {
        var results = _runner.RunYear(2000).ToList();

        Assert.AreEqual(2, results.Count);
        Assert.IsNull(results[0].Error);
        Assert.IsNotNull(results[1].Error);
    }

    [TestMethod]
    public void UnknownDayThrows()
    {
        Assert.ThrowsException<InvalidOperationException>(() => _runner.RunDay(2000, 25));
    }
}
