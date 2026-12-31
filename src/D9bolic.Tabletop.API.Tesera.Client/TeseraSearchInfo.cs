using Newtonsoft.Json;

namespace D9bolic.GameLibrary.Tesera.Client;

public class TeseraSearchInfo
{
    [JsonProperty("type")] public string Type { get; set; }

    [JsonProperty("value")] public string Value { get; set; }

    [JsonProperty("alias")] public string Alias { get; set; }

    [JsonProperty("id")] public int Id { get; set; }

    [JsonProperty("teseraId")] public int TeseraId { get; set; }

    [JsonProperty("title")] public string Title { get; set; }

    [JsonProperty("title2")] public string NativeTitle { get; set; }

    [JsonProperty("photoUrl")] public string ImageUrl { get; set; }
}