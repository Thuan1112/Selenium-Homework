using System.Net;
using FluentAssertions;
using Test.DataProvider;
using Test.Core.Extensions;

namespace Test.Tests
{
    public class GetUserDetailTest : BaseTest
    {
        [Test]
        [Category("getuser"), Category("success")]
        public async Task GetUserDetail_Success()
        {
            var dto = AccountDataProvider.CorrectAccount();
            var token = await GetToken(dto.Username, dto.Password);
            var response = await AccountService.GetUserByIdAsync(dto.UserId, token);

            response.VerifyStatusCodeOk();
            response.Data.Should().NotBeNull();
            response.Data.UserId.Should().Be(dto.UserId);
            response.Data.Username.Should().Be(dto.Username);
        }

        [Test]
        [Category("getuser"), Category("fail")]
        public async Task GetUserDetail_InvalidUserId()
        {
            var dto = AccountDataProvider.CorrectAccount();
            var token = await GetToken(dto.Username, dto.Password);

            var response = await AccountService.GetUserByIdAsync("-1", token);
            response.StatusCode.Should().BeOneOf(HttpStatusCode.NotFound, HttpStatusCode.Unauthorized);
        }
    }
}
