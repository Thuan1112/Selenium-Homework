using Core.Browsers;

namespace Core.Utilities
{
    public class DriverUtil
    {
        public static void GoToUrl(string url)
        {
            BrowserFactory.GetWebDriver().Navigate().GoToUrl(url);
        }

        public static void MaximizeWindow()
        {
            BrowserFactory.GetWebDriver().Manage().Window.Maximize();
        }

        public static void CloseBrowser()
        {
            BrowserFactory.GetWebDriver().Quit();
        }
    }
}
