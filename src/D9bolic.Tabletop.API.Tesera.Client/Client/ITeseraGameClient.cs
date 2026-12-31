using System.Net.Http.Json;
using Newtonsoft.Json;
using RestEase;

namespace D9bolic.GameLibrary.Tesera.Client;

[BaseAddress("http://api.tesera.ru")]
public interface ITeseraGameClient
{
    [Get("/collections/base/{type}")]
    Task<TeseraApiGame[]> GetCollection([Path] string type, [Query] string gamesType, [Query] int offset,
        [Query] int limit);

    [Post("/collections/base/{type}")]
    Task AddToCollection([Path] string type, [Body] NewCollectionGame collectionGame);

    [Delete("/collections/base/{type}/{alias}")]
    Task RemoveFromCollection([Path] string type, [Path] string alias);

    [Get("/games/{alias}")]
    Task<TeseraApiGame> GetGame([Path] string alias);

    [Get("/search")]
    Task<TeseraSearchInfo[]> Search([Query] string query, [Query] int limit);

    [Get("/games/{alias}/related/{type}")]
    Task<TeseraGameInfo[]> GetRelatedGames([Path] string alias, [Path] string type, [Query] int offset,
        [Query] int limit);
}

public class TeseraGameClient : ITeseraGameClient
{
    private const string BaseAddress = "https://api.tesera.ru";
    private readonly Lazy<Task<string>> tokenFactory;
    private readonly HttpClient _client = new HttpClient
    {
        // Prevent indefinite hangs when api.tesera.ru is unreachable from the host network
        Timeout = TimeSpan.FromSeconds(15)
    };

    public TeseraGameClient(ITeseraAccountClient accountClient, ITeseraCredentials credentials)
    {
        tokenFactory = new(async () => (await accountClient.SignIn(credentials)).Token);
    }

    public async Task<TeseraApiGame[]> GetCollection(string type, string gamesType, int offset, int limit)
    {
        var request = new HttpRequestMessage
        {
            RequestUri =
                new Uri(
                    $"{BaseAddress}/collections/base/own?gamesType={gamesType}&offset={offset}&limit={limit}"),
            Method = HttpMethod.Get,
            Headers =
            {
                {
                    "Authorization",
                    $"Bearer {await tokenFactory.Value}" 
                }
            }
        };
        var response = await _client.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(response.StatusCode.ToString());
        }

        var content = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<TeseraApiGame[]>(content);
    }

    public async Task AddToCollection(string type, NewCollectionGame collectionGame)
    {
        var request = new HttpRequestMessage
        {
            RequestUri =
                new Uri(
                    $"{BaseAddress}/collections/base/{type}"),
            Method = HttpMethod.Post,
            Headers =
            {
                {
                    "Authorization",
                    $"Bearer {await tokenFactory.Value}" 
                }
            }
        };
        request.Content = JsonContent.Create(collectionGame);
        var response = await _client.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(response.StatusCode.ToString());
        }
    }

    public async Task RemoveFromCollection(string type, string alias)
    {
        var request = new HttpRequestMessage
        {
            RequestUri =
                new Uri(
                    $"{BaseAddress}/collections/base/{type}/{alias}"),
            Method = HttpMethod.Delete,
            Headers =
            {
                {
                    "Authorization",
                    $"Bearer {await tokenFactory.Value}" 
                }
            }
        };
        var response = await _client.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(response.StatusCode.ToString());
        }
    }

    public async Task<TeseraApiGame> GetGame(string alias)
    {
        var request = new HttpRequestMessage
        {
            RequestUri =
                new Uri(
                    $"{BaseAddress}/games/{alias}"),
            Method = HttpMethod.Get,
            Headers =
            {
                {
                    "Authorization",
                    $"Bearer {await tokenFactory.Value}" 
                }
            }
        };
        var response = await _client.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
           throw new InvalidOperationException(response.StatusCode.ToString());
        }

        var content = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<TeseraApiGame>(content);
    }

    public async Task<TeseraSearchInfo[]> Search(string query, int limit)
    {
        var request = new HttpRequestMessage
        {
            RequestUri =
                new Uri(
                    $"{BaseAddress}/search?query={query}&limit={limit}"),
            Method = HttpMethod.Get,
            Headers =
            {
                {
                    "Authorization",
                    $"Bearer {await tokenFactory.Value}" 
                }
            }
        };
        var response = await _client.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(response.StatusCode.ToString());
        }

        var content = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<TeseraSearchInfo[]>(content);
    }

    public async Task<TeseraGameInfo[]> GetRelatedGames(string alias, string type, int offset, int limit)
    {
        var request = new HttpRequestMessage
        {
            RequestUri =
                new Uri(
                    $"{BaseAddress}/games/{alias}/related/{type}"),
            Method = HttpMethod.Get,
            Headers =
            {
                {
                    "Authorization",
                    $"Bearer {await tokenFactory.Value}" 
                }
            }
        };
        var response = await _client.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(response.StatusCode.ToString());
        }

        var content = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<TeseraGameInfo[]>(content);
    }
}