using Core.Elements;
using NUnit.Framework;
using TechTalk.SpecFlow;
using Core.Browsers;
using Core.Utilities;
using OpenQA.Selenium;


namespace Jira014_practice.StepDefinitions.Feature
{
    [Binding]
    public class LoginFeatureSteps
    {
        private readonly LoginPage _loginPage = new();
        private readonly IWebDriver _driver;
        private string username;
        private string password;

        [Given("the user visits the TMS website")]
        public void GivenTheUserVisitsTheTMSWebsite()
        {
            _loginPage.Open();
        }

        [When(@"the user inputs '(.*)' and '(.*)'")]
        public void WhenTheUserInputsUsernameAndPassword(string username, string password)
        {
            this.username = username;
            this.password = password;
            _loginPage.Login(username, password);
        }

        [When("the user clicks on Login button")]
        public void WhenTheUserClicksOnLoginButton()
        {
            _loginPage.ClickLogin();
        }

        [Then(@"the user should be redirected to the '(.*)' page")]
        public void ThenTheUserShouldBeRedirectedToThePage(string pageName)
        {
            string currentUrl = BrowserFactory.GetWebDriver().Url;

            if (pageName.ToLower().Contains("search"))
            {
                Assert.That(currentUrl.ToLower(), Does.Contain("/login"),
                    $"Expected to be redirected to page '{pageName}', but URL was: {currentUrl}");
            }
            else
            {
                Assert.Fail("Unsupported page name passed to step.");
            }
        }



        [Then(@"the result should be ""(.*)""")]
        public void ThenTheErrorResultShouldBe(string expectedResult)
        {
            string actualRequiredMessage;

            if (string.IsNullOrEmpty(username))
            {
                actualRequiredMessage = _loginPage.GetMissingUsernameFieldMessage();
            }
            else if (string.IsNullOrEmpty(password))
            {
                actualRequiredMessage = _loginPage.GetMissingPasswordRequiredFieldMessage();
            }
            else
            {
                actualRequiredMessage = _loginPage.GetInvalidLoginMessage();
            }

            Assert.That(actualRequiredMessage, Is.EqualTo(expectedResult),
                        $"Expected message: '{expectedResult}', but got: '{actualRequiredMessage}'");


        }
    }
}
