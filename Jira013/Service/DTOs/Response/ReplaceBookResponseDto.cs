using Newtonsoft.Json;

using Service.DTOs.DTOs;

namespace Service.DTOs.Response
{
    public class ReplaceBookResponseDto
    {
        [JsonProperty("userId")]
        public string UserId { get; set; }
        [JsonProperty("username")]
        public string Username { get; set; }
        [JsonProperty("books")]
        public ICollection<BookDto> Books{ get; set; }
    }
}