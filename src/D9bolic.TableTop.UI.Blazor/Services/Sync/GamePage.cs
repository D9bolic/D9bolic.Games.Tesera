using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium.Interactions;

namespace D9bolic.TableTop.UI.Blazor.Services.Sync;

/// <summary>
/// Career page object representation.
/// </summary>
public class GamePage
{
    private readonly IWebDriver _webDriver;

    /// <summary>
    /// Initializes a new instance of the <see cref="GamePage"/> class.
    /// </summary>
    public GamePage(IWebDriver webDriver)
    {
        _webDriver = webDriver;
    }
    
    private IWebElement CollectionButton =>
        _webDriver.FindElement(By.CssSelector(".hidden-xs #button-collection"));
    
    private IWebElement GameHeader =>
        _webDriver.FindElement(By.CssSelector(".game-header"));
    
    private IWebElement AddToCollectionButton =>
        _webDriver.FindElement(By.CssSelector(".toolbar-actions [ng-include=\"'geekitem_toolbar_collection_empty.tpl'\"] button"));
    
    private IWebElement OwnCheckBox =>
        _webDriver.FindElement(By.CssSelector("input[ng-model='item.status.own']"));
    
    private IWebElement SaveButton =>
        _webDriver.FindElement(By.CssSelector(".modal-footer >.btn-primary"));
        
    private bool IsGameOwned => OwnCheckBox.GetAttribute("class").Contains("ng-not-empty");

    /// <summary>
    /// Open bgg game opening.
    /// </summary>
    public void Open(int bggId)
    {
        _webDriver.Manage().Window.Maximize();
        _webDriver.Url = $"https://boardgamegeek.com/boardgame/{bggId}";
        var wait = new WebDriverWait(_webDriver, TimeSpan.FromSeconds(30));
        wait.Until(drv => GameHeader);
    }

    public async Task AddToCollection()
    {
        try
        {
            if (AddToCollectionButton.Displayed)
            {
                await AddNewItem();
            }
            else
            {
                AddMarkedItem();
            }
        }
        catch(NoSuchElementException e)
        {
            AddMarkedItem();
        }
    }

    private void AddMarkedItem()
    {
        var wait = new WebDriverWait(_webDriver, TimeSpan.FromSeconds(30));
        wait.Until(drv => CollectionButton);
        CollectionButton.Click();
        wait.Until(drv => OwnCheckBox);
        if (IsGameOwned)
        {
            return;
        }
        
        OwnCheckBox.Click();
        
        wait.Until(drv => IsGameOwned);
    }
    
    private async Task AddNewItem()
    {
        AddToCollectionButton.Click();
        
        var wait = new WebDriverWait(_webDriver, TimeSpan.FromSeconds(30));
        wait.Until(drv => OwnCheckBox);
            
        var actions = new OpenQA.Selenium.Interactions.Actions(_webDriver);
        actions.MoveToElement(OwnCheckBox);
        actions.Click(OwnCheckBox);
        actions.MoveToElement(SaveButton);
        actions.Click(SaveButton);
        actions.Perform();
    }
}