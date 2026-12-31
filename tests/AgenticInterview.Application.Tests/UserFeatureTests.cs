using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.Exceptions;
using AgenticInterview.Application.Features.Users;
using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.Interfaces;
using Microsoft.Extensions.Time.Testing;

namespace AgenticInterview.Application.Tests;

public sealed class UserFeatureTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly FakeTimeProvider _clock = new(TestData.Now);

    public UserFeatureTests() => _hasher.Setup(hasher => hasher.Hash("password1")).Returns("hashed");

    [Theory]
    [InlineData("  Countess ", "Countess")]
    [InlineData("", "ada")]
    [InlineData(null, "ada")]
    public async Task Registering_normalizes_the_input_and_hashes_the_password(string? displayName, string expectedName)
    {
        AppUser? added = null;
        _users.Setup(users => users.Add(It.IsAny<AppUser>())).Callback<AppUser>(user => added = user);

        var result = await RegisterAsync(new RegisterUserCommand(" Ada@Example.com ", "password1", displayName));

        Assert.Equal("ada@example.com", added!.Email);
        Assert.Equal("hashed", added.PasswordHash);
        Assert.Equal(expectedName, result.DisplayName);
        Assert.Equal(3, result.RemainingInterviewsToday);
        Assert.True(result.ShowAds);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()));
    }

    [Fact]
    public async Task An_email_can_only_be_registered_once()
    {
        _users.Setup(users => users.FindByEmailAsync("ada@example.com", It.IsAny<CancellationToken>())).ReturnsAsync(TestData.User());

        await Assert.ThrowsAsync<ConflictException>(() => RegisterAsync(new RegisterUserCommand("ada@example.com", "password1", null)));
    }

    [Theory]
    [InlineData("not-an-email", "password1", false)]
    [InlineData("ada@example.com", "short", false)]
    [InlineData("ada@example.com", "password1", true)]
    public void Registration_input_is_validated(string email, string password, bool isValid) =>
        Assert.Equal(isValid, new RegisterUserValidator().Validate(new RegisterUserCommand(email, password, null)).IsValid);

    [Fact]
    public void Passwords_beyond_the_bcrypt_limit_are_rejected() =>
        Assert.False(new RegisterUserValidator().Validate(new RegisterUserCommand("ada@example.com", new string('x', 73), null)).IsValid);

    [Theory]
    [InlineData("", "password1", false)]
    [InlineData("ada@example.com", "", false)]
    [InlineData("ada@example.com", "password1", true)]
    public void Login_input_is_validated(string email, string password, bool isValid) =>
        Assert.Equal(isValid, new LoginValidator().Validate(new LoginCommand(email, password)).IsValid);

    [Fact]
    public async Task The_right_password_signs_in()
    {
        var user = TestData.User();
        user.UpgradeToPro(TestData.Now.AddDays(1));
        _users.Setup(users => users.FindByEmailAsync("ada@example.com", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _hasher.Setup(hasher => hasher.Verify("password1", "hash")).Returns(true);

        var result = await LoginAsync("ADA@example.com");

        Assert.Equal(user.Id, result.Id);
        Assert.Equal(SubscriptionTier.Pro, result.Tier);
        Assert.False(result.ShowAds);
        Assert.Null(result.RemainingInterviewsToday);
    }

    [Fact]
    public async Task Unknown_accounts_and_wrong_passwords_look_the_same()
    {
        var unknown = await Assert.ThrowsAsync<InvalidCredentialsException>(() => LoginAsync("nobody@example.com"));

        _users.Setup(users => users.FindByEmailAsync("ada@example.com", It.IsAny<CancellationToken>())).ReturnsAsync(TestData.User());
        var wrongPassword = await Assert.ThrowsAsync<InvalidCredentialsException>(() => LoginAsync("ada@example.com"));

        Assert.Equal(unknown.Message, wrongPassword.Message);
        _hasher.Verify(hasher => hasher.Verify("password1", null), Times.Once, "the hash must be computed for unknown accounts too");
    }

    [Fact]
    public async Task The_current_user_is_null_once_the_account_is_gone()
    {
        var user = TestData.User();
        _users.Setup(users => users.GetByIdAsync(user.Id, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        var handler = new GetCurrentUserHandler(_users.Object, _clock);

        Assert.Equal(user.Email, (await handler.Handle(new GetCurrentUserQuery(user.Id), default))!.Email);
        Assert.Null(await handler.Handle(new GetCurrentUserQuery(Guid.NewGuid()), default));
    }

    private Task<DataTransferObjects.UserDto> RegisterAsync(RegisterUserCommand command) =>
        new RegisterUserHandler(_users.Object, _unitOfWork.Object, _hasher.Object, _clock).Handle(command, default);

    private Task<DataTransferObjects.UserDto> LoginAsync(string email) =>
        new LoginHandler(_users.Object, _hasher.Object, _clock).Handle(new LoginCommand(email, "password1"), default);
}
