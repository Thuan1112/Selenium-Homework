// using Core.Utilities;
// using Core.Browsers;

// namespace Jira015.Tests
// {
//     public class BaseTest

//     {
//         [OneTimeSetUp]
//         public void CreateTestForExtendedReports()
//         {
//             ExtentReportHelpers.CreateTest(TestContext.CurrentContext.Test.Name);
//             Console.WriteLine("Base Test One Time Set Up");
//         }

//         [SetUp]
//         public void Setup()
//         {
//             BrowserFactory.CreateBrowser(ConfigurationUtils.GetConfigurationByKey("Browser"));
//             ExtentReportHelpers.CreateNode(TestContext.CurrentContext.Test.Name);
//             DriverUtil.MaximizeWindow();
//         }

//         [TearDown]
//         public void Teardown()
//         {
//             var status = TestContext.CurrentContext.Result.Outcome.Status;
//             var stackTrace = string.IsNullOrEmpty(TestContext.CurrentContext.Result.StackTrace) ? "" : string.Format("{0}", TestContext.CurrentContext.Result.StackTrace);
//             ExtentReportHelpers.CreateTestResult(status, stackTrace, TestContext.CurrentContext.Test.Name);
//             BrowserFactory.CleanUpWebDriver();
//         }
//     }
// }