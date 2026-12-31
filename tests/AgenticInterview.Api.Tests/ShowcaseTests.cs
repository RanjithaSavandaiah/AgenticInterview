using System.Text.Json;

namespace AgenticInterview.Api.Tests;

/// <summary>The demo page explains the application with excerpts from its source code. They must not go stale.</summary>
public sealed class ShowcaseTests
{
    private static readonly string Repository = FindRepository();

    public static TheoryData<string, string, string[]> Excerpts => [.. ReadExcerpts()];

    [Theory]
    [MemberData(nameof(Excerpts))]
    public void Every_excerpt_is_still_part_of_the_source_code(string name, string file, string[] code)
    {
        var source = Normalize(File.ReadLines(Path.Combine(Repository, file)));

        Assert.True(source.Contains(Normalize(code), StringComparison.Ordinal), $"\"{name}\" shows code that is no longer in {file}.");
    }

    private static string Normalize(IEnumerable<string> lines) => string.Join('\n', lines.Select(line => line.Trim()));

    private static IEnumerable<(string Name, string File, string[] Code)> ReadExcerpts()
    {
        var path = Path.Combine(Repository, "src", "AgenticInterview.UI", "public", "assets", "demo", "showcase.json");
        return
            from chapter in JsonElement.Parse(File.ReadAllText(path)).EnumerateArray()
            from item in chapter.GetProperty("items").EnumerateArray()
            select (
                item.GetProperty("name").GetString()!,
                item.GetProperty("file").GetString()!,
                item.GetProperty("code").EnumerateArray().Select(line => line.GetString()!).ToArray());
    }

    private static string FindRepository()
    {
        var directory = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(directory, "global.json")))
        {
            directory = Path.GetDirectoryName(directory)!;
        }

        return directory;
    }
}
