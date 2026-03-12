using Core.Shared;
using Core.Utilities;
using NUnit.Framework;

namespace Jira012_practice.Tests
{
    [SetUpFixture]
    public class Hook
    {
        [OneTimeSetUp]
        public void GlobalSetup()
        {
            ConfigurationUtils.ReadConfiguration("appsetting.json");
            DataStorage.InitStorage();

            var reportDir = Path.Combine(Directory.GetCurrentDirectory(), "Reports");
            Directory.CreateDirectory(reportDir);
            var reportPath = Path.Combine(reportDir, "TestReport.html");
            ExtentReportHelpers.InitializeReport(reportPath);
        }

        [OneTimeTearDown]
        public void GlobalTearDown()
        {
            ExtentReportHelpers.Flush();
        }
    }
}