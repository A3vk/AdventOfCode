using System.CommandLine;
using System.Globalization;
using AdventOfCode.Core;

namespace AdventOfCode.CLI;

public class RunCommand : Command
{
    private readonly ISolutionRunner _runner = new SolutionRunner();

    public RunCommand() : base("run", "Run a solution. Without options the newest day is used, with only --year the whole year.")
    {
        var sampleOption = new Option<bool>("--sample", "If this flag is present, sample data will be used");

        AddOption(SharedOptions.YearOption);
        AddOption(SharedOptions.DayOption);
        AddOption(sampleOption);

        this.SetHandler(context =>
        {
            context.ExitCode = ExecuteCommand(
                context.ParseResult.GetValueForOption(SharedOptions.YearOption),
                context.ParseResult.GetValueForOption(SharedOptions.DayOption),
                context.ParseResult.GetValueForOption(sampleOption));
        });
    }

    private int ExecuteCommand(int? year, int? day, bool useSample)
    {
        var days = SelectDays(_runner.GetDays(), year, day);
        if (days.Count == 0)
        {
            ConsoleWriter.Error($"No solution found for year {year?.ToString() ?? "(newest)"}, day {day?.ToString() ?? "(any)"}.");
            return 1;
        }

        var hasFailed = false;
        foreach (var solverDay in days)
        {
            ConsoleWriter.Line($"---    Year {solverDay.Year} Day {solverDay.Day}: {solverDay.Name}{(useSample ? " [SAMPLE]" : "")}    ---", ConsoleColor.White);

            var result = _runner.RunDay(solverDay.Year, solverDay.Day, useSample, WritePart);
            if (result.Error is not null) ConsoleWriter.Error(result.Error);

            hasFailed |= result.HasFailed;
        }

        return hasFailed ? 1 : 0;
    }

    /// <param name="days">All available days, ordered from old to new.</param>
    public static IReadOnlyList<SolverDay> SelectDays(IReadOnlyList<SolverDay> days, int? year, int? day)
    {
        if (days.Count == 0) return [];
        if (year is null && day is null) return [days[^1]];

        var selectedYear = year ?? days[^1].Year;
        return days.Where(x => x.Year == selectedYear && (day is null || x.Day == day)).ToList();
    }

    private static void WritePart(PartResult part)
    {
        var color = part.Status switch
        {
            PartStatus.Solved => ConsoleColor.Gray,
            PartStatus.NotImplemented => ConsoleColor.Yellow,
            _ => ConsoleColor.Red
        };
        var elapsed = part.Status == PartStatus.NotImplemented ? "" : $" ({FormatElapsed(part.Elapsed)})";

        ConsoleWriter.Line($"{part.Name}: {part.Output}{elapsed}", color);
    }

    private static string FormatElapsed(TimeSpan elapsed) => elapsed.TotalSeconds >= 1
        ? string.Create(CultureInfo.InvariantCulture, $"{elapsed.TotalSeconds:F2} s")
        : string.Create(CultureInfo.InvariantCulture, $"{elapsed.TotalMilliseconds:F1} ms");
}
