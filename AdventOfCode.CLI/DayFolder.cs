using System.Text.RegularExpressions;

namespace AdventOfCode.CLI;

/// <summary>The files of a single day on disk.</summary>
public partial class DayFolder(string directory, int year, int day)
{
    public int Year { get; } = year;
    public int Day { get; } = day;

    private string FolderPath { get; } = Path.Combine(directory, year.ToString(), $"Day{day:D2}");
    private string SolutionPath => Path.Combine(FolderPath, "Solution.cs");
    private string ReadmePath => Path.Combine(FolderPath, "README.md");
    private string InputPath => Path.Combine(FolderPath, "input.txt");
    private string SamplePath => Path.Combine(FolderPath, "sample.txt");

    public bool HasReadme => HasContent(ReadmePath);
    public bool HasInput => HasContent(InputPath);
    public bool HasSample => HasContent(SamplePath);

    /// <summary>Finds all days with a solution, ordered from old to new.</summary>
    public static List<DayFolder> FindAll(string directory)
    {
        return Directory.EnumerateFiles(directory, "Solution.cs", SearchOption.AllDirectories)
            .Select(path => DayPathRegex().Match(Path.GetRelativePath(directory, path).Replace('\\', '/')))
            .Where(match => match.Success)
            .Select(match => new DayFolder(directory, int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value)))
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Day)
            .ToList();
    }

    /// <summary>Creates the solution and an empty sample, existing files are never overwritten.</summary>
    public void CreateFromTemplate(string title)
    {
        Directory.CreateDirectory(FolderPath);

        if (!File.Exists(SolutionPath))
        {
            var template = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "EmptyDay", "Solution.cs"));
            File.WriteAllText(SolutionPath, template
                .Replace("<YEAR>", Year.ToString())
                .Replace("<DAY>", Day.ToString("D2"))
                .Replace("<PROBLEM_NAME>", title.Replace("\\", "\\\\").Replace("\"", "\\\"")));
        }

        if (!File.Exists(SamplePath)) File.WriteAllText(SamplePath, "");
    }

    public void WriteReadme(string description) => File.WriteAllText(ReadmePath, description);

    // Only trailing line breaks are removed, leading whitespace can be part of the puzzle
    public void WriteInput(string input) => File.WriteAllText(InputPath, input.TrimEnd('\r', '\n'));

    /// <summary>Fills the sample, unless it already has content or the puzzle has no example.</summary>
    /// <returns>Whether the sample was written.</returns>
    public bool TryWriteSample(string? sample)
    {
        if (HasSample || string.IsNullOrWhiteSpace(sample)) return false;

        File.WriteAllText(SamplePath, sample.TrimEnd('\r', '\n'));
        return true;
    }

    private static bool HasContent(string path) => File.Exists(path) && !string.IsNullOrWhiteSpace(File.ReadAllText(path));

    [GeneratedRegex(@"^(\d{4})/Day(\d{2})/Solution\.cs$")]
    private static partial Regex DayPathRegex();
}
