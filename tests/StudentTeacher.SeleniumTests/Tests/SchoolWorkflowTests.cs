using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using OpenQA.Selenium;
using StudentTeacher.SeleniumTests.Configuration;
using StudentTeacher.SeleniumTests.Fixtures;
using StudentTeacher.SeleniumTests.Pages;

namespace StudentTeacher.SeleniumTests;

public sealed class SchoolWorkflowTests
{
    [Fact]
    public void StudentCanRegisterAndSignIn() => BrowserScenario.Run(nameof(StudentCanRegisterAndSignIn), (browser, settings) =>
    {
        RegisterAndSignIn(browser, settings, "Student");
        new DashboardPage(browser).Verify("Student");
    });

    [Fact]
    public void TeacherCanRegisterAndSignIn() => BrowserScenario.Run(nameof(TeacherCanRegisterAndSignIn), (browser, settings) =>
    {
        RegisterAndSignIn(browser, settings, "Teacher");
        new DashboardPage(browser).Verify("Teacher");
        Assert.True(browser.FindElement(By.LinkText("Add record")).Displayed);
    });

    [Fact]
    public void TeacherCanCreateUpdateAndDelete() => BrowserScenario.Run(nameof(TeacherCanCreateUpdateAndDelete), (browser, settings) =>
    {
        RegisterAndSignIn(browser, settings, "Teacher");
        var records = new AcademicRecordsPage(browser);
        var form = new AcademicRecordFormPage(browser);
        var title = "Algebra " + Guid.NewGuid().ToString("N");
        records.Add();
        form.Save(title, "Mathematics");
        records.ExpectText("Record created.");
        records.FindRecord(title);
        records.Edit(title);
        form.Save(title + " revised", "Geometry");
        records.ExpectText("Record updated.");
        records.FindRecord(title + " revised");
        records.ExpectText("Geometry");
        records.Delete(title + " revised");
    });

    [Fact]
    public void StudentHasReadOnlyAccess() => BrowserScenario.Run(nameof(StudentHasReadOnlyAccess), (browser, settings) =>
    {
        RegisterAndSignIn(browser, settings, "Teacher");
        var records = new AcademicRecordsPage(browser);
        var title = "Student visibility " + Guid.NewGuid().ToString("N");
        records.Add();
        new AcademicRecordFormPage(browser).Save(title, "Mathematics");
        records.ExpectText("Record created.");
        new DashboardPage(browser).LogOut();

        var account = RegisterAndSignIn(browser, settings, "Student");
        records.FindRecord(title);
        Assert.Empty(browser.FindElements(By.LinkText("Add record")));
        Assert.Empty(browser.FindElements(By.LinkText("Edit")));
        Assert.Empty(browser.FindElements(By.XPath("//button[normalize-space()='Delete']")));
        ((IJavaScriptExecutor)browser).ExecuteScript(
            "history.pushState({}, '', '/records/new'); dispatchEvent(new PopStateEvent('popstate'));");
        records.ExpectText("Access denied");
        VerifyStudentCannotCreate(settings, account).GetAwaiter().GetResult();
    });

    [Fact]
    public void LogoutClearsAccessToProtectedRoutes() => BrowserScenario.Run(nameof(LogoutClearsAccessToProtectedRoutes), (browser, settings) =>
    {
        RegisterAndSignIn(browser, settings, "Student");
        var dashboard = new DashboardPage(browser);
        dashboard.LogOut();
        var login = new LoginPage(browser);
        login.Find(By.Id("password"));
        browser.Navigate().GoToUrl(new Uri(settings.BaseUrl, "/profile"));
        login.Find(By.Id("password"));
        Assert.EndsWith("/login", new Uri(browser.Url).AbsolutePath);
    });

    private static (string Email, string Password) RegisterAndSignIn(IWebDriver browser, BrowserSettings settings, string role)
    {
        var email = Guid.NewGuid().ToString("N") + "@example.test";
        var password = Convert.ToBase64String(RandomNumberGenerator.GetBytes(18));
        browser.Navigate().GoToUrl(new Uri(settings.BaseUrl, "/register"));
        new RegisterPage(browser).Register(role, email, password);
        new LoginPage(browser).SignIn(email, password);
        new DashboardPage(browser).Verify(role);
        return (email, password);
    }

    private static async Task VerifyStudentCannotCreate(BrowserSettings settings, (string Email, string Password) account)
    {
        using var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (request, _, _, _) => request.RequestUri?.IsLoopback == true
        };
        using var client = new HttpClient(handler) { BaseAddress = settings.BaseUrl };
        using var login = await client.PostAsJsonAsync("/api/auth/login", new { account.Email, account.Password });
        login.EnsureSuccessStatusCode();
        using var payload = JsonDocument.Parse(await login.Content.ReadAsStringAsync());
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", payload.RootElement.GetProperty("accessToken").GetString());
        using var result = await client.PostAsJsonAsync("/api/academic-records", new { title = "Forbidden", subject = "Math", status = "Draft" });
        Assert.Equal(HttpStatusCode.Forbidden, result.StatusCode);
    }
}