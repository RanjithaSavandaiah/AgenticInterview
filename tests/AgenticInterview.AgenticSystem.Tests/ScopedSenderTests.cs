using AgenticInterview.Application.Exceptions;
using AgenticInterview.Application.Features.Interviews;
using MediatR;

namespace AgenticInterview.AgenticSystem.Tests;

public sealed class ScopedSenderTests : IDisposable
{
    private static readonly BeginInterviewCommand Command = new(Guid.NewGuid());

    private readonly InterviewWorld _world = new();

    [Fact]
    public async Task Concurrent_updates_are_retried()
    {
        _world.Sender
            .SetupSequence(sender => sender.Send(It.IsAny<IRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ConflictException("Someone was faster."))
            .Returns(Task.CompletedTask);

        await _world.ScopedSender.SendAsync(Command, default);

        VerifySent(Times.Exactly(2));
    }

    [Fact]
    public async Task Retrying_stops_after_three_attempts()
    {
        _world.Sender
            .Setup(sender => sender.Send(It.IsAny<IRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ConflictException("Someone was faster."));

        await Assert.ThrowsAsync<ConflictException>(() => _world.ScopedSender.SendAsync(Command, default));

        VerifySent(Times.Exactly(3));
    }

    public void Dispose() => _world.Dispose();

    private void VerifySent(Times times) =>
        _world.Sender.Verify(sender => sender.Send(It.IsAny<IRequest>(), It.IsAny<CancellationToken>()), times);
}
