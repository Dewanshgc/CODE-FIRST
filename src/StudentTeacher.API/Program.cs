using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using StudentTeacher.API.Authentication;
using StudentTeacher.API.Authorization;
using StudentTeacher.API.Data;
using StudentTeacher.API.Entities;
using StudentTeacher.API.Interfaces.Repositories;
using StudentTeacher.API.Interfaces.Services;
using StudentTeacher.API.Middleware;
using StudentTeacher.API.Repositories;
using StudentTeacher.API.Services;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var config = builder.Configuration;
services.AddDbContext<SchoolDbContext>(options => options.UseSqlServer(config.GetConnectionString("DefaultConnection")));
services.AddSingleton(TimeProvider.System);
services.AddScoped<IUserRepository, UserRepository>();
services.AddScoped<IAcademicRecordRepository, AcademicRecordRepository>();
services.AddScoped<IAuthService, AuthService>();
services.AddScoped<IAcademicRecordService, AcademicRecordService>();
services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
services.AddScoped<IJwtTokenService, JwtTokenService>();
services.AddSingleton(_ =>
{
    var key = Convert.FromBase64String(config["Jwt:SigningKey"] ?? "");
    var minutes = config.GetValue<int>("Jwt:Minutes");
    if (key.Length < 32 || minutes is < 1 or > 60)
        throw new InvalidOperationException("Configure a base64 JWT signing key of at least 32 bytes and a lifetime from 1 to 60 minutes.");
    return new JwtSettings(config["Jwt:Issuer"]!, config["Jwt:Audience"]!, new SymmetricSecurityKey(key), minutes);
});
services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme).Configure<JwtSettings>((options, settings) =>
{
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, ValidIssuer = settings.Issuer,
        ValidateAudience = true, ValidAudience = settings.Audience,
        ValidateIssuerSigningKey = true, IssuerSigningKey = settings.Key,
        ValidateLifetime = true, ClockSkew = TimeSpan.Zero,
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256], RoleClaimType = "role", NameClaimType = "sub"
    };
    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async context =>
        {
            var repository = context.HttpContext.RequestServices.GetRequiredService<IUserRepository>();
            if (!int.TryParse(context.Principal?.FindFirst("sub")?.Value, out var id))
            {
                context.Fail("Invalid account identifier.");
                return;
            }
            var user = await repository.FindAsync(id, context.HttpContext.RequestAborted);
            if (user is null || !user.IsActive || user.Role.ToString() != context.Principal?.FindFirst("role")?.Value)
                context.Fail("Account is unavailable.");
        }
    };
});
services.AddAuthorization(options =>
{
    options.AddPolicy(Policies.Reader, policy => policy.RequireRole("Student", "Teacher"));
    options.AddPolicy(Policies.Teacher, policy => policy.RequireRole("Teacher"));
});
services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
services.AddProblemDetails();
services.AddExceptionHandler<ApiExceptionHandler>();
services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(config.GetSection("Cors:Origins").Get<string[]>() ?? []).AllowAnyHeader().AllowAnyMethod()));
services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;
    options.AddPolicy("account", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 20, Window = TimeSpan.FromMinutes(1) }));
});
services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Student Teacher Management API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme { Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT" });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }] = []
    });
});

var app = builder.Build();
_ = app.Services.GetRequiredService<JwtSettings>();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseHttpsRedirection();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseStaticFiles();
app.UseRouting();
app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapFallback("/api/{**path}", () => Results.Problem(statusCode: 404, title: "API endpoint not found"));
app.MapFallbackToFile("index.html");
app.Run();

public partial class Program;
