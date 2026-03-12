using Newtonsoft.Json;

namespace Core.DTOs.Resquests
{
    public class Isbn
    {
        [JsonProperty("isbn")]
        public string isbn { get; set; }

        public Isbn(string isbn)
        {
            this.isbn = isbn;
        }
    }
}