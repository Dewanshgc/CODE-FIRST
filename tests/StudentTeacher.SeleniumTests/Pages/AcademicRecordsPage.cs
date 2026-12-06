using OpenQA.Selenium;
using StudentTeacher.SeleniumTests.Utilities;

namespace StudentTeacher.SeleniumTests.Pages;

public sealed class AcademicRecordsPage(IWebDriver browser) : BrowserPage(browser)
{
    public void Add() => Click("Add record");

    public void FindRecord(string title)
    {
        var search = Find(By.CssSelector(".search input"));
        search.Clear();
        search.SendKeys(title);
        Click("Search");
        Find(Row(title));
    }

    public void Edit(string title) => Find(Row(title)).FindElement(By.LinkText("Edit")).Click();

    public void Delete(string title)
    {
        Find(Row(title)).FindElement(By.XPath(".//button[normalize-space()='Delete']")).Click();
        Click("Confirm deletion");
        ExpectText("Record deleted.");
        Assert.Empty(Browser.FindElements(Row(title)));
    }

    private static By Row(string title) => By.XPath($"//tr[th[normalize-space()='{title}']]");
}