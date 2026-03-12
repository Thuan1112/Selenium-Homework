// using Core.Elements;
// using Core.Utilities;
// using Core.Models;
// using System.Collections;
// using NUnit.Framework.Legacy;

// namespace Jira015.Tests
// {
//     [TestFixture]
//     public class StudentRegistrationTest : BaseTest
//     {
//         private StudentRegistrationPage _registrationPage;

//         [SetUp]
//         public void Init()
//         {
//             _registrationPage = new StudentRegistrationPage();
//             DriverUtil.GoToUrl(ConfigurationUtils.GetSectionValue("TestURLs", "StudentForm"));
//         }

//         [Test, TestCaseSource(nameof(GetAllFieldsData))]
//         public void RegisterStudentWithAllFields(StudentDTO student)
//         {
//             _registrationPage.FillAllFields(student);
//             _registrationPage.SubmitForm();
//             Thread.Sleep(2000);
//             Assert.That(_registrationPage.GetModalTitle(), Is.EqualTo("Thanks for submitting the form"));
//             StringAssert.Contains(student.FirstName, _registrationPage.GetTableText());
//             StringAssert.Contains(student.Email, _registrationPage.GetTableText());
//         }

//         [Test, TestCaseSource(nameof(GetRequiredFieldsData))]
//         public void RegisterStudentWithRequiredFields(StudentDTO student)
//         {
//             _registrationPage.FillRequiredFields(student);
//             _registrationPage.SubmitForm();
//             // Thread.Sleep(2000);
//             Assert.That(_registrationPage.GetModalTitle(), Is.EqualTo("Thanks for submitting the form"));
//             StringAssert.Contains(student.FirstName, _registrationPage.GetTableText());
//         }

//         public static IEnumerable GetAllFieldsData()
//         {
//             var data = JsonUtil.GetJsonDtoData<StudentDTO>("studentData.json", "AllFields");
//             foreach (var student in data)
//             {
//                 yield return new TestCaseData(student);
//             }
//         }

//         public static IEnumerable GetRequiredFieldsData()
//         {
//             var data = JsonUtil.GetJsonDtoData<StudentDTO>("studentData.json", "RequiredFields");
//             foreach (var student in data)
//             {
//                 yield return new TestCaseData(student);
//             }
//         }
//     }
// }
