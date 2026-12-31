using D9bolic.GameLibrary.Tesera.Client;

namespace D9bolic.TableTop.UI.Blazor.Services;

public interface ITeseraAuthorizationService
{
    Task<(string Token, int TeseraId)> GetUserInfo();

    Task<string> GetToken();
}

public class TeseraAuthorizationService : ITeseraAuthorizationService
{
    private ITeseraCredentials _credentials;
    private ITeseraAccountClient _accountClient;

    public TeseraAuthorizationService(ITeseraCredentials credentials, ITeseraAccountClient accountClient)
    {
        _credentials = credentials;
        _accountClient = accountClient;
    }

    public async Task<(string Token, int TeseraId)> GetUserInfo()
    {
        var token = await GetToken();
        var info = await _accountClient.GetUserInfo(token);
        return new(token, info.TeseraId);
    }

    public async Task<string> GetToken()
    {
        var result = await _accountClient.SignIn(_credentials);
        return $"Bearer {result.Token}";
    }
}