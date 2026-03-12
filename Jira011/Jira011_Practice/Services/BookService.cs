using RestSharp;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace Jira011_Practice.Services
{
    public class BookService
    {
        private readonly RestClient _client;

        public BookService(string baseUrl)
        {
            _client = new RestClient(baseUrl);
        }

        public string GenerateToken(string username, string password)
        {
            Console.WriteLine("Generating token...");
            var request = new RestRequest("/Account/v1/GenerateToken", Method.Post);
            request.AddJsonBody(new { userName = username, password = password });
            var response = _client.Execute(request);
            Console.WriteLine($"✅ Token response: {response.Content}");
            return JObject.Parse(response.Content)["token"].ToString();
        }

        public string GetUserId(string username, string password)
        {
            var request = new RestRequest("/Account/v1/Login", Method.Post);
            request.AddJsonBody(new { userName = username, password = password });
            var response = _client.Execute(request);
            return JObject.Parse(response.Content)["userId"].ToString();
        }

        public int AddBook(string token, string userId, string isbn)
        {
            var request = new RestRequest("/BookStore/v1/Books", Method.Post);
            request.AddHeader("Authorization", $"Bearer {token}");
            request.AddJsonBody(new
            {
                userId = userId,
                collectionOfIsbns = new[] { new { isbn = isbn } }
            });
            var response = _client.Execute(request);
            return (int)response.StatusCode;
        }

        public int DeleteBook(string token, string userId, string isbn)
        {
            var request = new RestRequest("/BookStore/v1/Book", Method.Delete);
            request.AddHeader("Authorization", $"Bearer {token}");
            request.AddJsonBody(new { userId = userId, isbn = isbn });
            var response = _client.Execute(request);
            return (int)response.StatusCode;
        }

        public JArray GetUserBooks(string token, string userId)
        {
            var request = new RestRequest($"/Account/v1/User/{userId}", Method.Get);
            request.AddHeader("Authorization", $"Bearer {token}");
            var response = _client.Execute(request);
            return (JArray)JObject.Parse(response.Content)["books"];
        }
    }
}
