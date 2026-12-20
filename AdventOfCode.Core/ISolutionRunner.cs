namespace AdventOfCode.Core;

public interface ISolutionRunner
{
    /// <summary>All available days, ordered from old to new.</summary>
    public IReadOnlyList<SolverDay> GetDays();

    public IEnumerable<SolverResult> Run();
    public IEnumerable<SolverResult> RunYear(int year);

    /// <param name="onPartCompleted">Called as soon as a part is done, so slow days can show part one early.</param>
    public SolverResult RunDay(int year, int day, bool useSample = false, Action<PartResult>? onPartCompleted = null);
}
