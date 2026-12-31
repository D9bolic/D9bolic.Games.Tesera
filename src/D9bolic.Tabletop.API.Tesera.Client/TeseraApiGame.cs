using Newtonsoft.Json;

namespace D9bolic.GameLibrary.Tesera;

public class TeseraGameInfo
{
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("teseraId")]
        public int TeseraId { get; set; }

        [JsonProperty("bggId")]
        public int BggId { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("title3")]
        public string NativeTitle { get; set; }

        [JsonProperty("alias")]
        public string Alias { get; set; }

        [JsonProperty("descriptionShort")]
        public string DescriptionShort { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("modificationDateUtc")]
        public DateTime ModificationDateUtc { get; set; }

        [JsonProperty("creationDateUtc")]
        public DateTime CreationDateUtc { get; set; }

        [JsonProperty("photoUrl")]
        public string ImageUrl { get; set; }

        [JsonProperty("photoUrl2")]
        public string PhotoUrl2 { get; set; }

        [JsonProperty("year")]
        public int Year { get; set; }

        [JsonProperty("ratingUser")]
        public double RatingUser { get; set; }

        [JsonProperty("n10Rating")]
        public double N10Rating { get; set; }

        [JsonProperty("n20Rating")]
        public double N20Rating { get; set; }

        [JsonProperty("bggRating")]
        public double BggRating { get; set; }

        [JsonProperty("bggGeekRating")]
        public double BggGeekRating { get; set; }

        [JsonProperty("bggNumVotes")]
        public int BggNumVotes { get; set; }

        [JsonProperty("numVotes")]
        public int NumVotes { get; set; }

        [JsonProperty("playersMin")]
        public int PlayersMin { get; set; }

        [JsonProperty("playersMax")]
        public int PlayersMax { get; set; }

        [JsonProperty("playersMinRecommend")]
        public int PlayersMinRecommend { get; set; }

        [JsonProperty("playersMaxRecommend")]
        public int PlayersMaxRecommend { get; set; }

        [JsonProperty("playersAgeMin")]
        public int PlayersAgeMin { get; set; }

        [JsonProperty("timeToLearn")]
        public int TimeToLearn { get; set; }

        [JsonProperty("playtimeMin")]
        public int PlaytimeMin { get; set; }

        [JsonProperty("playtimeMax")]
        public int PlaytimeMax { get; set; }

        [JsonProperty("commentsTotal")]
        public int CommentsTotal { get; set; }

        [JsonProperty("commentsTotalNew")]
        public int CommentsTotalNew { get; set; }

        [JsonProperty("teseraUrl")]
        public string TeseraUrl { get; set; }

        [JsonProperty("isAddition")]
        public bool IsExtension { get; set; }
}

public class TeseraApiGame
{
    [JsonProperty("relationId")] public int RelationId { get; set; }

    [JsonProperty("creationDateUtc")] public DateTime CreationDateUtc { get; set; }

    [JsonProperty("eventDate")] public DateTime EventDate { get; set; }

    [JsonProperty("comment")] public string Comment { get; set; }

    [JsonProperty("game")] public TeseraGameInfo Info { get; set; }
}