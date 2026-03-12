// using Core.Elements;
// using Core.Models;
// using Core.Utilities;
// using Core.Browsers;
// using NUnit.Framework;
// using TechTalk.SpecFlow;

// namespace Jira014_practice.StepDefinitions
// {
//     [Binding]
//     public class LoginSteps
//     {
//         private LoginPage _loginPage = null!;
//         private static List<LoginDTO> _validData;
//         private static List<LoginDTO> _invalidData;
//         private static List<LoginDTO> _missingData;

//         [SetUp]
//         public void Setup()
//         {
//             BrowserFactory.CreateBrowser("chrome");
//             DriverUtil.GoToUrl("http://192.168.237.15:3000/#!/login");
//             _loginPage = new LoginPage();
//         }

//         [TearDown]
//         public void Teardown()
//         {
//             BrowserFactory.CleanUpWebDriver();
//         }

//         static LoginSteps()
//         {
//             _validData = JsonUtil.ReadJsonSectionArray<LoginDTO>("loginValidData.json", "loginValidData");
//             _invalidData = JsonUtil.ReadJsonSectionArray<LoginDTO>("loginInvalidData.json", "loginInvalidData");
//             _missingData = JsonUtil.ReadJsonSectionArray<LoginDTO>("loginMissingData.json", "loginMissingData");
//         }

//         [Test, TestCaseSource(nameof(GetValidData))]
//         public void TestLoginValid(LoginDTO user)
//         {
//             _loginPage.Open();
//             _loginPage.Login(user.Username, user.Password);
//             _loginPage.ClickLogin();
//             // Assert.That(_loginPage.IsLoginSuccessful());
//         }

//         [Test, TestCaseSource(nameof(GetInvalidData))]
//         public void TestLoginInvalid(LoginDTO user)
//         {
//             _loginPage.Open();
//             _loginPage.Login(user.Username, user.Password);
//             _loginPage.ClickLogin();
//             // Assert.That(_loginPage.GetInvalidLoginMessage(), Is.EqualTo("Invalid username or password."));
//         }

//         [Test, TestCaseSource(nameof(GetMissingData))]
//         public void TestLoginMissingFields(LoginDTO user)
//         {
//             _loginPage.Open();
//             _loginPage.Login(user.Username, user.Password);
//             _loginPage.ClickLogin();
//             // Assert.That(_loginPage.GetMissingUsernameFieldMessage(), Is.EqualTo("This field is required."));
//             // Assert.That(_loginPage.GetMissingPasswordRequiredFieldMessage(), Is.EqualTo("This field is required."));
//         }

//         public static IEnumerable<TestCaseData> GetValidData()
//         {
//             foreach (var u in _validData)
//                 yield return new TestCaseData(u).SetName($"Login_Valid_{u.Username}");
//         }

//         public static IEnumerable<TestCaseData> GetInvalidData()
//         {
//             foreach (var u in _invalidData)
//                 yield return new TestCaseData(u).SetName($"Login_Invalid_{u.Username}");
//         }

//         public static IEnumerable<TestCaseData> GetMissingData()
//         {
//             foreach (var u in _missingData)
//                 yield return new TestCaseData(u).SetName($"Login_Missing_{u.Username}");
//         }
//     }

// }
