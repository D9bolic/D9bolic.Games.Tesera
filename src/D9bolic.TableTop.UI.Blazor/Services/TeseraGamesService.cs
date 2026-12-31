using D9bolic.GameLibrary.Tesera;
using D9bolic.GameLibrary.Tesera.Client;
using D9bolic.TableTop.UI.Blazor.Components.Dialogs;
using D9bolic.TableTop.UI.Blazor.Models;
using D9bolic.TableTop.UI.Blazor.Utils;
using D9bolic.UI.Blazor.Controls.Dialogs;
using MudBlazor;

namespace D9bolic.TableTop.UI.Blazor.Services;

public interface ITeseraGamesService
{
    Task<IEnumerable<Game>> GetOwnedGames();

    Task<Game?> AddGame();

    Task<bool> RemoveGame(Game game);

    Task<IEnumerable<Addon>> GetGameAddons(Game game);

    Task<IEnumerable<TeseraSearchInfo>> SearchByName(string name);

    Task AddAddon(Addon addon);

    Task RemoveAddon(Addon addon);
}

public class TeseraGamesService : ITeseraGamesService
{
    private const int StartOffset = 0;
    private const int OffsetStep = 50;
    private const string AddonType = "Addition";
    private const string BaseType = "SelfGame";
    private const string OwnedCollectionType = "own";
    private const string AnyGameType = "All";
    private readonly IStateManager _stateManager;
    private readonly ITeseraGameClient _gameClient;
    private readonly IDialogService _dialogService;
    private readonly ISnackbar _snackbar;

    public TeseraGamesService(ITeseraGameClient gameClient, IStateManager stateManager, IDialogService dialogService, ISnackbar snackbar)
    {
        _gameClient = gameClient;
        _stateManager = stateManager;
        _dialogService = dialogService;
        _snackbar = snackbar;
    }

    public async Task<IEnumerable<Game>> GetOwnedGames()
    {
        if (_stateManager.IsInitialized)
        {
            return _stateManager.Games;
        }

        _stateManager.Games = (await GetOwnedCollection(BaseType)).ToList();
        _stateManager.Addons = (await GetOwnedCollection(AddonType)).ToList();
        _stateManager.IsInitialized = true;
        return _stateManager.Games;
    }

    private async Task<IEnumerable<Game>> GetOwnedCollection(string type)
    {
        Func<int, int, Task<IEnumerable<TeseraApiGame>>> provider = async (offset, limit) =>
            await _gameClient.GetCollection(OwnedCollectionType, type, offset,
                limit);

        var teseraInfo = await provider.GetAllData();

        return await _gameClient.ConvertToGames(teseraInfo.Select(x => x.Info).DistinctBy(x => x.TeseraId).DistinctBy(x => x.TeseraId).ToList());
    }

    public async Task<IEnumerable<Addon>> GetGameAddons(Game game)
    {
        var ids = _stateManager.Addons.DistinctBy(x => x.TeseraId).Select(x => x.TeseraId).ToArray();
      /*  Func<int, int, Task<IEnumerable<TeseraGameInfo>>> provider = async (offset, limit) =>
            await _gameClient.GetRelatedGames(game.Alias, AddonType, offset,
                limit);
      */
        var teseraInfo = await _gameClient.GetRelatedGames(game.Alias, AddonType, 0, 50);

        return await _gameClient.ConvertToAddons(teseraInfo.DistinctBy(x => x.TeseraId).ToArray(), ids);
    }

    public async Task<Game?> AddGame()
    {
        var parameters = new DialogParameters
        {
            {"Title", "Game adding to collection"},
            {"Icon", Icons.Material.Filled.Add},
            {
                "Model", null
            }
        };
        var options = new DialogOptions {CloseButton = true, MaxWidth = MaxWidth.Medium};
        var dialog =
            await _dialogService.ShowAsync<AddToCollection>($"Game adding to collection", parameters, options);
        var dialogResult = await dialog.Result;
        if (dialogResult.Canceled)
        {
            return null;
        }

        if (dialogResult.Data is not TeseraSearchInfo result)
        {
            return null;
        }

        await _gameClient.AddToCollection(OwnedCollectionType, new NewCollectionGame
        {
            Alias = result.Alias,
        });

        var newGame = new Game().FillGameInfo((await _gameClient.GetGame(result.Alias)).Info);
        _stateManager.Games.Add(newGame);
        _stateManager.Games.Sort((x, y) => string.Compare(x.Name, y.Name, StringComparison.Ordinal));
        _snackbar.Add($"Game {result.Title} has been added to collection successfully", Severity.Success);
        return newGame;
    }

    public async Task<bool> RemoveGame(Game game)
    {
        var parameters = new DialogParameters
        {
            {"Title", $"Game {game.Name} removal"},
            {"Icon", Icons.Material.Filled.Delete},
            {
                "Message", $"Do you really want to remove game {game.Name} from collection?"
            }
        };

        var options = new DialogOptions {CloseButton = true, MaxWidth = MaxWidth.Medium};
        var dialog =
            await _dialogService.ShowAsync<ConfirmationDialog>($"Game {game.Name} removal", parameters, options);
        var result = await dialog.Result;
        if (result.Canceled)
        {
            return false;
        }

        await _gameClient.RemoveFromCollection(OwnedCollectionType, game.Alias);
        var addons = await GetGameAddons(game);
        foreach (var addon in addons)
        {
            await _gameClient.RemoveFromCollection(OwnedCollectionType, addon.Alias);
        }
        _stateManager.Addons.RemoveAll(x => x.TeseraId == game.TeseraId);
        _stateManager.Games.Remove(game);
        _snackbar.Add($"Game {game.Name} has been removed successfully", Severity.Success);
        return true;
    }

    public async Task<IEnumerable<TeseraSearchInfo>> SearchByName(string name)
    {
        var result = (await _gameClient.Search(name, OffsetStep))
            .Where(info => info.Type.Equals("Game", StringComparison.InvariantCultureIgnoreCase));
        return result;
    }

    public async Task AddAddon(Addon addon)
    {
        await _gameClient.AddToCollection(OwnedCollectionType, new NewCollectionGame
        {
            Alias = addon.Alias,
        });
        _stateManager.Addons.Add(addon);
        _snackbar.Add($"Addon {addon.Name} has been added to collection successfully", Severity.Success);
        addon.IsOwned = true;
    }

    public async Task RemoveAddon(Addon addon)
    {
        await _gameClient.RemoveFromCollection(OwnedCollectionType, addon.Alias);
        _stateManager.Addons.RemoveAll(x => x.TeseraId == addon.TeseraId);
        _snackbar.Add($"Addon {addon.Name} has been removed from collection successfully", Severity.Success);
        addon.IsOwned = false;
    }
}