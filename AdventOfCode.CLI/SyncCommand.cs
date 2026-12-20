using System.CommandLine;

namespace AdventOfCode.CLI;

public class SyncCommand : Command
{
    private static readonly TimeSpan RequestDelay = TimeSpan.FromSeconds(1);

    public SyncCommand() : base("sync", "Downloads the missing inputs, descriptions and samples of all days that have a solution. Existing files are not changed.")
    {
        AddOption(SharedOptions.YearOption);
        AddOption(SharedOptions.OutputOption);
        AddOption(SharedOptions.SessionCookieOption);

        this.SetHandler(async context =>
        {
            context.ExitCode = await ExecuteCommand(
                context.ParseResult.GetValueForOption(SharedOptions.YearOption),
                context.ParseResult.GetValueForOption(SharedOptions.OutputOption),
                context.ParseResult.GetValueForOption(SharedOptions.SessionCookieOption));
        });
    }

    private static async Task<int> ExecuteCommand(int? year, string? output, string? sessionCookie)
    {
        var directory = SharedOptions.ResolveOutput(output);
        if (directory is null) return 1;

        if (!Directory.Exists(directory))
        {
            ConsoleWriter.Error($"Directory {directory} does not exist.");
            return 1;
        }

        var folders = DayFolder.FindAll(directory).Where(x => year is null || x.Year == year).ToList();
        var incomplete = folders.Where(x => !x.HasInput || !x.HasReadme || !x.HasSample).ToList();

        if (incomplete.Count == 0)
        {
            Console.WriteLine($"Nothing to download, all {folders.Count} days are complete.");
        }
        else
        {
            var session = SharedOptions.ResolveSessionCookie(sessionCookie);
            if (session is null) return 1;

            try
            {
                using var client = new AocClient(session);
                foreach (var folder in incomplete)
                {
                    Console.WriteLine($"Downloading {folder.Year}-{folder.Day}");
                    if (!folder.HasInput)
                    {
                        folder.WriteInput(await client.GetInputAsync(folder.Year, folder.Day));
                        await Task.Delay(RequestDelay);
                    }

                    if (!folder.HasReadme || !folder.HasSample)
                    {
                        var puzzle = await client.GetPuzzleAsync(folder.Year, folder.Day);
                        if (!folder.HasReadme) folder.WriteReadme(puzzle.Description);
                        if (folder.TryWriteSample(puzzle.Sample))
                        {
                            Console.WriteLine("Filled sample.txt with the first example of the puzzle, check if it is the right one.");
                        }

                        await Task.Delay(RequestDelay);
                    }
                }
            }
            catch (Exception e) when (e is HttpRequestException or TaskCanceledException or InvalidDataException or IOException)
            {
                // Stop at the first failure, the other days would most likely fail for the same reason
                ConsoleWriter.Error(e.Message);
                return 1;
            }
        }

        var withoutSample = folders.Where(x => !x.HasSample).Select(x => $"{x.Year}-{x.Day}").ToList();
        if (withoutSample.Count > 0)
        {
            ConsoleWriter.Line($"No example found in the puzzle, fill sample.txt yourself for: {string.Join(", ", withoutSample)}", ConsoleColor.Yellow);
        }

        return 0;
    }
}
