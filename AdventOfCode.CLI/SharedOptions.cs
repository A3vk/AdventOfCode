using System.CommandLine;

namespace AdventOfCode.CLI;

public static class SharedOptions
{
    public static readonly Option<int?> YearOption = new("--year", "AoC year");
    public static readonly Option<int?> DayOption = new("--day", "AoC day");
    public static readonly Option<string?> OutputOption = new(["--output", "-o"], "The directory containing the year folders, defaults to the AdventOfCode project of this repository.");
    public static readonly Option<string?> SessionCookieOption = new("--session-cookie", $"The session cookie from the AoC website, defaults to the {SessionVariable} environment variable.");

    private const string SessionVariable = "AOC_SESSION";
    private const string SolutionFile = "AdventOfCode.slnx";

    public static string? ResolveSessionCookie(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) value = Environment.GetEnvironmentVariable(SessionVariable);
        if (!string.IsNullOrWhiteSpace(value)) return value.Trim();

        ConsoleWriter.Error($"Session cookie was not specified. Set the {SessionVariable} environment variable or use --session-cookie.");
        return null;
    }

    public static string? ResolveOutput(string? value)
    {
        if (!string.IsNullOrWhiteSpace(value)) return value;

        foreach (var start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            for (var directory = new DirectoryInfo(start); directory is not null; directory = directory.Parent)
            {
                if (File.Exists(Path.Combine(directory.FullName, SolutionFile)))
                {
                    return Path.Combine(directory.FullName, "AdventOfCode");
                }
            }
        }

        ConsoleWriter.Error($"Could not find {SolutionFile}. Run this inside the repository or use --output.");
        return null;
    }
}
