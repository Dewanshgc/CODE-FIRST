using Microsoft.AspNetCore.Identity;
using StudentTeacher.API.DTOs.Requests;
using StudentTeacher.API.DTOs.Responses;
using StudentTeacher.API.Entities;
using StudentTeacher.API.Enums;
using StudentTeacher.API.Exceptions;
using StudentTeacher.API.Interfaces.Repositories;
using StudentTeacher.API.Interfaces.Services;

namespace StudentTeacher.API.Services;

public sealed class AuthService(IUserRepository users, IPasswordHasher<User> hasher, IJwtTokenService tokens,
    IConfiguration configuration, TimeProvider clock, ILogger<AuthService> logger) : IAuthService
{
    public async Task<Profile> RegisterAsync(RegisterRequest request, CancellationToken ct)
    {
        if (request.Designation is not { } role || !Enum.IsDefined(role))
            throw new ApiException(400, "Choose a valid designation.");
        if (role == Role.Teacher && !configuration.GetValue<bool>("Registration:AllowTeachers"))
            throw new ApiException(403, "Teacher self-registration is disabled.");
        if (request.DateOfBirth is not { } birth || birth < new DateOnly(1900, 1, 1)
            || birth > DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime))
            throw new ApiException(400, "Enter a valid date of birth.");
        var email = request.Email.Trim();
        var normalized = email.ToUpperInvariant();
        if (await users.FindByEmailAsync(normalized, ct) is not null)
            throw new ApiException(409, "An account already uses that email address.");
        var user = new User
        {
            Name = request.Name.Trim(), DateOfBirth = birth, Email = email, NormalizedEmail = normalized,
            Role = role, CreatedAtUtc = clock.GetUtcNow().UtcDateTime
        };
        user.PasswordHash = hasher.HashPassword(user, request.Password);
        await users.AddAsync(user, ct);
        logger.LogInformation("Registered user {UserId} as {Role}", user.UserId, role);
        return ToProfile(user);
    }

    public async Task<Session> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var user = await users.FindByEmailAsync(request.Email.Trim().ToUpperInvariant(), ct);
        if (user is null || !user.IsActive ||
            hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            throw new ApiException(401, "Invalid email or password.");
        var (token, expires) = tokens.Issue(user);
        return new Session(token, expires, ToProfile(user));
    }

    public async Task<Profile> ProfileAsync(int id, CancellationToken ct)
    {
        var user = await users.FindAsync(id, ct);
        if (user is null || !user.IsActive)
            throw new ApiException(401, "This account is unavailable.");
        return ToProfile(user);
    }

    private static Profile ToProfile(User user) => new(user.UserId, user.Name, user.DateOfBirth, user.Email, user.Role);
}