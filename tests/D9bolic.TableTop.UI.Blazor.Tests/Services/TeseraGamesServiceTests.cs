using AwesomeAssertions;
using D9bolic.GameLibrary.Tesera;
using D9bolic.GameLibrary.Tesera.Client;
using D9bolic.TableTop.UI.Blazor.Models;
using D9bolic.TableTop.UI.Blazor.Services;
using Moq;
using Moq.AutoMock;
using MudBlazor;
using Xunit;

namespace D9bolic.TableTop.UI.Blazor.Tests.Services;

public class TeseraGamesServiceTests
{
    // --------------- helpers ---------------

    private static TeseraApiGame MakeApiGame(int teseraId, string alias, string title) =>
        new()
        {
            Info = new TeseraGameInfo
            {
                TeseraId = teseraId,
                Alias = alias,
                Title = title,
                ImageUrl = "http://img",
            }
        };

    private static TeseraGameInfo MakeGameInfo(int teseraId, string alias, string title) =>
        new()
        {
            TeseraId = teseraId,
            Alias = alias,
            Title = title,
            ImageUrl = "http://img",
        };

    // --------------- GetOwnedGames ---------------

    [Fact]
    public async Task GetOwnedGames_WhenAlreadyInitialized_ReturnsCachedGames()
    {
        // Arrange
        var mocker = new AutoMocker();
        var stateManager = mocker.Get<IStateManager>();
        Mock.Get(stateManager).Setup(s => s.IsInitialized).Returns(true);
        var cachedGames = new List<Game> { new() { Name = "Catan", TeseraId = 1, Alias = "a", ImageUrl = "" } };
        Mock.Get(stateManager).Setup(s => s.Games).Returns(cachedGames);

        var sut = mocker.CreateInstance<TeseraGamesService>();

        // Act
        var result = await sut.GetOwnedGames();

        // Assert
        result.Should().BeSameAs(cachedGames);
        Mock.Get(mocker.Get<ITeseraGameClient>())
            .Verify(c => c.GetCollection(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task GetOwnedGames_WhenNotInitialized_QueriesClient()
    {
        // Arrange
        var mocker = new AutoMocker();
        var stateManager = mocker.Get<IStateManager>();

        // IsInitialized returns false → not cached
        Mock.Get(stateManager).Setup(s => s.IsInitialized).Returns(false);
        Mock.Get(stateManager).SetupProperty(s => s.Games, new List<Game>());
        Mock.Get(stateManager).SetupProperty(s => s.Addons, new List<Game>());
        Mock.Get(stateManager).SetupProperty(s => s.IsInitialized, false);

        var gameApiGame = MakeApiGame(1, "catan", "Catan");
        var addonApiGame = MakeApiGame(2, "seafarers", "Seafarers");

        var client = mocker.Get<ITeseraGameClient>();

        // Base-type page returns one game then empty to stop pagination
        Mock.Get(client)
            .SetupSequence(c => c.GetCollection("own", "SelfGame", It.IsAny<int>(), 30))
            .ReturnsAsync(new[] { gameApiGame })
            .ReturnsAsync(Array.Empty<TeseraApiGame>());

        // Addon-type page returns one addon then empty
        Mock.Get(client)
            .SetupSequence(c => c.GetCollection("own", "Addition", It.IsAny<int>(), 30))
            .ReturnsAsync(new[] { addonApiGame })
            .ReturnsAsync(Array.Empty<TeseraApiGame>());

        // GetGame for catan
        Mock.Get(client)
            .Setup(c => c.GetGame("catan"))
            .ReturnsAsync(gameApiGame);

        // GetGame for seafarers
        Mock.Get(client)
            .Setup(c => c.GetGame("seafarers"))
            .ReturnsAsync(addonApiGame);

        var sut = mocker.CreateInstance<TeseraGamesService>();

        // Act
        var result = await sut.GetOwnedGames();

        // Assert
        result.Should().HaveCount(1);
        result.First().Name.Should().Be("Catan");
    }

    [Fact]
    public async Task GetOwnedGames_WhenNotInitialized_SetsIsInitializedTrue()
    {
        // Arrange
        var mocker = new AutoMocker();
        var stateManager = mocker.Get<IStateManager>();

        Mock.Get(stateManager).Setup(s => s.IsInitialized).Returns(false);
        Mock.Get(stateManager).SetupProperty(s => s.Games, new List<Game>());
        Mock.Get(stateManager).SetupProperty(s => s.Addons, new List<Game>());
        Mock.Get(stateManager).SetupProperty(s => s.IsInitialized, false);

        var client = mocker.Get<ITeseraGameClient>();
        Mock.Get(client)
            .Setup(c => c.GetCollection("own", "SelfGame", It.IsAny<int>(), 30))
            .ReturnsAsync(Array.Empty<TeseraApiGame>());
        Mock.Get(client)
            .Setup(c => c.GetCollection("own", "Addition", It.IsAny<int>(), 30))
            .ReturnsAsync(Array.Empty<TeseraApiGame>());

        var sut = mocker.CreateInstance<TeseraGamesService>();

        // Act
        await sut.GetOwnedGames();

        // Assert
        Mock.Get(stateManager).VerifySet(s => s.IsInitialized = true, Times.Once);
    }

    // --------------- SearchByName ---------------

    [Fact]
    public async Task SearchByName_FiltersToGameTypeOnly()
    {
        // Arrange
        var mocker = new AutoMocker();
        var client = mocker.Get<ITeseraGameClient>();

        Mock.Get(client)
            .Setup(c => c.Search("Catan", 50))
            .ReturnsAsync(new[]
            {
                new TeseraSearchInfo { TeseraId = 1, Title = "Catan", Type = "Game" },
                new TeseraSearchInfo { TeseraId = 2, Title = "Catan Promo", Type = "Promo" },
                new TeseraSearchInfo { TeseraId = 3, Title = "Catan: Seafarers", Type = "game" },
            });

        var sut = mocker.CreateInstance<TeseraGamesService>();

        // Act
        var result = (await sut.SearchByName("Catan")).ToList();

        // Assert
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(r => r.Type.ToLower().Should().Be("game"));
    }

    [Fact]
    public async Task SearchByName_EmptyResults_ReturnsEmpty()
    {
        // Arrange
        var mocker = new AutoMocker();
        Mock.Get(mocker.Get<ITeseraGameClient>())
            .Setup(c => c.Search(It.IsAny<string>(), It.IsAny<int>()))
            .ReturnsAsync(Array.Empty<TeseraSearchInfo>());

        var sut = mocker.CreateInstance<TeseraGamesService>();

        // Act
        var result = await sut.SearchByName("xyz");

        // Assert
        result.Should().BeEmpty();
    }

    // --------------- AddAddon ---------------

    [Fact]
    public async Task AddAddon_AddsToStateAndShowsSnackbar()
    {
        // Arrange
        var mocker = new AutoMocker();
        var stateManager = mocker.Get<IStateManager>();
        Mock.Get(stateManager).SetupProperty(s => s.Addons, new List<Game>());

        var client = mocker.Get<ITeseraGameClient>();
        Mock.Get(client)
            .Setup(c => c.AddToCollection(It.IsAny<string>(), It.IsAny<NewCollectionGame>()))
            .Returns(Task.CompletedTask);

        var addon = new Addon { TeseraId = 5, Alias = "my-addon", Name = "My Addon", ImageUrl = "" };
        var sut = mocker.CreateInstance<TeseraGamesService>();

        // Act
        await sut.AddAddon(addon);

        // Assert
        stateManager.Addons.Should().Contain(addon);
        addon.IsOwned.Should().BeTrue();
        Mock.Get(mocker.Get<ISnackbar>())
            .Verify(s => s.Add(It.Is<string>(m => m.Contains("My Addon")), Severity.Success, It.IsAny<Action<SnackbarOptions>?>(), It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task AddAddon_CallsClientAddToCollection_WithOwnType()
    {
        // Arrange
        var mocker = new AutoMocker();
        Mock.Get(mocker.Get<IStateManager>()).SetupProperty(s => s.Addons, new List<Game>());

        var client = mocker.Get<ITeseraGameClient>();
        Mock.Get(client)
            .Setup(c => c.AddToCollection(It.IsAny<string>(), It.IsAny<NewCollectionGame>()))
            .Returns(Task.CompletedTask);

        var addon = new Addon { TeseraId = 5, Alias = "my-addon", Name = "My Addon", ImageUrl = "" };
        var sut = mocker.CreateInstance<TeseraGamesService>();

        // Act
        await sut.AddAddon(addon);

        // Assert
        Mock.Get(client).Verify(
            c => c.AddToCollection("own", It.Is<NewCollectionGame>(g => g.Alias == "my-addon")),
            Times.Once);
    }

    // --------------- RemoveAddon ---------------

    [Fact]
    public async Task RemoveAddon_RemovesFromStateAndShowsSnackbar()
    {
        // Arrange
        var mocker = new AutoMocker();
        var stateManager = mocker.Get<IStateManager>();
        var addon = new Addon { TeseraId = 7, Alias = "addon7", Name = "Addon Seven", ImageUrl = "", IsOwned = true };
        Mock.Get(stateManager).SetupProperty(s => s.Addons, new List<Game> { addon });

        Mock.Get(mocker.Get<ITeseraGameClient>())
            .Setup(c => c.RemoveFromCollection(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(Task.CompletedTask);

        var sut = mocker.CreateInstance<TeseraGamesService>();

        // Act
        await sut.RemoveAddon(addon);

        // Assert
        stateManager.Addons.Should().NotContain(a => a.TeseraId == 7);
        addon.IsOwned.Should().BeFalse();
        Mock.Get(mocker.Get<ISnackbar>())
            .Verify(s => s.Add(It.Is<string>(m => m.Contains("Addon Seven")), Severity.Success, It.IsAny<Action<SnackbarOptions>?>(), It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task RemoveAddon_CallsClientRemoveFromCollection_WithOwnType()
    {
        // Arrange
        var mocker = new AutoMocker();
        var addon = new Addon { TeseraId = 7, Alias = "addon7", Name = "Addon Seven", ImageUrl = "", IsOwned = true };
        Mock.Get(mocker.Get<IStateManager>()).SetupProperty(s => s.Addons, new List<Game> { addon });

        var client = mocker.Get<ITeseraGameClient>();
        Mock.Get(client)
            .Setup(c => c.RemoveFromCollection(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(Task.CompletedTask);

        var sut = mocker.CreateInstance<TeseraGamesService>();

        // Act
        await sut.RemoveAddon(addon);

        // Assert
        Mock.Get(client).Verify(c => c.RemoveFromCollection("own", "addon7"), Times.Once);
    }

    // --------------- GetGameAddons ---------------

    [Fact]
    public async Task GetGameAddons_MarksOwnedAddonsCorrectly()
    {
        // Arrange
        var mocker = new AutoMocker();
        var stateManager = mocker.Get<IStateManager>();

        // owned addon teseraId = 10
        var ownedAddon = new Addon { TeseraId = 10, Alias = "a10", Name = "A10", ImageUrl = "" };
        Mock.Get(stateManager).SetupProperty(s => s.Addons, new List<Game> { ownedAddon });

        var client = mocker.Get<ITeseraGameClient>();

        // GetRelatedGames returns two addons: one owned (10) and one not (20)
        Mock.Get(client)
            .Setup(c => c.GetRelatedGames("base-game", "Addition", 0, 50))
            .ReturnsAsync(new[]
            {
                MakeGameInfo(10, "a10", "Addon Owned"),
                MakeGameInfo(20, "a20", "Addon NotOwned"),
            });

        Mock.Get(client).Setup(c => c.GetGame("a10"))
            .ReturnsAsync(new TeseraApiGame { Info = MakeGameInfo(10, "a10", "Addon Owned") });
        Mock.Get(client).Setup(c => c.GetGame("a20"))
            .ReturnsAsync(new TeseraApiGame { Info = MakeGameInfo(20, "a20", "Addon NotOwned") });

        var game = new Game { Alias = "base-game", Name = "Base", TeseraId = 1, ImageUrl = "" };
        var sut = mocker.CreateInstance<TeseraGamesService>();

        // Act
        var result = (await sut.GetGameAddons(game)).ToList();

        // Assert
        result.Should().HaveCount(2);
        result.Single(a => a.TeseraId == 10).IsOwned.Should().BeTrue();
        result.Single(a => a.TeseraId == 20).IsOwned.Should().BeFalse();
    }
}
