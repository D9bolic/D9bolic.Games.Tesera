using D9bolic.GameLibrary.Tesera;
using D9bolic.GameLibrary.Tesera.Client;
using D9bolic.TableTop.UI.Blazor.Models;

namespace D9bolic.TableTop.UI.Blazor.Utils;

public static class Extensions
{
    private const int StartOffset = 0;

    public static async Task<IEnumerable<T>> GetAllData<T>(this Func<int, int, Task<IEnumerable<T>>> provider)
    {
        List<T> list = new();
        var offset = StartOffset;
        var gatheredInfo = await provider(offset, 30);
        
        var i = 1;
        for (;
             gatheredInfo.Any();
             offset++,
             gatheredInfo = await provider(offset, 30))
        {
            list.AddRange(gatheredInfo);
        }

        return list;
    }
    
    public static async Task<IEnumerable<Game>> ConvertToGames(this ITeseraGameClient gameClient, IEnumerable<TeseraGameInfo> teseraGames)
    {
        var list = new List<Game>();
        foreach(var info in teseraGames)
        {
            var game = (await gameClient.GetGame(info.Alias)).Info;
            list.Add(FillGameInfo(new Game(), game));
        }

        return list.OrderBy(x => x.Name).ToArray();
    }
    
    public static async Task<IEnumerable<Addon>> ConvertToAddons(this ITeseraGameClient gameClient, IEnumerable<TeseraGameInfo> teseraAddons, IEnumerable<int> ownedAddons)
    {
        var list = new List<Addon>();
        foreach (var addon in teseraAddons)
        {
            var item = (await gameClient.GetGame(addon.Alias)).Info;
            var info = new Addon()
            {
                IsOwned = ownedAddons.Contains(addon.TeseraId),
            };
            FillGameInfo(info, item);
            list.Add(info);
        }

        return list.OrderByDescending(x => x.IsOwned).ThenBy(x => x.Name).ToArray();
    }

    public static Game FillGameInfo(this Game game, TeseraGameInfo teseraGame)
    {
        game.Name = teseraGame.Title;
        game.ImageUrl = teseraGame.ImageUrl;
        game.NativeName = teseraGame.NativeTitle;
        game.ComfortableMaximalPlayersCount = teseraGame.PlayersMinRecommend;
        game.ComfortableMinimalPlayersCount = teseraGame.PlayersMaxRecommend;
        game.MinimalPlayersCount = teseraGame.PlayersMin;
        game.MaximalPlayersCount = teseraGame.PlayersMax;
        game.Description = teseraGame.Description;
        game.ShortDescription = teseraGame.DescriptionShort;
        game.TeseraId = teseraGame.TeseraId;
        game.Alias = teseraGame.Alias;
        game.MaximalPlaytime = teseraGame.PlaytimeMax;
        game.MinimalPlaytime = teseraGame.PlaytimeMin;
        game.TimeToLearn = teseraGame.TimeToLearn;
        game.BggId = teseraGame.BggId;
        return game;
    }
}