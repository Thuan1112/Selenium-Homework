using Newtonsoft.Json;

namespace Service.Models.Response
{
    public class CreateUserResponseModel
    {
        public class Datum
        {
            [JsonProperty("id")]
            public int Id { get; set; }

            [JsonProperty("name")]
            public required string Name { get; set; }

            [JsonProperty("email")]
            public required string Email { get; set; }

            [JsonProperty("gender")]
            public required string Gender { get; set; }

            [JsonProperty("status")]
            public required string Status { get; set; }

            [JsonProperty("created_at")]
            public DateTime CreatedAt { get; set; }

            [JsonProperty("updated_at")]
            public DateTime UpdatedAt { get; set; }
        }

        public class CreateUserResponseDto
        {
            [JsonProperty("code")]
            public int Code { get; set; }

            [JsonProperty("meta")]
            public object? Meta { get; set; }

            [JsonProperty("data")]
            public required Datum Data { get; set; }
        }
    }
}