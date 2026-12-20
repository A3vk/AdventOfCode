namespace AdventOfCode.Core;

public class SolverResult(ISolver solver)
{
    public Type SolverType { get; } = solver.GetType();
    public List<PartResult> Parts { get; } = [];

    /// <summary>Set when the solver could not be started, e.g. because the input file is missing.</summary>
    public string? Error { get; set; }

    public bool HasFailed => Error is not null || Parts.Any(part => part.Status == PartStatus.Failed);
}
