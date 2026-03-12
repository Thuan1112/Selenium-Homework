using SeleniumExtras.WaitHelpers;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Jira010_Practice.Utils;


namespace Jira010_Practice.Core
{
    public static class WebObjectExtension
    {
        static int timeout = int.Parse(ConfigurationUtils.GetSectionValue("WebDriver", "WaitTimeout"));

        public static IWebElement WaitForElementtoBeVisible(this WebObject webObject)
        {
            var Wait = new WebDriverWait(BrowserFactory.GetWebDriver(), TimeSpan.FromSeconds(timeout));
            Wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            return Wait.Until(ExpectedConditions.ElementIsVisible(webObject.By));
        }

        public static IWebElement WaitForElementtoBeClickable(this WebObject webObject)
        {
            var Wait = new WebDriverWait(BrowserFactory.GetWebDriver(), TimeSpan.FromSeconds(timeout));
            Wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            return Wait.Until(ExpectedConditions.ElementToBeClickable(webObject.By));
        }

        public static bool IsElementDisplayed(this WebObject webObject)
        {
            var Wait = new WebDriverWait(BrowserFactory.GetWebDriver(), TimeSpan.FromSeconds(timeout));
            Wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            return Wait.Until(ExpectedConditions.ElementIsVisible(webObject.By)).Displayed;
        }

        public static void ClickOnElement(this WebObject webObject)
        {
            var element = WaitForElementtoBeClickable(webObject);
            Console.WriteLine($"Clicking on: {webObject.Name}");
            element.Click();
        }

        public static void EnterText(this WebObject webObject, string text)
        {
            var element = WaitForElementtoBeVisible(webObject);
            element.Clear();
            Console.WriteLine($"Clicking on: {text} to element: " + webObject.Name);
            element.SendKeys(text);
        }

        public static void SelectByText(this WebObject webObject, string text)
        {
            var element = webObject.WaitForElementtoBeVisible();
            var selectElement = new SelectElement(element);
            foreach (var opt in selectElement.Options)
            {
                if (opt.Text.Trim().ToLower().Contains(text.Trim().ToLower()))
                {
                    opt.Click();
                    return;
                }
            }
            selectElement.SelectByText(text.Trim());
        }
        public static string GetTextFromElement(this WebObject webObject)
        {
            var element = WaitForElementtoBeVisible(webObject);
            return element.Text;
        }
    }
}