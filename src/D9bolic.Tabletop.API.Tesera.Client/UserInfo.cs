using Newtonsoft.Json;

namespace D9bolic.GameLibrary.Tesera;

public class UserInfo
{
    [JsonProperty("authenticated")] public bool Authenticated { get; set; }

    [JsonProperty("teseraId")] public int TeseraId { get; set; }

    [JsonProperty("login")] public string Login { get; set; }

    [JsonProperty("name")] public string Name { get; set; }

    [JsonProperty("avatarUrl")] public string AvatarUrl { get; set; }

    [JsonProperty("country")] public Country Country { get; set; }

    [JsonProperty("city")] public City City { get; set; }

    [JsonProperty("unreadMessages")] public int UnreadMessages { get; set; }

    [JsonProperty("rightGroup")] public string RightGroup { get; set; }

    [JsonProperty("modificationDateUtc")] public DateTime ModificationDateUtc { get; set; }
}

public class City
{
    [JsonProperty("type")] public string Type { get; set; }

    [JsonProperty("value")] public string Value { get; set; }

    [JsonProperty("alias")] public string Alias { get; set; }

    [JsonProperty("teseraId")] public int TeseraId { get; set; }

    [JsonProperty("name")] public string Name { get; set; }

    [JsonProperty("name2")] public string Name2 { get; set; }
}

public class Country
{
    [JsonProperty("type")] public string Type { get; set; }

    [JsonProperty("value")] public string Value { get; set; }

    [JsonProperty("alias")] public string Alias { get; set; }

    [JsonProperty("teseraId")] public int TeseraId { get; set; }

    [JsonProperty("name")] public string Name { get; set; }

    [JsonProperty("name2")] public string Name2 { get; set; }
}