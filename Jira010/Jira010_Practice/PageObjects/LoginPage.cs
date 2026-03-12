using OpenQA.Selenium;
using Jira010_Practice.Core;

namespace Jira010_Practice.PageObjects
{
    public class LoginPage : BasePage
    {
        private WebObject _userNameInput = new WebObject(By.Id("username"), "UserName Input");
        private WebObject _passwordInput = new WebObject(By.Id("password"), "Password Input");

        private WebObject _loginButton = new WebObject(By.XPath("//input[@value='Login']"), "Login Button");

        private WebObject _errorInvalidMessage = new WebObject(By.XPath("//form//div[contains(@class, 'alert')]"), "Invalid Login Message");

        private WebObject _missingUsernameFieldMessage = new WebObject(By.XPath("//input[@id='username']/following::p[@ng-message='required'][1]"), "Missing Username Field Message");
        private WebObject _missingPasswordFieldMessage = new WebObject(By.XPath("//input[@id='password']/following::p[@ng-message='required'][1]"), "Missing Password Field Message");


        public LoginPage() { }

        public void ClickLoginButton(string userName, string password)
        {
            _userNameInput.EnterText(userName);
            _passwordInput.EnterText(password);
            _loginButton.ClickOnElement();
        }

        public string GetMissingUsernameFieldMessage()
        {
            return _missingUsernameFieldMessage.GetTextFromElement();
        }

        public string GetMissingPasswordRequiredFieldMessage()
        {
            return _missingPasswordFieldMessage.GetTextFromElement();
        }


        public string GetInvalidLoginMessage()
        {
            return _errorInvalidMessage.GetTextFromElement();
        }

    }
}