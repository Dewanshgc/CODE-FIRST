using OpenQA.Selenium;
using StudentTeacher.SeleniumTests.Configuration;
using StudentTeacher.SeleniumTests.Drivers;

namespace StudentTeacher.SeleniumTests.Fixtures;

public static class BrowserScenario
{
    public static void Run(string name, Action<IWebDriver, BrowserSettings> test)
    {
        var settings = BrowserSettings.Load();
        using var browser = BrowserDriver.Start(settings);
        try { test(browser, settings); }
        catch
        {
            var output = Path.Combine(AppContext.BaseDirectory, "screenshots");
            Directory.CreateDirectory(output);
            try { ((ITakesScreenshot)browser).GetScreenshot().SaveAsFile(Path.Combine(output, $"{name}-{Guid.NewGuid():N}.png")); }
            catch (WebDriverException) { }
            throw;
        }
    }
}