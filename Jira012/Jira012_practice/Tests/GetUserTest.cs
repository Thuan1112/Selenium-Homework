using FluentAssertions;
using FluentAssertions.Execution;
using Service.Constants;
using Core.Utilities;

namespace Jira012_practice.Tests
{
    public class GetUserTest : BaseTest
    {
        [Test]
        public async Task GetUsers_ShouldReturnValidStructure()
        {
            var response = await UserService.GetUser();
            var schemaPath = FileConstant.GetUserSchema.GetAbsolutePath();

            using (new AssertionScope())
            {
                await response.VerifySchema(schemaPath);
                response.VerifyStatusCodeOk();
            }
        }
    }
}