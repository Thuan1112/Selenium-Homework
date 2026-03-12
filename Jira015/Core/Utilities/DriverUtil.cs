using Core.Browsers;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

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

        public static IAlert? WaitForAlert(int timeoutInSeconds = 5)
        {
            try
            {
                WebDriverWait wait = new WebDriverWait(BrowserFactory.GetWebDriver(), TimeSpan.FromSeconds(timeoutInSeconds));
                return wait.Until(driver =>
                {
                    try
                    {
                        return driver.SwitchTo().Alert();
                    }
                    catch (NoAlertPresentException)
                    {
                        return null;
                    }
                });
            }
            catch (WebDriverTimeoutException)
            {
                return null;
            }
        }
    }
}
