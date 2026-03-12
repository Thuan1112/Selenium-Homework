using System.Net;

using Core.Client;
using Core.DTOs.Response;
using Core.DTOs.Resquests;
using Service.DTOs.Response;

using RestSharp;

using Service.Const;

namespace Service.Services
{
    public class AccountService
    {
        private ApiClient _client;

        public AccountService(ApiClient client)
        {
            _client = client;
        }

        public async Task<RestResponse<TokenResponseDto>> GenerateTokenAsync(string username, string password)
        {
            TokenRequest tokenRequest = new()
            {
                Username = username,
                Password = password
            };
            return await _client.CreateRequest(ApiConst.GEN_JWT_TOKEN_API)
                .AddHeader("accept", ContentType.Json)
                .AddContentType(ContentType.Json)
                .AddJsonBody(tokenRequest)
                // .ExecutePostAsync<TokenResponse>();
                .ExecutePostAsync<TokenResponseDto>();
        }

        public async Task<RestResponse<TokenResponseDto>> TryHardGenerateTokenAsync(string username, string password, int allowedAttempts = 5)
        {
            int count = 1;
            RestResponse<TokenResponseDto> response = null;
            while (count <= allowedAttempts)
            {
                response = await GenerateTokenAsync(username, password);
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    return response;
                }
                else
                {
                    Thread.Sleep(4000);
                    count++;
                }
            }
            throw new Exception("Cant get token from API: " + response.Content);
        }

        public async Task<RestResponse<bool>> AuthorizeTokenAsync(string token)
        {
            return await _client.CreateRequest(ApiConst.AUTHORIZE_API)
                .AddHeader("accept", ContentType.Json)
                .AddAuthorizationHeader("Bearer " + token)
                .ExecuteGetAsync<bool>();
        }

        public async Task<RestResponse<GetUserResponseDto>> GetUserByIdAsync(string userId, string token)
        {
            return await _client.CreateRequest(ApiConst.GET_USER_DETAL_API(userId.Trim()))
                .AddHeader("accept", ContentType.Json)
                .AddAuthorizationHeader("Bearer " + token)
                .ExecuteGetAsync<GetUserResponseDto>();
        }
    }
}