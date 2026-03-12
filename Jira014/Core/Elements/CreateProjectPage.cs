using OpenQA.Selenium;
using Core.Browsers;
using Core.Models;
using Core.Component;
using Core.Utilities;

namespace Core.Elements
{
    public class CreateProjectPage
    {
        private readonly IWebDriver _driver = BrowserFactory.GetWebDriver();

        private WebObject _projectsDropdownOpen = new WebObject(By.XPath("//a[contains(text(),'Projects')]"), "Projects Dropdown Open");
        private WebObject _createProjectOption = new WebObject(By.XPath("//ul[contains(@class, 'dropdown-menu')]//a[text()='Create Project']"),
        "Create Project Option");

        public void OpenMenuProjectToClickOnCreateOption()
        {
            _projectsDropdownOpen.Click();
        }

        public void SeletCreateProjectOption()
        {
            _createProjectOption.Click();
        }

        public void EnterProjectName(string name) =>
       _driver.FindElement(By.Id("name")).SendKeys(name ?? "");

        public void SelectProjectType(string type) =>
            _driver.FindElement(By.Id("projecttype")).SendKeys(type ?? "");

        public void SelectProjectStatus(string status) =>
            _driver.FindElement(By.Id("status")).SendKeys(status ?? "");

        private WebObject _startDateCalendarIcon = new WebObject(By.XPath("//input[@ng-model='pcC.project.startDate']/following-sibling::span/button"), "Start date calendar icon");
        private WebObject _endDateCalendarIcon = new WebObject(By.XPath("//input[@ng-model='pcC.project.endDate']/following-sibling::span/button"), "End date calendar icon");

        public void SelectStartDate(string dateText)
        {
            var startDatePicker = new DatePicker(_startDateCalendarIcon, dateText);
            startDatePicker.PickDate();
        }

        public void SelectEndDate(string dateText)
        {
            var endDatePicker = new DatePicker(_endDateCalendarIcon, dateText);
            endDatePicker.PickDate();
        }

        public void EnterSizeDays(string size) =>
            _driver.FindElement(By.Id("sizeday")).SendKeys(size ?? "");

        public void SelectLocation(string location) =>
            _driver.FindElement(By.Id("location")).SendKeys(location ?? "");

        public void SelectProjectManager(string manager) =>
            _driver.FindElement(By.Id("projectManager")).SendKeys(manager ?? "");

        public void SelectDeliveryManager(string manager) =>
            _driver.FindElement(By.Id("deliveryManager")).SendKeys(manager ?? "");

        public void SelectEngagementManager(string manager) =>
            _driver.FindElement(By.Id("engagementManager")).SendKeys(manager ?? "");

        public void EnterShortDescription(string text) =>
            _driver.FindElement(By.Id("shortDescription")).SendKeys(text ?? "");

        public void EnterLongDescription(string text) =>
            _driver.FindElement(By.Id("longDescription")).SendKeys(text ?? "");

        public void EnterTechnologies(string tech) =>
            _driver.FindElement(By.Id("technologies")).SendKeys(tech ?? "");

        public void EnterClientName(string name) =>
            _driver.FindElement(By.Id("clientName")).SendKeys(name ?? "");

        public void SelectClientIndustry(string industry) =>
            _driver.FindElement(By.Id("clientindustry")).SendKeys(industry ?? "");

        public void EnterClientDescription(string desc) =>
            _driver.FindElement(By.Id("clientdescription")).SendKeys(desc ?? "");


        // public void FillProjectForm(ProjectDTO project)
        // {
        //     OpenMenuProject();
        //     SeletCreateProjectOption();
        //     EnterProjectName(project.projectName);
        //     SelectProjectType(project.projectType);
        //     // SelectProjectStatus(project.status);
        //     EnterStartDate(project.startDate);
        //     EnterEndDate(project.endDate);
        //     EnterSizeDays(project.sizeDays);
        //     SelectLocation(project.location);
        //     SelectProjectManager(project.projectManager);
        //     SelectDeliveryManager(project.deliveryManager);
        //     SelectEngagementManager(project.engagementManager);
        //     EnterShortDescription(project.shortDescription);
        //     EnterLongDescription(project.longDescription);
        //     EnterTechnologies(project.technologies);
        //     EnterClientName(project.clientName);
        //     SelectClientIndustry(project.clientIndustry);
        //     EnterClientDescription(project.clientDescription);
        // }

        public void ClickCreate()
         => _driver.FindElement(By.Id("btnConfirm")).Click();


        // public bool IsProjectDisplayed()
        // {
        //     return _driver.PageSource.Contains("Automation TMS");
        // }
    }
}