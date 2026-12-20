using System.Collections.Immutable;
using System.Diagnostics;
using System.Reflection;
using AdventOfCode.Core;

namespace AdventOfCode;

public class SolutionRunner : ISolutionRunner
{
    private readonly ImmutableList<Type> _solverTypes;

    /// <param name="solverAssembly">The assembly containing the solvers, defaults to this assembly.</param>
    public SolutionRunner(Assembly? solverAssembly = null)
    {
        _solverTypes = (solverAssembly ?? typeof(SolutionRunner).Assembly)
            .GetTypes()
            .Where(t => t.IsClass &&
                        typeof(ISolver).IsAssignableFrom(t) &&
                        t.GetCustomAttributes<ProblemNameAttribute>()
                            .Any())
            .OrderBy(t => t.Year())
            .ThenBy(t => t.Day())
            .ToImmutableList();
    }

    public IReadOnlyList<SolverDay> GetDays() =>
        _solverTypes.Select(t => new SolverDay(t.Year(), t.Day(), t.GetName())).ToList();

    public IEnumerable<SolverResult> Run()
    {
        return _solverTypes.Select(t => ExecuteSolver(t.Activate())).ToList();
    }

    public IEnumerable<SolverResult> RunYear(int year)
    {
        return _solverTypes.Where(t => t.Year() == year).Select(t => ExecuteSolver(t.Activate())).ToList();
    }

    public SolverResult RunDay(int year, int day, bool useSample = false, Action<PartResult>? onPartCompleted = null)
    {
        var solver = _solverTypes.FirstOrDefault(t => t.Year() == year && t.Day() == day)?.Activate();
        if (solver == null) throw new InvalidOperationException($"Solver not found for {year} day {day}");

        return ExecuteSolver(solver, useSample, onPartCompleted);
    }

    private static SolverResult ExecuteSolver(ISolver solver, bool useSample = false, Action<PartResult>? onPartCompleted = null)
    {
        var result = new SolverResult(solver);

        string input;
        try
        {
            input = useSample ? solver.GetSampleInput() : solver.GetInput();
        }
        catch (IOException e)
        {
            result.Error = $"Could not read the {(useSample ? "sample" : "input")} file: {e.Message}";
            return result;
        }

        AddPart("Part one", () => solver.PartOne(input));
        AddPart("Part two", () => solver.PartTwo(input));

        return result;

        void AddPart(string partName, Func<string> solvePart)
        {
            var part = ExecutePart(partName, solvePart);
            result.Parts.Add(part);
            onPartCompleted?.Invoke(part);
        }
    }

    private static PartResult ExecutePart(string partName, Func<string> solvePart)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var answer = solvePart();
            return new PartResult(partName, PartStatus.Solved, answer, stopwatch.Elapsed);
        }
        catch (NotImplementedException)
        {
            return new PartResult(partName, PartStatus.NotImplemented, "Not implemented yet", stopwatch.Elapsed);
        }
        catch (Exception e)
        {
            return new PartResult(partName, PartStatus.Failed, $"Unknown exception occurred: {e}", stopwatch.Elapsed);
        }
    }
}
