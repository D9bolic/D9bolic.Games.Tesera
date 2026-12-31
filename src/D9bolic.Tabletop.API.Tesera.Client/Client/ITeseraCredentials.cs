using Newtonsoft.Json;

namespace D9bolic.GameLibrary.Tesera.Client;

public interface ITeseraCredentials
{
    [JsonProperty("login")]
    public string Login { get; }

    [JsonProperty("password")]
    public string Password { get; }
    
    [JsonProperty("ipAddress")]
    public string IpAddress { get; }
}