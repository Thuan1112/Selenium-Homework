using Newtonsoft.Json;
using static Service.Models.Response.CreateUserResponseModel;

namespace Service.Models.Response
{
    public class GetUserResponseModel
    {
        [JsonProperty("code")]
        public int Code { get; set; }

        [JsonProperty("meta")]
        public Meta? Meta { get; set; }

        [JsonProperty("data")]
        public List<Datum>? Data { get; set; }
    }

    public class Meta
    {
        [JsonProperty("pagination")]
        public Pagination? Pagination { get; set; }
    }

    public class Pagination
    {
        [JsonProperty("total")]
        public int Total { get; set; }

        [JsonProperty("pages")]
        public int Pages { get; set; }

        [JsonProperty("page")]
        public int Page { get; set; }

        [JsonProperty("limit")]
        public int Limit { get; set; }
    }
}