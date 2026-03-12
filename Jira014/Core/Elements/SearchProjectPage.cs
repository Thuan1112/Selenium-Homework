using OpenQA.Selenium;
using Core.Browsers;
using Core.Utilities;

namespace Core.Elements
{
    public class SearchProjectPage
    {
        private readonly IWebDriver _driver = BrowserFactory.GetWebDriver();
        private WebObject _projectNameInput = new WebObject(By.XPath("//input[@ng-model='input.projectname']"), "Project Name Input");
        private WebObject _locationDropdwon = new WebObject(By.XPath("//select[@id='ddl-location']"), "Location Dropdown");
        private WebObject _projectTypeDropdown = new WebObject(By.XPath("//select[@id='ddl-projecttype']"), "Project Type Dropdown");
        private WebObject _searchProjectButton = new WebObject(By.XPath("//search-project//button[contains(@class, 'glyphicon-search')]"), "Search Project Button");

        private WebObject _projectsDropdownOpen = new WebObject(By.XPath("//a[contains(text(),'Projects')]"), "Projects Dropdown Open");
        private WebObject _searchProjectOption = new WebObject(By.XPath("//ul[contains(@class, 'dropdown-menu')]//a[text()='Search Project']"),
        "Create Project Option");


        public void OpenMenuProject()
        {
            _projectsDropdownOpen.Click();
        }
        public void SeletProjectOption()
        {
            _searchProjectOption.Click();
        }

        public void EnterProjectName(string name)
        {
            _projectNameInput.EnterText(name);
        }
        public void SelectLocation(string location)
        {
            _locationDropdwon.EnterText(location);
        }

        public void SelectProjectType(string type)
        {
            _projectTypeDropdown.EnterText(type);
        }

        public void ClickSearch()
        {
            _searchProjectButton.Click();
        }

        public bool IsSearchResultShown()
        {
            return _driver.PageSource.Contains("Automation TMS");
        }
    }
}