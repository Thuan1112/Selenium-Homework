using OpenQA.Selenium;
using Jira010_Practice.Core;
using Jira010_Practice.DTO;

namespace Jira010_Practice.PageObjects
{
    public class SearchProjectPage : BasePage
    {
        private WebObject _projectNameInput = new WebObject(By.XPath("//input[@ng-model='input.projectname']"), "Project Name Input");
        private WebObject _locationDropdwon = new WebObject(By.XPath("//select[@id='ddl-location']"), "Location Dropdown");
        private WebObject _projectTypeDropdown = new WebObject(By.XPath("//select[@id='ddl-projecttype']"), "Project Type Dropdown");
        private WebObject _searchProjectButton = new WebObject(By.XPath("//search-project//button[contains(@class, 'glyphicon-search')]"), "Search Project Button");

        private WebObject _projectsDropdownOpen = new WebObject(By.XPath("//a[contains(text(),'Projects')]"), "Projects Dropdown Open");
        private WebObject _searchProjectOption = new WebObject(By.XPath("//ul[contains(@class, 'dropdown-menu')]//a[text()='Search Project']"),
        "Create Project Option");

        public void ClickProjectsDropdown()
        {
            _projectsDropdownOpen.ClickOnElement();
            _searchProjectOption.ClickOnElement();
        }

        public void SearchProject(projectDTO project)
        {
            _projectNameInput.EnterText(project.projectName);
            _locationDropdwon.SelectByText(project.location);
            _projectTypeDropdown.SelectByText(project.projectType);
            _searchProjectButton.ClickOnElement();
        }

    }
}