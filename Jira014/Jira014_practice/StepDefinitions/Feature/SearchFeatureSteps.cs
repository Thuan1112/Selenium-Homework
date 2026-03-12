using Core.Elements;
using NUnit.Framework;
using TechTalk.SpecFlow;

namespace Jira014_practice.StepDefinitions.Feature
{
    [Binding]
    public class SearchFeatureSteps
    {
        private readonly SearchProjectPage _searchPage = new();

        private readonly LoginPage _loginPage = new();

        [Given("the user is logged into the application for search")]
        public void GivenTheUserIsLoggedIn()
        {
            _loginPage.Open();
            _loginPage.Login("Admin2", "Fxu1tw^E");
            _loginPage.ClickLogin();
        }

        [Given("the user opens the Project menu")]
        public void GivenTheUserOpensTheProjectMenu()
        {
            _searchPage.OpenMenuProject();
        }

        [Given("the user clicks on the Search Project option")]
        public void GivenTheUserClicksOnTheSearchProjectOption()
        {
            _searchPage.SeletProjectOption();
        }

        [When("the user enters the project name for search \"(.*)\"")]
        public void WhenTheUserEntersTheProjectNameForSearch(string name)
        {
            _searchPage.EnterProjectName(name);
        }

        [When("the user selects the location for search \"(.*)\"")]
        public void WhenTheUserSelectsTheLocationForSearch(string location)
        {
            _searchPage.SelectLocation(location);
        }

        [When("the user selects the project type for search \"(.*)\"")]
        public void WhenTheUserSelectsTheProjectTypeForSearch(string type)
        {
            _searchPage.SelectProjectType(type);
        }

        [When("the user clicks on the Search button")]
        public void WhenTheUserClicksOnTheSearchButton()
        {
            _searchPage.ClickSearch();
        }

        // [Then("the search result should be displayed")]
        // public void ThenTheSearchResultShouldBeDisplayed()
        // {
        //     Assert.That(_searchPage.IsSearchResultShown(), Is.True, "Search result was not displayed.");
        // }
    }
}