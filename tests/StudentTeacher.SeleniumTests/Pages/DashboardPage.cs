using OpenQA.Selenium;
using StudentTeacher.SeleniumTests.Utilities;

namespace StudentTeacher.SeleniumTests.Pages;

public sealed class DashboardPage(IWebDriver browser) : BrowserPage(browser)
{
    public void Verify(string role)
    {
        ExpectText(role + " dashboard");
        Find(By.LinkText("My profile"));
        Find(By.XPath("//button[normalize-space()='Log out']"));
    }

    public void OpenRecords() => Click("Academic records");
    public void LogOut() => Click("Log out");
}