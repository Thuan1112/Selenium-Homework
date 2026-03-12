using Jira011_Practice.Utils;

namespace Jira011_Practice.Tests
{
    [SetUpFixture]
    public class Hooks
    {
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            TestContext.Progress.WriteLine("=========> Golbal OneTimeSetup");
            ConfigurationUtils.ReadConfiguration(Path.Combine("Configurations", "appsetting.json"));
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