using AwesomeAssertions;
using D9bolic.GameLibrary.Tesera;
using D9bolic.GameLibrary.Tesera.Client;
using D9bolic.TableTop.UI.Blazor.Services;
using Moq;
using Moq.AutoMock;
using Xunit;

namespace D9bolic.TableTop.UI.Blazor.Tests.Services;

public class TeseraAuthorizationServiceTests
{
    [Fact]
    public async Task GetToken_CallsSignIn_ReturnsBearerPrefixedToken()
    {
        // Arrange
        var mocker = new AutoMocker();
        var sut = mocker.CreateInstance<TeseraAuthorizationService>();

        Mock.Get(mocker.Get<ITeseraAccountClient>())
            .Setup(c => c.SignIn(It.IsAny<ITeseraCredentials>()))
            .ReturnsAsync(new AuthResponse { Token = "abc123" });

        // Act
        var token = await sut.GetToken();

        // Assert
        token.Should().Be("Bearer abc123");
    }

    [Fact]
    public async Task GetToken_InvokesSignInOnce()
    {
        // Arrange
        var mocker = new AutoMocker();
        var sut = mocker.CreateInstance<TeseraAuthorizationService>();

        Mock.Get(mocker.Get<ITeseraAccountClient>())
            .Setup(c => c.SignIn(It.IsAny<ITeseraCredentials>()))
            .ReturnsAsync(new AuthResponse { Token = "t" });

        // Act
        await sut.GetToken();

        // Assert
        Mock.Get(mocker.Get<ITeseraAccountClient>())
            .Verify(c => c.SignIn(It.IsAny<ITeseraCredentials>()), Times.Once);
    }

    [Fact]
    public async Task GetUserInfo_ReturnsTokenAndTeseraId()
    {
        // Arrange
        var mocker = new AutoMocker();
        var sut = mocker.CreateInstance<TeseraAuthorizationService>();

        Mock.Get(mocker.Get<ITeseraAccountClient>())
            .Setup(c => c.SignIn(It.IsAny<ITeseraCredentials>()))
            .ReturnsAsync(new AuthResponse { Token = "mytoken" });

        Mock.Get(mocker.Get<ITeseraAccountClient>())
            .Setup(c => c.GetUserInfo("Bearer mytoken"))
            .ReturnsAsync(new UserInfo { TeseraId = 42 });

        // Act
        var (token, id) = await sut.GetUserInfo();

        // Assert
        token.Should().Be("Bearer mytoken");
        id.Should().Be(42);
    }

    [Fact]
    public async Task GetUserInfo_PassesBearerTokenToGetUserInfo()
    {
        // Arrange
        var mocker = new AutoMocker();
        var sut = mocker.CreateInstance<TeseraAuthorizationService>();

        Mock.Get(mocker.Get<ITeseraAccountClient>())
            .Setup(c => c.SignIn(It.IsAny<ITeseraCredentials>()))
            .ReturnsAsync(new AuthResponse { Token = "xyz" });

        Mock.Get(mocker.Get<ITeseraAccountClient>())
            .Setup(c => c.GetUserInfo(It.IsAny<string>()))
            .ReturnsAsync(new UserInfo { TeseraId = 99 });

        // Act
        await sut.GetUserInfo();

        // Assert
        Mock.Get(mocker.Get<ITeseraAccountClient>())
            .Verify(c => c.GetUserInfo("Bearer xyz"), Times.Once);
    }
}
