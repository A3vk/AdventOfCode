using System.CommandLine;

namespace AdventOfCode.CLI;

public class DownloadCommand : Command
{
    public DownloadCommand() : base("download", "Downloads a day from AoC and creates it, or adds part two if the day already exists. In December the default is today.")
    {
        AddOption(SharedOptions.YearOption);
        AddOption(SharedOptions.DayOption);
        AddOption(SharedOptions.OutputOption);
        AddOption(SharedOptions.SessionCookieOption);

        this.SetHandler(async context =>
        {
            context.ExitCode = await ExecuteCommand(
                context.ParseResult.GetValueForOption(SharedOptions.YearOption),
                context.ParseResult.GetValueForOption(SharedOptions.DayOption),
                context.ParseResult.GetValueForOption(SharedOptions.OutputOption),
                context.ParseResult.GetValueForOption(SharedOptions.SessionCookieOption));
        });
    }

    private static async Task<int> ExecuteCommand(int? year, int? day, string? output, string? sessionCookie)
    {
        // Puzzles unlock at midnight UTC-5
        var today = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(-5));
        if (today.Month == 12)
        {
            year ??= today.Year;
            day ??= today.Day;
        }

        if (year is null || day is null)
        {
            ConsoleWriter.Error("Use --year and --day outside of December.");
            return 1;
        }

        var directory = SharedOptions.ResolveOutput(output);
        if (directory is null) return 1;

        var session = SharedOptions.ResolveSessionCookie(sessionCookie);
        if (session is null) return 1;

        Console.WriteLine($"Downloading files for {year}-{day}");
        try
        {
            using var client = new AocClient(session);
            var folder = new DayFolder(directory, year.Value, day.Value);

            var puzzle = await client.GetPuzzleAsync(year.Value, day.Value);
            var input = folder.HasInput ? null : await client.GetInputAsync(year.Value, day.Value);

            folder.CreateFromTemplate(puzzle.Title);
            folder.WriteReadme(puzzle.Description);
            if (input is not null) folder.WriteInput(input);

            if (folder.TryWriteSample(puzzle.Sample))
            {
                ConsoleWriter.Line("Filled sample.txt with the first example of the puzzle, check if it is the right one.", ConsoleColor.Yellow);
            }
            else if (!folder.HasSample)
            {
                ConsoleWriter.Line("No example found in the puzzle, fill sample.txt yourself.", ConsoleColor.Yellow);
            }

            return 0;
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or InvalidDataException or IOException)
        {
            ConsoleWriter.Error(e.Message);
            return 1;
        }
    }
}
