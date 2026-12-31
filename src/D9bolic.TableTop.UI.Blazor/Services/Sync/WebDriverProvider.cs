using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using WebDriverManager.Helpers;

namespace D9bolic.TableTop.UI.Blazor.Services.Sync;

/// <summary>
/// Driver instance provider.
/// </summary>
public interface IWebDriverProvider
{
    /// <summary>
    /// Driver thread safe instance.
    /// </summary>
    IWebDriver Instance { get; }
}

/// <inheritdoc />
public class WebDriverProvider : IWebDriverProvider
{

    private static readonly string DriverDirectory =
        Path.GetDirectoryName(new DriverManager().SetUpDriver(new ChromeConfig(),
            VersionResolveStrategy.MatchingBrowser))!;

    /// <inheritdoc />
    public IWebDriver Instance
    {
        get
        {
                var driverService = ChromeDriverService.CreateDefaultService(DriverDirectory);
                var options = new ChromeOptions();
                options.AddArguments("disable-extensions");
                options.AddArguments("--start-maximized");
                options.AddArguments("--incognito");
                options.AddArgument("no-sandbox");
                var driver = new ChromeDriver(driverService, options);
                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(2);
                driver.Manage().Timeouts().AsynchronousJavaScript = TimeSpan.FromSeconds(2);
                driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(30);
                return driver;
        }
    }
}