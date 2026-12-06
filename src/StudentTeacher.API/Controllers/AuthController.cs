using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using StudentTeacher.API.Authorization;
using StudentTeacher.API.DTOs.Requests;
using StudentTeacher.API.DTOs.Responses;
using StudentTeacher.API.Interfaces.Services;

namespace StudentTeacher.API.Controllers;

[ApiController, Route("api/auth")]
public sealed class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("register"), AllowAnonymous, EnableRateLimiting("account")]
    public async Task<ActionResult<Profile>> Register(RegisterRequest request, CancellationToken ct)
        => StatusCode(201, await auth.RegisterAsync(request, ct));

    [HttpPost("login"), AllowAnonymous, EnableRateLimiting("account")]
    public Task<Session> Login(LoginRequest request, CancellationToken ct) => auth.LoginAsync(request, ct);

    [HttpGet("me"), Authorize(Policy = Policies.Reader)]
    public Task<Profile> Me(CancellationToken ct) => auth.ProfileAsync(User.UserId(), ct);
}