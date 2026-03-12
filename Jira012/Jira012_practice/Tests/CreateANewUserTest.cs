using AventStack.ExtentReports;
using Core.Utilities;
using FluentAssertions;
using FluentAssertions.Execution;
using Service.Constants;
using Service.Services;
using Service.Models.Request;

namespace Jira012_practice.Tests
{
    public class CreateANewUserTest : BaseTest
    {
        [Test]
        public async Task CreateUser_ShouldReturnValidResponse()
        {
            var user = new UserRequestModel
            {
                Name = "Test User",
                Email = $"test_{Guid.NewGuid()}@mail.com",
                Gender = "Male",
                Status = "Active"
            };

            var response = await UserService.CreateANewUser(user);
            var schemaPath = FileConstant.CreateUserSchema.GetAbsolutePath();

            using (new AssertionScope())
            {
                await response.VerifySchema(schemaPath);
                response.VerifyStatusCodeOk();
            }
        }

    }
}