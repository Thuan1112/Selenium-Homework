using System.Collections;
using Jira010_Practice.PageObjects;
using Jira010_Practice.Utils;

namespace Jira010_Practice.Tests
{
    public class LoginTest : BaseTest
    {
        private LoginPage _loginPage;

        [SetUp]
        public new void Setup()
        {
            _loginPage = new LoginPage();
            Console.WriteLine("Login Page Initialized");
        }

        [Test, TestCaseSource(nameof(GetLoginInvalidData))]
        public void TestLoginWithInvalidCredentials(string userName, string password)
        {
            DriverUtil.GoToUrl("http://192.168.237.15:3000/#!/login");
            _loginPage.ClickLoginButton(userName, password);

            string actualErrorMessage = _loginPage.GetInvalidLoginMessage();
            string expectedErrorMessage = "The Username or Password you entered is incorrect";
            Assert.That(actualErrorMessage, Is.EqualTo(expectedErrorMessage),
            $" Login should fail for user: '{userName}' with password: '{password}'");
        }

        [Test, TestCaseSource(nameof(GetLoginDataMissingRequireField))]
        public void TestLoginWithMissingRequiredField(string userName, string password)
        {
            DriverUtil.GoToUrl("http://192.168.237.15:3000/#!/login");
            _loginPage.ClickLoginButton(userName, password);

            string expectedMessage = "This is a required field.";
            string actualMessage = "";

            if (string.IsNullOrWhiteSpace(userName) && string.IsNullOrWhiteSpace(password))
            {
                actualMessage = _loginPage.GetMissingUsernameFieldMessage();
                Assert.That(actualMessage, Is.EqualTo(expectedMessage), "Username message failed when both fields missing");

                actualMessage = _loginPage.GetMissingPasswordRequiredFieldMessage();
                Assert.That(actualMessage, Is.EqualTo(expectedMessage), "Password message failed when both fields missing");
            }
            else if (string.IsNullOrWhiteSpace(userName))
            {
                actualMessage = _loginPage.GetMissingUsernameFieldMessage();
                Assert.That(actualMessage, Is.EqualTo(expectedMessage), "Username required message not shown");
            }
            else if (string.IsNullOrWhiteSpace(password))
            {
                actualMessage = _loginPage.GetMissingPasswordRequiredFieldMessage();
                Assert.That(actualMessage, Is.EqualTo(expectedMessage), "Password required message not shown");
            }
            else
            {
                Assert.Fail("Test data invalid — no required field missing");
            }


        }

        [Test, TestCaseSource(nameof(GetLoginData))]
        public void TestLoginWithValidCredentials(string userName, string password)
        {
            DriverUtil.GoToUrl("http://192.168.237.15:3000/#!/login");
            _loginPage.ClickLoginButton(userName, password);
        }

        public static IEnumerable GetLoginData()
        {
            var testData = JsonUtil.GetJsonData("loginData.json");
            foreach (var result in testData)
            {
                yield return new TestCaseData(result["Username"], result["Password"]);
            }

        }

        public static IEnumerable GetLoginInvalidData()
        {
            var testData = JsonUtil.GetJsonData("loginInvalidData.json");
            foreach (var result in testData)
            {
                yield return new TestCaseData(result["Username"], result["Password"]);
            }

        }

        public static IEnumerable GetLoginDataMissingRequireField()
        {
            var testData = JsonUtil.GetJsonData("loginMissingData.json");
            foreach (var result in testData)
            {
                yield return new TestCaseData(result["Username"], result["Password"]);
            }

        }
    }

}
