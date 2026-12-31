using RestEase;

namespace D9bolic.GameLibrary.Tesera.Client;

[BaseAddress("https://api.tesera.ru")]
public interface ITeseraAccountClient
{
    [Post("/auth/login")]
    Task<AuthResponse> SignIn([Body]ITeseraCredentials credentials);
    
    [Get("/auth/info")]
    Task<UserInfo> GetUserInfo([Header("Authorization")] string token);
}