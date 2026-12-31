using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace D9bolic.TableTop.UI.Blazor.Services.Sync;

/// <summary>
/// Career page object representation.
/// </summary>
public class HomePage
{
    private readonly IWebDriver _webDriver;

    /// <summary>
    /// Initializes a new instance of the <see cref="GamePage"/> class.
    /// </summary>
    public HomePage(IWebDriver webDriver)
    {
        _webDriver = webDriver;
    }
    
    private IWebElement SignInPopupButton =>
        _webDriver.FindElement(By.CssSelector("li.c-nav-session:nth-child(1) > a"));

    private IWebElement UserInput =>
        _webDriver.FindElement(By.CssSelector("#inputUsername"));
    
    private IWebElement PasswordInput =>
        _webDriver.FindElement(By.CssSelector("#inputPassword"));
    
    private IWebElement SignInButton =>
        _webDriver.FindElement(By.CssSelector(".btn-primary"));
    
    private IWebElement NotificationButton =>
        _webDriver.FindElement(By.CssSelector("gg-geekmail-count"));
    /// <summary>
    /// Open bgg game opening.
    /// </summary>
    public void Open()
    {
        _webDriver.Manage().Window.Maximize();
        _webDriver.Url = $"https://boardgamegeek.com";
        var wait = new WebDriverWait(_webDriver, TimeSpan.FromSeconds(30));
        wait.Until(drv => SignInPopupButton);
    }

    public void SignIn(string user, string password)
    {
        SignInPopupButton.Click();
        var wait = new WebDriverWait(_webDriver, TimeSpan.FromSeconds(30));
        wait.Until(drv => SignInButton);
        UserInput.Clear();
        UserInput.SendKeys(user);
        PasswordInput.Clear();
        PasswordInput.SendKeys(password);
        SignInButton.Click();
        wait.Until(drv => NotificationButton);
    }
}