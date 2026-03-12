using Core.Elements;
using Core.Models;
using TechTalk.SpecFlow;

namespace Jira014_practice.StepDefinitions.Feature
{
    [Binding]
    public class CreateProjectFeatureSteps
    {
        private CreateProjectPage _createPage = new();
        private readonly LoginPage _loginPage = new();


        [Given("the user is logged into the application for project creation")]
        public void GivenTheUserIsLoggedInForProjectCreation()
        {
            _loginPage.Open();
            _loginPage.Login("Admin2", "Fxu1tw^E");
            _loginPage.ClickLogin();
        }

        [Given("the user open the Project menu to click on Create Project option")]
        public void GivenTheUserOpenProjectMenuToClickOnCreateOption()
        {
            _createPage.OpenMenuProjectToClickOnCreateOption();
        }

        [Given("the user clicks on Create Project option")]
        public void GivenTheUserClicksCreateProjectOption()
        {
            _createPage.SeletCreateProjectOption();
        }

        [Given("the user enters the project name \"(.*)\"")]
        public void GivenTheUserEntersTheProjectName(string name)
        {
            _createPage.EnterProjectName(name);
        }

        [Given("the user selects the project type \"(.*)\"")]
        public void GivenTheUserSelectsTheProjectType(string type)
        {
            _createPage.SelectProjectType(type);
        }

        [Given("the user selects the project status \"(.*)\"")]
        public void GivenTheUserSelectsTheProjectStatus(string status)
        {
            _createPage.SelectProjectStatus(status);
        }

        [Given("the user enters the start date \"(.*)\"")]
        public void GivenTheUserSelectsTheStartDate(string date)
        {
            _createPage.SelectStartDate(date);
        }

        [Given("the user enters the end date \"(.*)\"")]
        public void GivenTheUserSelectsTheEndDate(string date)
        {
            _createPage.SelectEndDate(date);
        }

        [Given("the user enters the size in days \"(.*)\"")]
        public void GivenTheUserEntersTheSizeInDays(string size)
        {
            _createPage.EnterSizeDays(size);
        }

        [Given("the user selects the location \"(.*)\"")]
        public void GivenTheUserSelectsTheLocation(string location)
        {
            _createPage.SelectLocation(location);
        }

        [Given("the user selects the project manager \"(.*)\"")]
        public void GivenTheUserSelectsTheProjectManager(string manager)
        {
            _createPage.SelectProjectManager(manager);
        }

        [Given("the user selects the delivery manager \"(.*)\"")]
        public void GivenTheUserSelectsTheDeliveryManager(string manager)
        {
            _createPage.SelectDeliveryManager(manager);
        }

        [Given("the user selects the engagement manager \"(.*)\"")]
        public void GivenTheUserSelectsTheEngagementManager(string manager)
        {
            _createPage.SelectEngagementManager(manager);
        }

        [Given("the user enters the short description \"(.*)\"")]
        public void GivenTheUserEntersTheShortDescription(string text)
        {
            _createPage.EnterShortDescription(text);
        }

        [Given("the user enters the long description \"(.*)\"")]
        public void GivenTheUserEntersTheLongDescription(string text)
        {
            _createPage.EnterLongDescription(text);
        }

        [Given("the user enters the technologies \"(.*)\"")]
        public void GivenTheUserEntersTheTechnologies(string tech)
        {
            _createPage.EnterTechnologies(tech);
        }

        [Given("the user enters the client name \"(.*)\"")]
        public void GivenTheUserEntersTheClientName(string name)
        {
            _createPage.EnterClientName(name);
        }

        [Given("the user selects the client industry \"(.*)\"")]
        public void GivenTheUserSelectsTheClientIndustry(string industry)
        {
            _createPage.SelectClientIndustry(industry);
        }

        [Given("the user enters the client description \"(.*)\"")]
        public void GivenTheUserEntersTheClientDescription(string desc)
        {
            _createPage.EnterClientDescription(desc);
        }

        [When("the user clicks on Create button")]
        public void WhenTheUserClicksOnCreateButton()
        {
            _createPage.ClickCreate();
            // Assert.That(_createPage.IsProjectDisplayed(), Is.True, "Project was not created successfully.");
        }
    }
}