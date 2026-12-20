using System.Text;
using System.Text.RegularExpressions;
using HtmlAgilityPack;

namespace AdventOfCode.CLI;

/// <param name="Sample">The first code block of the description, which is usually but not always the sample input.</param>
public record Puzzle(string Title, string Description, string? Sample);

public sealed partial class AocClient : IDisposable
{
    // AoC asks automated tools to identify themselves
    private const string UserAgent = "github.com/A3vk/AdventOfCode";

    private readonly HttpClient _httpClient;

    public AocClient(string sessionCookie)
    {
        // Redirects are not followed, so the session cookie is never sent to another site
        _httpClient = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false })
        {
            BaseAddress = new Uri("https://adventofcode.com/")
        };
        _httpClient.DefaultRequestHeaders.Add("Cookie", $"session={sessionCookie}");
        _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", UserAgent);
    }

    public async Task<Puzzle> GetPuzzleAsync(int year, int day) => ParsePuzzle(await GetAsync($"{year}/day/{day}"));

    public Task<string> GetInputAsync(int year, int day) => GetAsync($"{year}/day/{day}/input");

    public static Puzzle ParsePuzzle(string html)
    {
        var document = new HtmlDocument();
        document.LoadHtml(html);

        var parts = document.DocumentNode.SelectNodes("//*[@class=\"day-desc\"]");
        if (parts is null || parts.Count == 0) throw new InvalidDataException("The page does not contain a puzzle description.");

        var description = new StringBuilder();
        var markdownConverter = new ReverseMarkdown.Converter();
        foreach (var part in parts)
        {
            description.AppendLine(markdownConverter.Convert(part.InnerHtml));
        }

        var heading = HtmlEntity.DeEntitize(document.DocumentNode.SelectSingleNode("//h2")?.InnerText ?? "");
        var sample = HtmlEntity.DeEntitize(parts[0].SelectSingleNode(".//pre")?.InnerText);
        return new Puzzle(TitleRegex().Match(heading).Groups[1].Value, description.ToString(), sample);
    }

    public void Dispose() => _httpClient.Dispose();

    private async Task<string> GetAsync(string path)
    {
        using var response = await _httpClient.GetAsync(path);
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"Failed to get {path} ({(int)response.StatusCode}). Is the day unlocked and the session cookie still valid?");
        }

        return await response.Content.ReadAsStringAsync();
    }

    [GeneratedRegex(@"--- Day \d+: (.*) ---")]
    private static partial Regex TitleRegex();
}
