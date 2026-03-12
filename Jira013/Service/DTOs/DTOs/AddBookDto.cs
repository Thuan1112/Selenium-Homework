using Newtonsoft.Json;

namespace Core.DTOs.DTOs
{
    /// <summary>
    /// The book will be added in the testing process or in the prep phase for the test
    /// </summary>
    public class AddBookDto
    {
        [JsonProperty("isbns")]
        public ICollection<string> Isbns { get; set; }
        [JsonProperty("userId")]
        public string OwnerId { get; set; }
        [JsonProperty("username")]
        public string RequestingUsername { get; set; }
        [JsonProperty("password")]
        public string RequestingPassword { get; set; }
    }
}