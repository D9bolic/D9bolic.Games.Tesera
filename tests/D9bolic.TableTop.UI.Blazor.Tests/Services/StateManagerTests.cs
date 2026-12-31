using AwesomeAssertions;
using D9bolic.TableTop.UI.Blazor.Models;
using D9bolic.TableTop.UI.Blazor.Services;
using Xunit;

namespace D9bolic.TableTop.UI.Blazor.Tests.Services;

public class StateManagerTests
{
    [Fact]
    public void InitialState_IsNotLoadingAndNotInitialized()
    {
        // Arrange / Act
        var sut = new StateManager();

        // Assert
        sut.IsLoading.Should().BeFalse();
        sut.IsInitialized.Should().BeFalse();
    }

    [Fact]
    public void InitialState_GamesAndAddonsAreEmpty()
    {
        // Arrange / Act
        var sut = new StateManager();

        // Assert
        sut.Games.Should().NotBeNull().And.BeEmpty();
        sut.Addons.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public void SetIsLoading_True_ReflectsChange()
    {
        // Arrange
        var sut = new StateManager();

        // Act
        sut.IsLoading = true;

        // Assert
        sut.IsLoading.Should().BeTrue();
    }

    [Fact]
    public void SetIsInitialized_True_ReflectsChange()
    {
        // Arrange
        var sut = new StateManager();

        // Act
        sut.IsInitialized = true;

        // Assert
        sut.IsInitialized.Should().BeTrue();
    }

    [Fact]
    public void SetGames_List_StoresReference()
    {
        // Arrange
        var sut = new StateManager();
        var games = new List<Game> { new() { Name = "Catan", TeseraId = 1, Alias = "catan", ImageUrl = "" } };

        // Act
        sut.Games = games;

        // Assert
        sut.Games.Should().BeSameAs(games);
        sut.Games.Should().HaveCount(1);
    }

    [Fact]
    public void SetAddons_List_StoresReference()
    {
        // Arrange
        var sut = new StateManager();
        var addons = new List<Game>
        {
            new Addon { Name = "Seafarers", TeseraId = 2, Alias = "seafarers", ImageUrl = "" }
        };

        // Act
        sut.Addons = addons;

        // Assert
        sut.Addons.Should().BeSameAs(addons);
        sut.Addons.Should().HaveCount(1);
    }
}
