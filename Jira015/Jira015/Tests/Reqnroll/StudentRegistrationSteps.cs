using Core.Elements;
using Core.Models;
using Core.Utilities;
using TechTalk.SpecFlow;
using NUnit.Framework.Legacy;
using TechTalk.SpecFlow.Assist;

namespace Jira015.StepDefinitions.Feature
{
    [Binding]
    public class StudentRegistrationSteps
    {
        private readonly StudentRegistrationPage _registrationPage = new();
        private StudentDTO _student;

        [Given("the user is on Student Registration Form page")]
        public void GivenOnRegistrationForm()
        {
            _registrationPage.Open();
        }

        [When("the user inputs valid data into all fields")]
        public void WhenInputAllFields(Table table)
        {
            _student = table.CreateInstance<StudentDTO>();
            _registrationPage.FillAllFields(_student);
        }

        [When("the user clicks on Submit button")]
        public void WhenClickSubmit()
        {
            _registrationPage.SubmitForm();
        }

        [Then("a successfully message \"(.*)\" is shown")]
        public void ThenVerifyModalTitle(string expected)
        {
            Assert.That(_registrationPage.GetModalTitle(), Is.EqualTo(expected));
        }

        [Then("all information of student form is shown")]
        public void ThenVerifyStudentInfo()
        {
            string result = _registrationPage.GetTableText();
            StringAssert.Contains(_student.FirstName, result);
            StringAssert.Contains(_student.Email, result);
        }
    }
}
