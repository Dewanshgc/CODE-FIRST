using OpenQA.Selenium;
using StudentTeacher.SeleniumTests.Utilities;

namespace StudentTeacher.SeleniumTests.Pages;

public sealed class LoginPage(IWebDriver browser) : BrowserPage(browser)
{
    public void SignIn(string email, string password)
    {
        Fill("email", email);
        Fill("password", password);
        Click("Sign in");
    }
}