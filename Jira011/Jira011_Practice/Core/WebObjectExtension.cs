using SeleniumExtras.WaitHelpers;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Jira011_Practice.Utils;
using OpenQA.Selenium.Interactions;


namespace Jira011_Practice.Core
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

        public static IReadOnlyCollection<IWebElement> WaitForElementsToBeVisible(this WebObject webObject)
        {
            var wait = new WebDriverWait(BrowserFactory.GetWebDriver(), TimeSpan.FromSeconds(timeout));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            return wait.Until(driver => driver.FindElements(webObject.By).Where(e => e.Displayed).ToList());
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
            var driver = BrowserFactory.GetWebDriver();
            var element = webObject.WaitForElementtoBeClickable();

            try
            {
                element.Click();
            }
            catch (ElementClickInterceptedException)
            {
                Console.WriteLine($"Element click intercepted on {webObject.Name}, using JS fallback");
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].scrollIntoView(true);", element);
                js.ExecuteScript("arguments[0].click();", element);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Click failed on {webObject.Name}: {ex.Message}");
                throw;
            }
        }


        public static void EnterText(this WebObject webObject, string text)
        {
            var element = WaitForElementtoBeVisible(webObject);
            webObject.ScrollToElement();
            element.Clear();
            Console.WriteLine($"Clicking on: {text} to element: " + webObject.Name);
            element.SendKeys(text);
        }

        public static void EnterAutoCompleteText(this WebObject webObject, string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine($"Skipped autocomplete field {webObject.Name} because text is null or empty");
                return;
            }

            var driver = BrowserFactory.GetWebDriver();
            var element = webObject.WaitForElementtoBeVisible();
            webObject.ScrollToElement();

            try
            {
                element.Click();
                element.SendKeys(text);

                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
                wait.Until(d => d.FindElements(By.CssSelector(".subjects-auto-complete__menu")).Any());

                element.SendKeys(Keys.Enter);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"AutoComplete failed on {webObject.Name}: {ex.Message}");
                throw;
            }
        }

        public static void EnterReactSelectText(this WebObject webObject, string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;

            var driver = BrowserFactory.GetWebDriver();
            var input = webObject.WaitForElementtoBeVisible();
            webObject.ScrollToElement();

            try
            {
                Actions actions = new Actions(driver);
                actions.MoveToElement(input).Click().SendKeys(text).SendKeys(Keys.Enter).Perform();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ReactSelect autocomplete failed on: {webObject.Name} - {ex.Message}");
                throw;
            }
        }


        public static string GetTextFromElement(this WebObject webObject)
        {
            var element = WaitForElementtoBeVisible(webObject);
            return element.Text;
        }

        public static void ScrollToElement(this WebObject webObject)
        {
            var element = webObject.WaitForElementtoBeVisible();
            IJavaScriptExecutor js = (IJavaScriptExecutor)BrowserFactory.GetWebDriver();
            js.ExecuteScript("arguments[0].scrollIntoView(true);", element);
        }
    }
}