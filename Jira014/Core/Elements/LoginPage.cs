using OpenQA.Selenium;
using Core.Browsers;
using OpenQA.Selenium.Support.UI;
using Core.Utilities;


namespace Core.Elements
{
    public class LoginPage
    {
        private readonly IWebDriver _driver;

        public LoginPage()
        {
            _driver = BrowserFactory.GetWebDriver();
        }

        public void Open()
        {
            _driver.Navigate().GoToUrl("http://192.168.237.15:3000/#!/login");
        }

        public IWebElement UsernameInput => new WebDriverWait(_driver, TimeSpan.FromSeconds(10))
        .Until(driver => driver.FindElement(By.Id("username")));
        public IWebElement PasswordInput => new WebDriverWait(_driver, TimeSpan.FromSeconds(10))
        .Until(driver => driver.FindElement(By.Id("password")));

        private IWebElement LoginButton => _driver.FindElement(By.XPath("//input[@value='Login']"));

        private IWebElement _loginSucessMessage => _driver.FindElement(By.XPath("//b[contains(text(), 'Search Employee')]"));

        private WebObject _errorInvalidMessage = new WebObject(By.XPath("//div[@role='alert' and contains(text(), 'Username or Password')]"), "The Username or Password you entered is incorrect ");
        private WebObject _missingUsernameFieldMessage = new WebObject(By.XPath("//input[@id='username']/following::p[@ng-message='required'][1]"), "This is a required field");
        private WebObject _missingPasswordFieldMessage = new WebObject(By.XPath("//input[@id='password']/following::p[@ng-message='required'][1]"), "This is a required field");


        public void Login(string username, string password)
        {
            UsernameInput.Clear();
            if (!string.IsNullOrEmpty(username))
                UsernameInput.SendKeys(username);

            PasswordInput.Clear();
            if (!string.IsNullOrEmpty(password))
                PasswordInput.SendKeys(password);
        }

        public void ClickLogin()
        {
            LoginButton.Click();
        }

        public string GetMissingUsernameFieldMessage()
        {
            return _missingUsernameFieldMessage.GetText();
        }

        public string GetMissingPasswordRequiredFieldMessage()
        {
            return _missingPasswordFieldMessage.GetText();
        }


        public string GetInvalidLoginMessage()
        {
            return _errorInvalidMessage.GetText();
        }

        public bool IsLoginSuccessfull()
        {
            return _driver.Url.Contains("/login");
        }
    }
}
