namespace StudentTeacher.SeleniumTests.Configuration;

public sealed record BrowserSettings(Uri BaseUrl, bool Headless, string? DriverDirectory)
{
    public static BrowserSettings Load()
    {
        if (!Uri.TryCreate(Environment.GetEnvironmentVariable("SCHOOL_E2E_URL"), UriKind.Absolute, out var url)
            || !url.IsLoopback || url.Scheme != Uri.UriSchemeHttps
            || Environment.GetEnvironmentVariable("SCHOOL_E2E_DATABASE") != "StudentTeacherCodeFirstDB_E2E")
            throw new InvalidOperationException("Set SCHOOL_E2E_URL to the HTTPS loopback test host and confirm the dedicated test database with SCHOOL_E2E_DATABASE=StudentTeacherCodeFirstDB_E2E.");
        return new(url, Environment.GetEnvironmentVariable("SCHOOL_E2E_HEADLESS") != "false",
            Environment.GetEnvironmentVariable("SCHOOL_E2E_DRIVER_DIR"));
    }
}