using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using StudentTeacher.SeleniumTests.Utilities;

namespace StudentTeacher.SeleniumTests.Pages;

public sealed class AcademicRecordFormPage(IWebDriver browser) : BrowserPage(browser)
{
    public void Save(string title, string subject)
    {
        Fill("title", title);
        Fill("subject", subject);
        new SelectElement(Find(By.Name("status"))).SelectByText("Published");
        Click("Save record");
    }
}