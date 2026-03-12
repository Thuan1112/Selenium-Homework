using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using Core.Browsers;
using OpenQA.Selenium.Interactions;

namespace Core.Utilities
{
    public static class WebObjectExtension
    {
        private static readonly int timeout = 30;

        public static IWebElement WaitForVisibleElement(this WebObject webObject, bool ignoreStale = true)
        {
            try
            {
                var wait = new WebDriverWait(BrowserFactory.GetWebDriver(), TimeSpan.FromSeconds(timeout));

                if (ignoreStale)
                    wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));

                return wait.Until(ExpectedConditions.ElementIsVisible(webObject.By));
            }
            catch (WebDriverException ex)
            {
                throw new Exception("WebDriver session might have been closed. Check driver lifecycle.", ex);
            }
        }

        public static IReadOnlyCollection<IWebElement> WaitForElementsToBeVisible(this WebObject webObject)
        {
            var wait = new WebDriverWait(BrowserFactory.GetWebDriver(), TimeSpan.FromSeconds(timeout));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            return wait.Until(driver => driver.FindElements(webObject.By).Where(e => e.Displayed).ToList());
        }

        public static IWebElement WaitUntilClickable(this WebObject webObject)
        {
            WebDriverWait wait = new(BrowserFactory.GetWebDriver(), TimeSpan.FromSeconds(timeout));
            return wait.Until(ExpectedConditions.ElementToBeClickable(webObject.By));
        }

        // public static void Click(this WebObject webObject)
        // {
        //     WaitUntilVisible(webObject);
        //     WaitUntilClickable(webObject).Click();
        // }

        // public static void EnterText(this WebObject webObject, string text)
        // {
        //     var element = WaitUntilVisible(webObject);
        //     // element.Clear();
        //     element.SendKeys(text);
        // }

        public static string GetText(this WebObject webObject)
        {
            return WaitForVisibleElement(webObject).Text;
        }


        public static void ClickOnElement(this WebObject webObject)
        {
            var driver = BrowserFactory.GetWebDriver();
            var element = webObject.WaitUntilClickable();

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
            var element = WaitForVisibleElement(webObject);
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
            var element = webObject.WaitForVisibleElement();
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
            var input = webObject.WaitForVisibleElement();
            webObject.ScrollToElement();

            try
            {
                Actions actions = new Actions(driver);
                actions.MoveToElement(input).Click().SendKeys(text).SendKeys(Keys.Enter).Perform();
            }
            catch (Exception ex)
            {
                Console.WriteLine($" ReactSelect autocomplete failed on: {webObject.Name} - {ex.Message}");
                throw;
            }
        }


        public static string GetTextFromElement(this WebObject webObject)
        {
            var element = WaitForVisibleElement(webObject);
            return element.Text;
        }

        public static void ScrollToElement(this WebObject webObject)
        {
            var element = webObject.WaitForVisibleElement();
            IJavaScriptExecutor js = (IJavaScriptExecutor)BrowserFactory.GetWebDriver();
            js.ExecuteScript("arguments[0].scrollIntoView(true);", element);
        }
    }
}