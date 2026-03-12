using Core.DTOs.Resquests;

using Newtonsoft.Json;

namespace Core.DTOs.Response
{
    public class AddBookResponseDto
    {
        [JsonProperty("collectionOfIsbns")]
        public Isbn[] CollectionOfIsbns { get; set; }
    }
}