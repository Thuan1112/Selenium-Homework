using TechTalk.SpecFlow;
using Core.Browsers;
using Core.Utilities;
using NUnit.Framework;

namespace Jira014_practice.Tests
{
    [Binding]
    public class Hooks
    {
        [BeforeTestRun]
        public static void BeforeRun()
        {
            ExtentReportHelpers.InitReport();
        }

        [BeforeScenario]
        public void BeforeScenario()
        {
            ExtentReportHelpers.CreateTest(ScenarioContext.Current.ScenarioInfo.Title);
            BrowserFactory.CreateBrowser("chrome");
        }

        [AfterStep]
        public void AfterEachStep()
        {
            ExtentReportHelpers.LogStep(ScenarioStepContext.Current.StepInfo.Text);
        }

        [AfterScenario]
        public void AfterScenario()
        {
            var driver = BrowserFactory.GetWebDriver();
            var status = TestContext.CurrentContext.Result.Outcome.Status;

            if (status.ToString() == "Failed")
            {
                var screenshotMedia = ExtentReportHelpers.CaptureScreenShotAndAttachToExtentReport(driver, ScenarioContext.Current.ScenarioInfo.Title);
                ExtentReportHelpers.LogResult("Failed", "Step failed", screenshotMedia);

                ExtentReportHelpers.CaptureScreenShot(driver, "Hooks", ScenarioContext.Current.ScenarioInfo.Title);
            }
            else
            {
                ExtentReportHelpers.LogResult("Passed");
            }

            BrowserFactory.CleanUpWebDriver();
        }

        [AfterTestRun]
        public static void AfterRun()
        {
            ExtentReportHelpers.FlushReport();
        }
    }
}
