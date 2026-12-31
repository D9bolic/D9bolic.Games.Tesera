using BoardGamer.BoardGameGeek.BoardGameGeekXmlApi2;
using D9bolic.GameLibrary.Tesera;
using D9bolic.GameLibrary.Tesera.Client;
using D9bolic.TableTop.UI.Blazor.Services.Sync;
using D9bolic.TableTop.UI.Blazor.Utils;
using MudBlazor;

namespace D9bolic.TableTop.UI.Blazor.Services;

public interface ISyncService
{
    public Task Sync();
}

public class SyncService : ISyncService
{
    private const int StartOffset = 0;
    private const int OffsetStep = 50;
    private const string AddonType = "Addition";
    private const string BaseType = "SelfGame";
    private const string OwnedCollectionType = "own";
    private const string AnyGameType = "All";

    private readonly IDialogService _dialogService;
    private readonly ISnackbar _snackbar;
    private readonly ITeseraGameClient _teseraClient;
    private readonly IBoardGameGeekXmlApi2Client _bggClient;
    private readonly IBoardGamesGeekSettings _boardGamesGeekSettings;
    private readonly IWebDriverProvider _webDriverProvider;

    public SyncService(IDialogService dialogService, ISnackbar snackbar, ITeseraGameClient teseraClient,
        IBoardGameGeekXmlApi2Client bggClient, IBoardGamesGeekSettings boardGamesGeekSettings,
        IWebDriverProvider webDriverProvider)
    {
        _dialogService = dialogService;
        _snackbar = snackbar;
        _teseraClient = teseraClient;
        _bggClient = bggClient;
        _boardGamesGeekSettings = boardGamesGeekSettings;
        _webDriverProvider = webDriverProvider;
    }

    public async Task Sync()
    {
        var request = new CollectionRequest(_boardGamesGeekSettings.Login);
        var response = await _bggClient.GetCollectionAsync(request);
        var bggCollection = response.Result;
        Func<int, int, Task<IEnumerable<TeseraApiGame>>> provider = async (offset, limit) =>
            await _teseraClient.GetCollection(OwnedCollectionType, AnyGameType, offset,
                limit);

        var teseraInfo = await provider.GetAllData();
        var games = await _teseraClient.ConvertToGames(teseraInfo.Select(x => x.Info).DistinctBy(x => x.TeseraId).DistinctBy(x => x.TeseraId).ToList());
        var teseraBggIds = games.Where(x => x.BggId != 0).Select(x => x.BggId).ToArray();

        var webdriver = _webDriverProvider.Instance;
        try
        {
            var gamePage = new GamePage(webdriver);
            var homePage = new HomePage(webdriver);
            homePage.Open();
            homePage.SignIn(_boardGamesGeekSettings.Login, _boardGamesGeekSettings.Password);
          /*  foreach (var item in bggCollection.Where(bgg => !teseraBggIds.Contains(bgg.ObjectId)))
            {
                gamePage.Open(item.ObjectId);
                gamePage.ChangeOwnership(false);
            }*/

            foreach (var teseraBggId in teseraBggIds)
            {
                gamePage.Open(teseraBggId);
                await gamePage.AddToCollection();
            }
        }
        finally
        {
            webdriver.Close();
            webdriver.Quit();
        }
    }
}