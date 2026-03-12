using Newtonsoft.Json;

namespace Core.DTOs.DTOs
{
    public class DeleteBookDto
    {
        [JsonProperty("isbn")]
        public string Isbn { get; set; }
        [JsonProperty("userId")]
        public string OwnerId { get; set; }
        [JsonProperty("username")]
        public string RequestingUsername { get; set; }
        [JsonProperty("password")]
        public string RequestingPassword { get; set; }
    }
}