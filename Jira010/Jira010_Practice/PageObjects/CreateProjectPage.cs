using OpenQA.Selenium;
using Jira010_Practice.Core;
using Jira010_Practice.DTO;
using Jira010_Practice.Components;

namespace Jira010_Practice.PageObjects
{
    public class CreateProjectPage : BasePage
    {
        private WebObject _projectNameInput = new WebObject(By.XPath("//input[@id='name']"), "Project Name Input");
        private WebObject _projectTypeDrop = new WebObject(By.Id("projecttype"), "Project type");
        private WebObject _projectStatusDrop = new WebObject(By.Id("status"), "Project status");
        private WebObject _startDateCalendarIcon = new WebObject(By.XPath("//input[@ng-model='pcC.project.startDate']/following-sibling::span/button"), "Start date calendar icon");
        private WebObject _endDateCalendarIcon = new WebObject(By.XPath("//input[@ng-model='pcC.project.endDate']/following-sibling::span/button"), "End date calendar icon");
        private WebObject _sizeInput = new WebObject(By.XPath("//input[@id='sizeday']"), "Size Input");
        private WebObject _locationDrop = new WebObject(By.Id("location"), "Location");
        private WebObject _projectManagerDropdown = new WebObject(By.Id("projectManager"), "Project manager");
        private WebObject _deliveryProgramDropdown = new WebObject(By.Id("deliveryManager"), "Delivery manager");
        private WebObject _engagementDropdown = new WebObject(By.Id("engagementManager"), "Engagement manager");
        private WebObject _shortDInput = new WebObject(By.XPath("//textarea[@id='shortDescription']"), "Short Description Input");
        private WebObject _longDInput = new WebObject(By.XPath("//textarea[@id='longDescription']"), "Long Description Input");
        private WebObject _technoInput = new WebObject(By.XPath("//textarea[@id='technologies']"), "Technologies Input");
        private WebObject _clientNInput = new WebObject(By.XPath("//input[@id='clientName']"), "Client Name Input");
        private WebObject _sectorDrop = new WebObject(By.Id("clientindustry"), "Client industry");
        private WebObject _clientDInput = new WebObject(By.Id("clientdescription"), "Client Description Input");
        private WebObject _createButton = new WebObject(By.XPath("//form[@id= 'newProject']//button[@id='btnConfirm']"), "Create Button");

        // Projects Menu Dropdowns
        private WebObject _projectsDropdownOpen = new WebObject(By.XPath("//a[contains(text(),'Projects')]"), "Projects Dropdown Open");
        private WebObject _createProjectOption = new WebObject(By.XPath("//ul[contains(@class, 'dropdown-menu')]//a[text()='Create Project']"),
        "Create Project Option");

        public void ClickProjectsDropdown()
        {
            _projectsDropdownOpen.ClickOnElement();
            _createProjectOption.ClickOnElement();
        }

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


        public void EnterAllTextFields(projectDTO project)
        {
            _projectNameInput.EnterText(project.projectName);
            _sizeInput.EnterText(project.sizeDays);
            _shortDInput.EnterText(project.shortDescription);
            _longDInput.EnterText(project.longDescription);
            _technoInput.EnterText(project.technologies);
            _clientNInput.EnterText(project.clientName);
            _clientDInput.EnterText(project.clientDescription);
        }

        public void SelectAllDropdowns(projectDTO project)
        {
            _projectTypeDrop.SelectByText(project.projectType);
            _projectStatusDrop.SelectByText(project.projectStatus);
            _locationDrop.SelectByText(project.location);
            _projectManagerDropdown.SelectByText(project.projectManager);
            _deliveryProgramDropdown.SelectByText(project.deliveryManager);
            _engagementDropdown.SelectByText(project.engagementManager);
            _sectorDrop.SelectByText(project.clientIndustry);
        }

        public void FillProjectDetails(projectDTO project)
        {
            EnterAllTextFields(project);
            SelectStartDate(project.startDate);
            SelectEndDate(project.endDate);
            SelectAllDropdowns(project);
            _createButton.ClickOnElement();
        }


    }
}