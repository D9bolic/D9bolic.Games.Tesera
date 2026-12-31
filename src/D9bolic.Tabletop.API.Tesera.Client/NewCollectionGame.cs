using Newtonsoft.Json;

namespace D9bolic.GameLibrary.Tesera;

public class NewCollectionGame
{
    [JsonProperty("comment")]
    public string? Comment { get; set; }

    [JsonProperty("alias")]
    public string Alias { get; set; }

    [JsonProperty("eventDate")]
    public DateTime? EventDate { get; set; }
}