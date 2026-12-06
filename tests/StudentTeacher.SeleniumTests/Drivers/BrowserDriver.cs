using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using StudentTeacher.SeleniumTests.Configuration;

namespace StudentTeacher.SeleniumTests.Drivers;

public static class BrowserDriver
{
    public static IWebDriver Start(BrowserSettings settings)
    {
        var options = new ChromeOptions { AcceptInsecureCertificates = true };
        options.AddArgument("--window-size=1440,1000");
        if (settings.Headless) options.AddArgument("--headless=new");
        return settings.DriverDirectory is null
            ? new ChromeDriver(options)
            : new ChromeDriver(settings.DriverDirectory, options);
    }
}