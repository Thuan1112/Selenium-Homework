using Newtonsoft.Json;

namespace Service.DTOs.DTOs
{
    public class ReplaceBookDataDto
    {
        [JsonProperty("oldIsbn")]
        public string Isbn { get; set; }
        [JsonProperty("newIsbn")]
        public string NewIsbn { get; set; }
        [JsonProperty("userId")]
        public string OwnerId { get; set; }
        [JsonProperty("username")]
        public string RequestingUsername { get; set; }
        [JsonProperty("password")]
        public string RequestingPassword { get; set; }
    }
}