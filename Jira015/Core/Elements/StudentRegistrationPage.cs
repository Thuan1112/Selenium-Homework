using OpenQA.Selenium;
using Core.Models;
using Core.Utilities;
using Core.Browsers;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace Core.Elements
{
    public class StudentRegistrationPage
    {
        private WebObject _firstName = new WebObject(By.Id("firstName"), "First Name");
        private WebObject _lastName = new WebObject(By.Id("lastName"), "Last Name");
        private WebObject _email = new WebObject(By.Id("userEmail"), "Email");
        private WebObject _genderMale = new WebObject(By.XPath("//label[text()='Male']"), "Gender Male");
        private WebObject _mobile = new WebObject(By.Id("userNumber"), "Mobile");
        private WebObject _subjectsInput = new WebObject(By.Id("subjectsInput"), "Subjects Input");
        private WebObject _hobbyReading = new WebObject(By.XPath("//label[text()='Reading']"), "Hobby Reading");
        private WebObject _uploadPicture = new WebObject(By.Id("uploadPicture"), "Upload Picture");
        private WebObject _currentAddress = new WebObject(By.Id("currentAddress"), "Current Address");

        private WebObject _stateDropdown = new WebObject(By.Id("state"), "State Dropdown");
        private WebObject _stateInput = new WebObject(By.Id("react-select-3-input"), "State Input");
        private WebObject _cityDropdown = new WebObject(By.Id("city"), "City Dropdown");
        private WebObject _cityInput = new WebObject(By.Id("react-select-4-input"), "City Input");


        private WebObject _submitButton = new WebObject(By.CssSelector("button[id='submit']"), "Submit Button");

        private WebObject _modalTitle = new WebObject(By.XPath("//div[contains(text(),'Thanks for submitting the form')]"), "Modal Title");
        private WebObject _table = new WebObject(By.ClassName("table-responsive"), "Result Table");

        public void Open()
        {
            DriverUtil.GoToUrl("https://demoqa.com/automation-practice-form");
        }
        public void FillRequiredFields(StudentDTO student)
        {

            {
                _firstName.EnterText(student.FirstName);
                _lastName.EnterText(student.LastName);
                if (student.Gender.ToLower() == "male") _genderMale.ClickOnElement();
                _mobile.EnterText(student.Mobile);
            }
        }

        public void FillAllFields(StudentDTO student)
        {
            FillRequiredFields(student);
            _email.EnterText(student.Email);
            SetDateOfBirth(student.DateOfBirth);
            _subjectsInput.EnterAutoCompleteText(student.Subject);
            _hobbyReading.ClickOnElement();
            UploadPicture(student.Picture);
            _currentAddress.EnterText(student.Address);

            _stateDropdown.ClickOnElement();
            _stateInput.EnterReactSelectText(student.State);

            _cityDropdown.ClickOnElement();
            _cityInput.EnterReactSelectText(student.City);

        }

        private string GetFullMonthName(string shortMonth)
        {
            return shortMonth.ToLower() switch
            {
                "jan" => "January",
                "feb" => "February",
                "mar" => "March",
                "apr" => "April",
                "may" => "May",
                "jun" => "June",
                "jul" => "July",
                "aug" => "August",
                "sep" => "September",
                "oct" => "October",
                "nov" => "November",
                "dec" => "December",
                _ => throw new ArgumentException($"Không hiểu tháng rút gọn: {shortMonth}")
            };
        }


        public void SetDateOfBirth(string date)
        {
            var driver = BrowserFactory.GetWebDriver();
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));

            wait.Until(ExpectedConditions.ElementToBeClickable(By.Id("dateOfBirthInput")));
            var input = driver.FindElement(By.Id("dateOfBirthInput"));
            input.Click();

            var parts = date.Split(' ');
            string day = parts[0].TrimStart('0');
            string month = parts[1];
            string year = parts[2];

            var yearDropdown = wait.Until(ExpectedConditions.ElementIsVisible(By.ClassName("react-datepicker__year-select")));
            var yearSelect = new SelectElement(yearDropdown);
            yearSelect.SelectByText(year);

            var monthDropdown = wait.Until(ExpectedConditions.ElementIsVisible(By.ClassName("react-datepicker__month-select")));
            var monthSelect = new SelectElement(monthDropdown);

            Console.WriteLine("Tháng có trong calendar:");
            foreach (var opt in monthSelect.Options)
            {
                Console.WriteLine($"- '{opt.Text}'");
            }

            monthSelect.SelectByText(GetFullMonthName(month));


            // Chọn ngày
            var days = driver.FindElements(By.CssSelector(".react-datepicker__day:not(.react-datepicker__day--outside-month)"));
            var dayElement = days.FirstOrDefault(d => d.Text.Trim() == day && d.Displayed);

            if (dayElement != null)
            {
                dayElement.Click();
            }
            else
            {
                throw new Exception($"Không tìm thấy ngày {day} trong calendar.");
            }
        }



        public void UploadPicture(string path)
        {
            string fullPath = Path.Combine(Directory.GetCurrentDirectory(), path);
            _uploadPicture.WaitForVisibleElement().SendKeys(fullPath);
        }

        public void SubmitForm()
        {
            Console.WriteLine("Submit Button Enabled: " + _submitButton.WaitForVisibleElement().Enabled);
            _submitButton.ClickOnElement();
        }

        public string GetModalTitle() => _modalTitle.GetTextFromElement();

        public string GetTableText() => _table.GetTextFromElement();
    }
}