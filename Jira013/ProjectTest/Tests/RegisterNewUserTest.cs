using System.Net;
using Newtonsoft.Json;
using NUnit.Framework;
using RestSharp;

namespace Test.Tests
{
    public class RegisterNewUserTest
    {
        private const string BaseUrl = "https://demoqa.com";
        private const string RegisterEndpoint = "/Account/v1/User";

        private string _username = "SalmonAuto_" + Guid.NewGuid().ToString("N").Substring(0, 6);
        private string _password = "Auto@123";

        [Test]
        public async Task RegisterNewUserAndPrintId()
        {
            var client = new RestClient(BaseUrl);

            var request = new RestRequest(RegisterEndpoint, Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddJsonBody(new
            {
                userName = _username,
                password = _password
            });

            var response = await client.ExecuteAsync(request);

            Console.WriteLine("Status Code: " + response.StatusCode);
            Console.WriteLine("Response: " + response.Content);

            if (response.StatusCode == HttpStatusCode.Created)
            {
                dynamic data = JsonConvert.DeserializeObject(response.Content);
                string userId = data.userID;
                Console.WriteLine("Created User ID: " + userId);
            }
            else if (response.StatusCode == HttpStatusCode.BadRequest &&
                     response.Content.Contains("User exists!"))
            {
                Console.WriteLine("User already exists! You can try logging in to get the user ID.");
            }
            else
            {
                Console.WriteLine("Registration failed.");
            }
        }
    }
}
