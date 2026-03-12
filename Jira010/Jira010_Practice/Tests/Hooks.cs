using Jira010_Practice.Utils;

namespace Jira010_Practice.Tests
{
    [SetUpFixture]
    public class Hooks
    {
        [OneTimeSetUp]

        public void OneTimeSetUp()
        {
            TestContext.Progress.WriteLine("=========> Golbal OneTimeSetup");
            ConfigurationUtils.ReadConfiguration("Configurations\\appsetting.json");
            ExtentReportHelpers.InitializeReport(Directory.GetCurrentDirectory() + "\\TestResults\\index.html");
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            TestContext.Progress.WriteLine("=========> Golbal OneTimeTearDown");
            ExtentReportHelpers.Flush();
        }
    }
}