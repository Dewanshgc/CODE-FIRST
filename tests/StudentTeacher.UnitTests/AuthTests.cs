using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using StudentTeacher.API.DTOs.Requests;
using StudentTeacher.API.Entities;
using StudentTeacher.API.Enums;
using StudentTeacher.API.Exceptions;
using StudentTeacher.API.Interfaces.Repositories;
using StudentTeacher.API.Interfaces.Services;
using StudentTeacher.API.Services;

namespace StudentTeacher.UnitTests;

public sealed class AuthTests
{
    private const string Password = "unit-test-password";
    private readonly Mock<IUserRepository> users = new();
    private readonly Mock<IJwtTokenService> tokens = new();
    private readonly PasswordHasher<User> hasher = new();

    private static RegisterRequest Request(Role role = Role.Student)
        => new("Test User", new DateOnly(2000, 1, 1), role, "Test@example.test", Password, Password);

    private AuthService Service() => new(users.Object, hasher, tokens.Object, new ConfigurationBuilder().Build(),
        TimeProvider.System, NullLogger<AuthService>.Instance);

    [Fact]
    public async Task Register_ValidRequest_CreatesUser()
    {
        User? stored = null;
        users.Setup(repo => repo.AddAsync(It.IsAny<User>(), default)).Callback<User, CancellationToken>((user, _) => stored = user)
            .Returns(Task.CompletedTask);
        var profile = await Service().RegisterAsync(Request(), default);
        Assert.Equal(Role.Student, profile.Role);
        Assert.NotNull(stored);
        Assert.Equal("TEST@EXAMPLE.TEST", stored.NormalizedEmail);
        Assert.NotEqual(Password, stored.PasswordHash);
        Assert.Equal(PasswordVerificationResult.Success, hasher.VerifyHashedPassword(stored, stored.PasswordHash, Password));
        users.Verify(repo => repo.AddAsync(It.IsAny<User>(), default), Times.Once);
    }

    [Fact]
    public async Task Register_DuplicateEmail_RejectsRegistration()
    {
        users.Setup(repo => repo.FindByEmailAsync("TEST@EXAMPLE.TEST", default)).ReturnsAsync(new User());
        Assert.Equal(409, (await Assert.ThrowsAsync<ApiException>(() => Service().RegisterAsync(Request(), default))).Status);
        users.Verify(repo => repo.AddAsync(It.IsAny<User>(), default), Times.Never);
    }

    [Fact]
    public async Task Register_InvalidRole_RejectsRegistration()
    {
        Assert.Equal(400, (await Assert.ThrowsAsync<ApiException>(() => Service().RegisterAsync(Request((Role)42), default))).Status);
        users.Verify(repo => repo.AddAsync(It.IsAny<User>(), default), Times.Never);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsJwt()
    {
        var user = SetupAccount();
        tokens.Setup(service => service.Issue(user)).Returns(("unit-test-token", DateTime.UtcNow.AddMinutes(3)));
        var session = await Service().LoginAsync(new LoginRequest("test@example.test", Password), default);
        Assert.Equal("unit-test-token", session.AccessToken);
        tokens.Verify(service => service.Issue(user), Times.Once);
    }

    [Fact]
    public async Task Login_InvalidPassword_RejectsAuthentication()
    {
        SetupAccount();
        Assert.Equal(401, (await Assert.ThrowsAsync<ApiException>(() =>
            Service().LoginAsync(new LoginRequest("test@example.test", "incorrect"), default))).Status);
        tokens.Verify(service => service.Issue(It.IsAny<User>()), Times.Never);
    }

    private User SetupAccount()
    {
        var user = new User { UserId = 12, Email = "test@example.test" };
        user.PasswordHash = hasher.HashPassword(user, Password);
        users.Setup(repo => repo.FindByEmailAsync("TEST@EXAMPLE.TEST", default)).ReturnsAsync(user);
        return user;
    }
}