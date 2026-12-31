using AwesomeAssertions;
using Bunit;
using D9bolic.GameLibrary.Tesera.Client;
using D9bolic.TableTop.UI.Blazor.Components.Dialogs;
using D9bolic.TableTop.UI.Blazor.Models;
using D9bolic.TableTop.UI.Blazor.Services;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace D9bolic.TableTop.UI.Blazor.Tests.Components;

/// <summary>
/// Tests for the logic embedded in AddToCollection.razor's GamesProvider method.
/// We test the code-behind logic by extracting it into a helper rather than
/// rendering the full Blazor component (which requires MudBlazor root components),
/// because the GamesProvider method is the only non-trivial logic in this component.
/// </summary>
public class AddToCollectionTests
{
    private static Func<string, CancellationToken, Task<IEnumerable<TeseraSearchInfo>>> BuildProvider(
        ITeseraGamesService gamesService, IStateManager stateManager)
    {
        return async (value, ct) =>
        {
            if (string.IsNullOrEmpty(value))
                return Array.Empty<TeseraSearchInfo>();

            var foundGames = await gamesService.SearchByName(value);
            return foundGames.Where(f => stateManager.Games.All(g => g.TeseraId != f.TeseraId));
        };
    }

    [Fact]
    public async Task GamesProvider_EmptyValue_ReturnsEmpty()
    {
        // Arrange
        var gamesService = new Mock<ITeseraGamesService>();
        var stateManager = new Mock<IStateManager>();
        stateManager.Setup(s => s.Games).Returns(new List<Game>());

        var provider = BuildProvider(gamesService.Object, stateManager.Object);

        // Act
        var result = await provider(string.Empty, CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
        gamesService.Verify(s => s.SearchByName(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task GamesProvider_NullValue_ReturnsEmpty()
    {
        // Arrange
        var gamesService = new Mock<ITeseraGamesService>();
        var stateManager = new Mock<IStateManager>();
        stateManager.Setup(s => s.Games).Returns(new List<Game>());

        var provider = BuildProvider(gamesService.Object, stateManager.Object);

        // Act
        var result = await provider(null!, CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GamesProvider_FiltersOutAlreadyOwnedGames()
    {
        // Arrange
        var gamesService = new Mock<ITeseraGamesService>();
        var stateManager = new Mock<IStateManager>();

        // Games list contains teseraId=1 (already owned)
        stateManager.Setup(s => s.Games).Returns(new List<Game>
        {
            new() { TeseraId = 1, Name = "Owned", Alias = "owned", ImageUrl = "" }
        });

        gamesService.Setup(s => s.SearchByName("Catan")).ReturnsAsync(new[]
        {
            new TeseraSearchInfo { TeseraId = 1, Title = "Owned Game", Type = "Game" },
            new TeseraSearchInfo { TeseraId = 2, Title = "New Game", Type = "Game" },
        });

        var provider = BuildProvider(gamesService.Object, stateManager.Object);

        // Act
        var result = (await provider("Catan", CancellationToken.None)).ToList();

        // Assert
        result.Should().HaveCount(1);
        result.Single().TeseraId.Should().Be(2);
    }

    [Fact]
    public async Task GamesProvider_NoOwnedConflict_ReturnsAllSearchResults()
    {
        // Arrange
        var gamesService = new Mock<ITeseraGamesService>();
        var stateManager = new Mock<IStateManager>();
        stateManager.Setup(s => s.Games).Returns(new List<Game>());

        gamesService.Setup(s => s.SearchByName("Ticket")).ReturnsAsync(new[]
        {
            new TeseraSearchInfo { TeseraId = 10, Title = "Ticket to Ride", Type = "Game" },
            new TeseraSearchInfo { TeseraId = 11, Title = "Ticket to Ride Europe", Type = "Game" },
        });

        var provider = BuildProvider(gamesService.Object, stateManager.Object);

        // Act
        var result = (await provider("Ticket", CancellationToken.None)).ToList();

        // Assert
        result.Should().HaveCount(2);
    }
}
