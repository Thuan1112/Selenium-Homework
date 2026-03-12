using Core.Reports;
using Core.ShareData;
using Core.Utils;

namespace Test.Tests
{
    [SetUpFixture]
    public class Hooks
    {
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            ConfigurationUtils.ReadConfiguration("Configurations\\appsettings.json");
            DataStorage.InitData();
            if (ConfigurationUtils.GetConfigurationByKey("Report") == "true")
            {
                var reportPaths = new string[]{
                Directory.GetCurrentDirectory()+"\\TestResults\\Latest-test.html",
                Directory.GetCurrentDirectory()+$"\\TestResults\\Test-{DateTime.Now.ToString("yyyyMMdd HHmmss")}.html"};
                ExtentReportHelper.InitualizeReport(reportPaths);
            }
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            DataStorage.ClearData();
            if (ConfigurationUtils.GetConfigurationByKey("Report") == "true")
            {
                ExtentReportHelper.Flush();
            }
        }
    }
}