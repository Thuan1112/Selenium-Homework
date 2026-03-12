using Core.API;
using RestSharp;
using Service.Models.Request;
using Service.Models.Response;
using Service.Constants;

namespace Service.Services
{
    public class UserService
    {
        private readonly APIClient _client;
        public UserService(APIClient apiClient)
        {
            _client = apiClient;
        }

        public async Task<RestResponse<CreateUserResponseModel>> CreateANewUser(UserRequestModel request)
        {
            return await _client.CreateRequest(APIConstant.CreateUserEndpoint)
                .AddHeader("Content-Type", "application/json")
                .AddHeader("Accept", "application/json")
                .AddBody(request)
                .ExecutePostAsync<CreateUserResponseModel>();
        }

        public async Task<RestResponse<GetUserResponseModel>> GetUser()
        {
            return await _client.CreateRequest(APIConstant.GetUserEndpoint)
                .AddHeader("Content-Type", "application/json")
                .AddHeader("Accept", "application/json")
                .ExecuteGetAsync<GetUserResponseModel>();
        }
    }
}