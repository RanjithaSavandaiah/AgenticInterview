using AgenticInterview.Application.Abstractions;
using AgenticInterview.Infrastructure.ArtificialIntelligence;
using Microsoft.Extensions.DependencyInjection;

namespace AgenticInterview.Infrastructure.Tests;

/// <summary>Runs against the real sqlite-vec extension.</summary>
public sealed class ResumeSearchTests : IAsyncLifetime
{
    private readonly Guid _ada = Guid.NewGuid();
    private readonly Guid _grace = Guid.NewGuid();
    private TestHost _host = null!;

    private IResumeSearch Search => _host.Services.GetRequiredService<IResumeSearch>();

    public async ValueTask InitializeAsync() => _host = await TestHost.StartAsync();

    [Fact]
    public async Task The_best_passage_comes_first()
    {
        await Search.IndexAsync(_ada, $"{Filler('a')}\nBuilt a compiler for COBOL programs\n{Filler('b')}\n{Filler('c')}");

        Assert.Contains("compiler", (await Search.SearchAsync(_ada, "compiler for COBOL"))[0]);
    }

    [Fact]
    public async Task Candidates_never_see_passages_of_others()
    {
        await Search.IndexAsync(_ada, "Ada wrote the analytical engine notes");
        await Search.IndexAsync(_grace, "Grace built a compiler");

        Assert.Equal(["Ada wrote the analytical engine notes"], await Search.SearchAsync(_ada, "Grace built a compiler"));
    }

    [Fact]
    public async Task Removing_a_resume_leaves_the_others()
    {
        await Search.IndexAsync(_ada, "Ada's resume");
        await Search.IndexAsync(_grace, "Grace's resume");

        await Search.RemoveAsync(_ada);
        await Search.RemoveAsync(_ada);

        Assert.Empty(await Search.SearchAsync(_ada, "resume"));
        Assert.Single(await Search.SearchAsync(_grace, "resume"));
    }

    [Fact]
    public void Lines_are_grouped_and_long_lines_are_split()
    {
        Assert.Equal(["Skills\nC#, SQL"], ResumeSearch.Split("Skills\r\n\r\n  C#, SQL  "));
        Assert.Equal([400, 400, 100], ResumeSearch.Split(new string('x', 900)).Select(chunk => chunk.Length));
        Assert.Empty(ResumeSearch.Split(" \n "));
    }

    public ValueTask DisposeAsync() => _host.DisposeAsync();

    private static string Filler(char character) => string.Join(' ', Enumerable.Repeat(new string(character, 9), 38));
}
