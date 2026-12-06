using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using StudentTeacher.API.Entities;
using StudentTeacher.API.Interfaces.Services;

namespace StudentTeacher.API.Authentication;

public sealed record JwtSettings(string Issuer, string Audience, SymmetricSecurityKey Key, int Minutes);

public sealed class JwtTokenService(JwtSettings settings, TimeProvider clock) : IJwtTokenService
{
    public (string Token, DateTime ExpiresAtUtc) Issue(User user)
    {
        var now = clock.GetUtcNow();
        var expires = now.AddMinutes(settings.Minutes).UtcDateTime;
        Claim[] claims =
        [
            new("sub", user.UserId.ToString(CultureInfo.InvariantCulture)),
            new("email", user.Email),
            new("role", user.Role.ToString()),
            new("jti", Guid.NewGuid().ToString()),
            new("iat", now.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture), ClaimValueTypes.Integer64)
        ];
        var token = new JwtSecurityToken(settings.Issuer, settings.Audience, claims, now.UtcDateTime, expires,
            new SigningCredentials(settings.Key, SecurityAlgorithms.HmacSha256));
        return (new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}