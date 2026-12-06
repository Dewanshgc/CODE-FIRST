using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace StudentTeacher.SeleniumTests.Utilities;

public abstract class BrowserPage(IWebDriver browser)
{
    protected IWebDriver Browser { get; } = browser;

    public IWebElement Find(By locator) => Wait().Until(driver =>
        driver.FindElements(locator).FirstOrDefault(element => element.Displayed));

    public void ExpectText(string text) => Wait().Until(driver => driver.FindElement(By.TagName("body")).Text.Contains(text));

    protected void Fill(string id, string value)
    {
        var field = Find(By.Id(id));
        field.Clear();
        field.SendKeys(value);
    }

    protected void Click(string text) => Find(By.XPath($"//button[normalize-space()='{text}'] | //a[normalize-space()='{text}']")).Click();

    private WebDriverWait Wait() => new(Browser, TimeSpan.FromSeconds(15));
}