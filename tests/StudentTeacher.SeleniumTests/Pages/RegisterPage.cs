using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using StudentTeacher.SeleniumTests.Utilities;

namespace StudentTeacher.SeleniumTests.Pages;

public sealed class RegisterPage(IWebDriver browser) : BrowserPage(browser)
{
    public void Register(string role, string email, string password)
    {
        Fill("name", "Selenium " + role);
        var birth = Find(By.Id("dateOfBirth"));
        ((IJavaScriptExecutor)Browser).ExecuteScript("arguments[0].value = '2001-01-15';", birth);
        new SelectElement(Find(By.Name("designation"))).SelectByText(role);
        Fill("email", email);
        Fill("password", password);
        Fill("confirmPassword", password);
        Click("Register");
        ExpectText("Account created.");
    }
}