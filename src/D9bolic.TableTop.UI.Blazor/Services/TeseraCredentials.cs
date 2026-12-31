using D9bolic.GameLibrary.Tesera.Client;
using D9bolic.Generator.Configuration.Sources.Environment;

namespace D9bolic.TableTop.UI.Blazor.Services;

public interface IBoardGamesGeekSettings
{
    [EnvironmentVariable("Bgg.Login")]
    string Login { get; }

    [EnvironmentVariable("Bgg.Password")]
    string Password { get; }
}

public interface ITeseraSettings
{
    [EnvironmentVariable("Tesera.Login")]
    string Login { get; }

    [EnvironmentVariable("Tesera.Password")]
    string Password { get; }
}

public class TeseraCredentials : ITeseraCredentials
{
    private readonly ITeseraSettings _teseraSettings;

    public TeseraCredentials(ITeseraSettings teseraSettings)
    {
        _teseraSettings = teseraSettings;
    }

    public string Login => _teseraSettings.Login;

    public string Password => _teseraSettings.Password;

    public string IpAddress { get; }
}