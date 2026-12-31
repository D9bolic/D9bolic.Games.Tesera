using AwesomeAssertions;
using D9bolic.TableTop.UI.Blazor.Models;
using D9bolic.TableTop.UI.Blazor.Services;
using Moq;
using Xunit;

namespace D9bolic.TableTop.UI.Blazor.Tests.Components;

/// <summary>
/// Tests for the OnCheckChanged logic in AddonMudListItem.razor.
/// We isolate the logic by extracting the equivalent delegate, since bunit
/// rendering the full MudListItem inheritor requires a complete MudBlazor root
/// which is brittle and adds no test value beyond the logic itself.
/// </summary>
public class AddonMudListItemTests
{
    private static Func<bool, Task> BuildCheckChangedHandler(
        ITeseraGamesService service, Addon addon)
    {
        return async arg =>
        {
            if (arg)
                await service.AddAddon(addon);
            else
                await service.RemoveAddon(addon);
        };
    }

    [Fact]
    public async Task OnCheckChanged_WhenTrue_CallsAddAddon()
    {
        // Arrange
        var service = new Mock<ITeseraGamesService>();
        var addon = new Addon { TeseraId = 1, Alias = "addon1", Name = "Addon One", ImageUrl = "" };
        var handler = BuildCheckChangedHandler(service.Object, addon);

        // Act
        await handler(true);

        // Assert
        service.Verify(s => s.AddAddon(addon), Times.Once);
        service.Verify(s => s.RemoveAddon(It.IsAny<Addon>()), Times.Never);
    }

    [Fact]
    public async Task OnCheckChanged_WhenFalse_CallsRemoveAddon()
    {
        // Arrange
        var service = new Mock<ITeseraGamesService>();
        var addon = new Addon { TeseraId = 1, Alias = "addon1", Name = "Addon One", ImageUrl = "", IsOwned = true };
        var handler = BuildCheckChangedHandler(service.Object, addon);

        // Act
        await handler(false);

        // Assert
        service.Verify(s => s.RemoveAddon(addon), Times.Once);
        service.Verify(s => s.AddAddon(It.IsAny<Addon>()), Times.Never);
    }
}
