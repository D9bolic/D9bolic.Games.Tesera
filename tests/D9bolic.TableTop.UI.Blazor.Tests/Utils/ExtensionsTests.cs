using AwesomeAssertions;
using D9bolic.GameLibrary.Tesera;
using D9bolic.TableTop.UI.Blazor.Models;
using D9bolic.TableTop.UI.Blazor.Utils;
using Xunit;

namespace D9bolic.TableTop.UI.Blazor.Tests.Utils;

public class ExtensionsTests
{
    // --------------- FillGameInfo ---------------

    [Fact]
    public void FillGameInfo_MapsAllFields()
    {
        // Arrange
        var game = new Game();
        var info = new TeseraGameInfo
        {
            Title = "Catan",
            ImageUrl = "http://img.example/catan.jpg",
            NativeTitle = "Катан",
            PlayersMinRecommend = 3,
            PlayersMaxRecommend = 5,
            PlayersMin = 2,
            PlayersMax = 6,
            Description = "Full description",
            DescriptionShort = "Short",
            TeseraId = 42,
            Alias = "catan",
            PlaytimeMax = 120,
            PlaytimeMin = 60,
            TimeToLearn = 30,
            BggId = 13,
        };

        // Act
        var result = game.FillGameInfo(info);

        // Assert
        result.Should().BeSameAs(game);
        game.Name.Should().Be("Catan");
        game.ImageUrl.Should().Be("http://img.example/catan.jpg");
        game.NativeName.Should().Be("Катан");
        game.ComfortableMaximalPlayersCount.Should().Be(3);
        game.ComfortableMinimalPlayersCount.Should().Be(5);
        game.MinimalPlayersCount.Should().Be(2);
        game.MaximalPlayersCount.Should().Be(6);
        game.Description.Should().Be("Full description");
        game.ShortDescription.Should().Be("Short");
        game.TeseraId.Should().Be(42);
        game.Alias.Should().Be("catan");
        game.MaximalPlaytime.Should().Be(120);
        game.MinimalPlaytime.Should().Be(60);
        game.TimeToLearn.Should().Be(30);
        game.BggId.Should().Be(13);
    }

    [Fact]
    public void FillGameInfo_ReturnsTheSameGameInstance()
    {
        // Arrange
        var game = new Game();
        var info = new TeseraGameInfo { Title = "Test", Alias = "test", ImageUrl = "" };

        // Act
        var result = game.FillGameInfo(info);

        // Assert
        result.Should().BeSameAs(game);
    }

    // --------------- GetAllData ---------------

    [Fact]
    public async Task GetAllData_SinglePage_ReturnsAllItems()
    {
        // Arrange
        var callCount = 0;
        Func<int, int, Task<IEnumerable<int>>> provider = (offset, limit) =>
        {
            callCount++;
            // Return 3 items on first call, then empty to stop
            return callCount == 1
                ? Task.FromResult<IEnumerable<int>>(new[] { 1, 2, 3 })
                : Task.FromResult<IEnumerable<int>>(Array.Empty<int>());
        };

        // Act
        var result = (await provider.GetAllData()).ToList();

        // Assert
        result.Should().BeEquivalentTo(new[] { 1, 2, 3 });
    }

    [Fact]
    public async Task GetAllData_MultiplePages_ConcatenatesAllItems()
    {
        // Arrange
        var callCount = 0;
        Func<int, int, Task<IEnumerable<string>>> provider = (offset, limit) =>
        {
            callCount++;
            return callCount switch
            {
                1 => Task.FromResult<IEnumerable<string>>(new[] { "a", "b" }),
                2 => Task.FromResult<IEnumerable<string>>(new[] { "c" }),
                _ => Task.FromResult<IEnumerable<string>>(Array.Empty<string>()),
            };
        };

        // Act
        var result = (await provider.GetAllData()).ToList();

        // Assert
        result.Should().BeEquivalentTo(new[] { "a", "b", "c" });
    }

    [Fact]
    public async Task GetAllData_EmptyFirstPage_ReturnsEmpty()
    {
        // Arrange
        Func<int, int, Task<IEnumerable<int>>> provider = (_, _) =>
            Task.FromResult<IEnumerable<int>>(Array.Empty<int>());

        // Act
        var result = (await provider.GetAllData()).ToList();

        // Assert
        result.Should().BeEmpty();
    }
}
