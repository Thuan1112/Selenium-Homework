using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Model;
using OpenQA.Selenium;
using NUnit.Framework;

namespace Core.Utilities
{
    public class ExtentReportHelpers
    {
        private static ExtentReports _extent;
        [ThreadStatic] private static ExtentTest _test;

        public static void InitReport()
        {
            var reportPath = Path.Combine(Directory.GetCurrentDirectory(), "Reports", "TestReport.html");
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath)!);

            var htmlReporter = new ExtentSparkReporter(reportPath);
            _extent = new ExtentReports();
            _extent.AttachReporter(htmlReporter);
            _extent.AddSystemInfo("Browser", "Chrome");
            _extent.AddSystemInfo("Env", "Staging");
        }

        public static void CreateTest(string testName)
        {
            _test = _extent.CreateTest(testName);
        }

        public static void LogStep(string step)
        {
            _test.Info(step);
        }

        public static void LogResult(string status)
        {
            if (status == "Passed")
                _test.Pass("Test Passed");
            else
                _test.Fail("Test Failed");
        }

        public static void LogResult(string status, string message, Media media)
        {
            if (status == "Failed")
                _test.Fail(message, media);
            else
                _test.Pass(message);
        }

        public static string CaptureScreenShot(IWebDriver driver, string className, string testName)
        {
            ITakesScreenshot ts = (ITakesScreenshot)driver;
            Screenshot screenshot = ts.GetScreenshot();
            var screenshotPath = Path.Combine(Directory.GetCurrentDirectory(), ConfigurationUtils.GetConfigurationByKey("ScreenshotPath"));
            testName = testName.Replace("\"", "");
            var fileName = string.Format(@"Screenshot_{0}_{1}.png", testName, DateTime.Now.ToString("yyyyMMdd_HHmmssff"));
            Directory.CreateDirectory(screenshotPath);
            var fileLocation = string.Format(@"{0}\{1}", screenshotPath, fileName);
            screenshot.SaveAsFile(fileLocation);
            return fileLocation;
        }
        public static Media CaptureScreenShotAndAttachToExtentReport(IWebDriver driver, string screenShotName)
        {
            ITakesScreenshot ts = (ITakesScreenshot)driver;
            var screenshot = ts.GetScreenshot().AsBase64EncodedString;

            return MediaEntityBuilder
                .CreateScreenCaptureFromBase64String(screenshot, screenShotName)
                .Build();
        }

        public static void FlushReport()
        {
            _extent.Flush();
        }
    }
}