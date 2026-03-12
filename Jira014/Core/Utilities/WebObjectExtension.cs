using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using Core.Browsers;

namespace Core.Utilities
{
    public static class WebObjectExtension
    {
        private static readonly int timeout = 30;

        public static IWebElement WaitUntilVisible(this WebObject webObject)
        {

            try
            {
                WebDriverWait wait = new(BrowserFactory.GetWebDriver(), TimeSpan.FromSeconds(timeout));
                return wait.Until(ExpectedConditions.ElementIsVisible(webObject.By));
            }
            catch (WebDriverException ex)
            {
                throw new Exception("WebDriver session might have been closed. Check driver lifecycle.", ex);
            }
        }

        public static IWebElement WaitUntilClickable(this WebObject webObject)
        {
            WebDriverWait wait = new(BrowserFactory.GetWebDriver(), TimeSpan.FromSeconds(timeout));
            return wait.Until(ExpectedConditions.ElementToBeClickable(webObject.By));
        }

        public static void Click(this WebObject webObject)
        {
            WaitUntilVisible(webObject);
            WaitUntilClickable(webObject).Click();
        }

        public static void EnterText(this WebObject webObject, string text)
        {
            var element = WaitUntilVisible(webObject);
            // element.Clear();
            element.SendKeys(text);
        }

        public static string GetText(this WebObject webObject)
        {
            return WaitUntilVisible(webObject).Text;
        }
    }
}