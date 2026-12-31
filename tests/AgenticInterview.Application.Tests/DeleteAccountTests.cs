using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.Exceptions;
using AgenticInterview.Application.Features.Users;
using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.Interfaces;
using Microsoft.Extensions.Time.Testing;

namespace AgenticInterview.Application.Tests;

public sealed class DeleteAccountTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IInterviewRepository> _interviews = new();
    private readonly Mock<IPasswordHasher> _passwords = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly AppUser _user = TestData.User();
    private readonly InterviewSession _running;

    public DeleteAccountTests()
    {
        _running = TestData.Interview(_user).Session;
        _users.Setup(users => users.GetByIdAsync(_user.Id, It.IsAny<CancellationToken>())).ReturnsAsync(_user);
        _interviews.Setup(interviews => interviews.ListByUserAsync(_user.Id, It.IsAny<CancellationToken>())).ReturnsAsync([_running]);
        _passwords.Setup(passwords => passwords.Verify("secret", "hash")).Returns(true);
    }

    [Fact]
    public async Task Everything_is_deleted_and_running_interviews_stop()
    {
        await DeleteAsync("secret");

        Assert.Equal(InterviewSessionStatus.Terminated, _running.Status);
        _interviews.Verify(interviews => interviews.RemoveAsync(new[] { _running }, It.IsAny<CancellationToken>()));
        _users.Verify(users => users.Remove(_user));
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task The_password_is_required()
    {
        await Assert.ThrowsAsync<InvalidCredentialsException>(() => DeleteAsync("wrong"));

        _unitOfWork.VerifyNoOtherCalls();
        Assert.False(new DeleteAccountValidator().Validate(new DeleteAccountCommand(_user.Id, "")).IsValid);
    }

    private Task DeleteAsync(string password) =>
        new DeleteAccountHandler(_users.Object, _interviews.Object, _passwords.Object, _unitOfWork.Object, new FakeTimeProvider(TestData.Now))
            .Handle(new DeleteAccountCommand(_user.Id, password), default);
}
