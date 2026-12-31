using Newtonsoft.Json;

namespace D9bolic.GameLibrary.Tesera;

public class AuthResponse
{
    [JsonProperty("id")]
    public string Id { get; set; }

    [JsonProperty("token")]
    public string Token { get; set; }

    [JsonProperty("expiresMin")]
    public int ExpiresMin { get; set; }
}