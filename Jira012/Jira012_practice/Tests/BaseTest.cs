using Core.API;
using Core.Shared;
using Core.Utilities;
using FluentAssertions;
using Newtonsoft.Json;
using NUnit.Framework;
using Jira012_practice.Extensions;
using Jira012_practice.Models;
using Service.Services;

namespace Jira012_practice.Tests
{
    public class BaseTest
    {
        protected APIClient ApiClient;
        protected UserService UserService;

        public BaseTest()
        {
            var tokenPath = "Resources/Account/token.json";
            var data = JsonUtil.ReadJsonFile<Account>(tokenPath);
            var token = data["defaultaccount"].Token;

            ApiClient = new APIClient(ConfigurationUtils.GetConfigurationByKey("application:apibaseurl"))
                .SetJwtAuthenticator(token);
            UserService = new UserService(ApiClient);

            ExtentReportHelpers.CreateTest(TestContext.CurrentContext.Test.ClassName);
        }

        [SetUp]
        public void Setup()
        {
            ExtentReportHelpers.CreateNode(TestContext.CurrentContext.Test.Name);
        }

        [TearDown]
        public void TearDown()
        {
            DataStorage.ClearData();
            var status = TestContext.CurrentContext.Result.Outcome.Status;
            var stack = TestContext.CurrentContext.Result.StackTrace;
            ExtentReportHelpers.CreateTestResult(status.ToCoreStatus(), stack ?? string.Empty, TestContext.CurrentContext.Test.Name);
        }
    }
}
