using AgenticInterview.AgenticSystem.Demo;
using Microsoft.Extensions.Logging.Abstractions;

namespace AgenticInterview.AgenticSystem.Tests;

public sealed class DemoInterviewTests : IDisposable
{
    private readonly InterviewWorld _world = new();
    private readonly DemoInterview _demo;

    public DemoInterviewTests() => _demo = new DemoInterview(
        _world.Resumes.Object,
        _world.Questions,
        _world.AgentRunner,
        Microsoft.Extensions.Options.Options.Create(new DemoOptions()),
        _world.Clock,
        NullLoggerFactory.Instance);

    [Fact]
    public async Task Leaving_early_ends_the_interview_and_removes_the_resume()
    {
        await foreach (var _ in _demo.RunAsync())
        {
            // The clock stands still, so the candidate would never answer the first question.
            break;
        }

        VerifyResumeRemoved();
    }

    [Fact]
    public async Task A_failure_reaches_the_visitor()
    {
        _world.Resumes
            .Setup(resumes => resumes.IndexAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new IOException("disk full"));

        await Assert.ThrowsAsync<IOException>(async () => await _demo.RunAsync().ToListAsync());

        VerifyResumeRemoved();
    }

    [Fact]
    public void The_scripted_model_does_not_stream()
    {
        using var model = new ScriptedModel(InterviewWorld.Brief, TimeSpan.Zero, _world.Clock);

        Assert.Throws<NotSupportedException>(() => model.GetStreamingResponseAsync([]));
    }

    public void Dispose() => _world.Dispose();

    private void VerifyResumeRemoved() =>
        _world.Resumes.Verify(resumes => resumes.RemoveAsync(It.IsAny<Guid>(), CancellationToken.None), Times.Once);
}
