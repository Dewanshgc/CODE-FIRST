using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Logging;
using Moq;
using StudentTeacher.API.DTOs.Requests;
using StudentTeacher.API.DTOs.Responses;
using StudentTeacher.API.Entities;
using StudentTeacher.API.Enums;
using StudentTeacher.API.Interfaces.Repositories;
using StudentTeacher.API.Interfaces.Services;

namespace StudentTeacher.IntegrationTests;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    public byte[] Key { get; } = RandomNumberGenerator.GetBytes(32);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureLogging(logging => logging.ClearProviders());
        builder.ConfigureAppConfiguration(config => config.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:SigningKey"] = Convert.ToBase64String(Key)
        }));
        builder.ConfigureServices(services =>
        {
            var users = new Mock<IUserRepository>();
            users.Setup(repo => repo.FindAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(new User { UserId = 1, Role = Role.Student });
            users.Setup(repo => repo.FindAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(new User { UserId = 2, Role = Role.Teacher });
            services.RemoveAll<IUserRepository>();
            services.AddSingleton(users.Object);
            services.RemoveAll<IAcademicRecordService>();
            services.AddScoped(_ => CreateServiceDouble());
        });
    }

    private static IAcademicRecordService CreateServiceDouble()
    {
        var service = new Mock<IAcademicRecordService>(MockBehavior.Strict);
        var record = new AcademicRecordResponse(9, "Algebra", null, "Math", RecordStatus.Draft, 2, DateTime.UtcNow, null, new byte[8]);
        service.Setup(item => item.ListAsync(It.IsAny<RecordQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RecordPage([record], 1, 10, 1, new Dictionary<string, int>()));
        service.Setup(item => item.ReadAsync(9, It.IsAny<CancellationToken>())).ReturnsAsync(record);
        service.Setup(item => item.CreateAsync(It.IsAny<RecordRequest>(), 2, It.IsAny<CancellationToken>())).ReturnsAsync(record);
        service.Setup(item => item.UpdateAsync(9, It.IsAny<RecordRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(record with { Title = "Geometry" });
        service.Setup(item => item.DeleteAsync(9, It.IsAny<byte[]>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        return service.Object;
    }
}

public sealed class AuthorizationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Records = "/api/academic-records";
    private static readonly object Input = new { title = "Geometry", subject = "Math", status = "Draft", rowVersion = new byte[8] };

    [Theory]
    [InlineData(null)]
    [InlineData("invalid")]
    [InlineData("expired")]
    public async Task Read_InvalidOrMissingAuthentication_ReturnsUnauthorized(string? mode)
    {
        using var client = Client(mode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(Records)).StatusCode);
    }

    [Fact]
    public async Task Read_Student_ReturnsRecords()
    {
        using var client = Client("Student");
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync(Records)).StatusCode);
    }

    [Theory]
    [InlineData("POST", "")]
    [InlineData("PUT", "/9")]
    [InlineData("DELETE", "/9")]
    public async Task Mutate_Student_ReturnsForbidden(string method, string suffix)
    {
        using var client = Client("Student");
        using var request = new HttpRequestMessage(new HttpMethod(method), Records + suffix) { Content = JsonContent.Create(Input) };
        Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(request)).StatusCode);
    }

    [Fact]
    public async Task Crud_Teacher_ReachesEachEndpoint()
    {
        using var client = Client("Teacher");
        var created = await client.PostAsJsonAsync(Records, Input);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync(created.Headers.Location)).StatusCode);
        var updated = await client.PutAsJsonAsync(Records + "/9", Input);
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        using var delete = new HttpRequestMessage(HttpMethod.Delete, Records + "/9");
        delete.Headers.IfMatch.Add(new EntityTagHeaderValue("\"" + Convert.ToBase64String(new byte[8]) + "\""));
        Assert.Equal(HttpStatusCode.NoContent, (await client.SendAsync(delete)).StatusCode);
    }

    private HttpClient Client(string? mode)
    {
        var client = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
        if (mode is null) return client;
        var role = mode == "Teacher" ? "Teacher" : "Student";
        var key = mode == "invalid" ? RandomNumberGenerator.GetBytes(32) : factory.Key;
        var now = DateTime.UtcNow;
        var token = new JwtSecurityToken("StudentTeacher.API", "StudentTeacher.Web",
            [new Claim("sub", role == "Teacher" ? "2" : "1"), new Claim("role", role)],
            now.AddMinutes(-10), now.AddMinutes(mode == "expired" ? -1 : 10),
            new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", new JwtSecurityTokenHandler().WriteToken(token));
        return client;
    }
}
