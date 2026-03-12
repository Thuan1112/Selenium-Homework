using Newtonsoft.Json;

namespace Core.DTOs.Resquests
{
    public class AddBookRequest
    {
        public AddBookRequest(string userId, string isbn)
        {
            this.userId = userId;
            collectionOfIsbns = new Isbn[]{new Isbn(isbn)};
        }
        public AddBookRequest(string userId, ICollection<string> isbns)
        {
            this.userId = userId;
            collectionOfIsbns = isbns.Select(isbn=>new Isbn(isbn)).ToArray();
        }
        [JsonProperty("userId")]
        public string userId { get; set; }
        [JsonProperty("collectionOfIsbns")]
        public Isbn[] collectionOfIsbns { get; set; }
    }
}