using Jira010_Practice.Core;
using Jira010_Practice.Utils;

namespace Jira010_Practice.Tests
{
    public class BaseTest
    
    {
        [OneTimeSetUp]
        public void CreateTestForExtendedReports()
        {
            ExtentReportHelpers.CreateTest(TestContext.CurrentContext.Test.Name);
            Console.WriteLine("Base Test One Time Set Up");
        }

        [SetUp]
        public void Setup()
        {
            BrowserFactory.CreateBrowser(ConfigurationUtils.GetConfigurationByKey("Browser"));
            ExtentReportHelpers.CreateNode(TestContext.CurrentContext.Test.Name);
            DriverUtil.MaximizeWindow();
            DriverUtil.GoToUrl(ConfigurationUtils.GetConfigurationByKey("TestURL"));
        }

        [TearDown]
        public void Teardown()
        {

            var status = TestContext.CurrentContext.Result.Outcome.Status;
            var stackTrace = string.IsNullOrEmpty(TestContext.CurrentContext.Result.StackTrace) ? "" : string.Format("{0}", TestContext.CurrentContext.Result.StackTrace);
            ExtentReportHelpers.CreateTestResult(status, stackTrace, TestContext.CurrentContext.Test.Name);
            BrowserFactory.CleanUpWebDriver();
        }
    }
}