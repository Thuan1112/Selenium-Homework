using System;
using OpenQA.Selenium;
using Jira010_Practice.Core;
using Jira010_Practice.Utils;

namespace Jira010_Practice.Components
{
    public class DatePicker
    {
        private readonly WebObject _calendarToggleBtn;
        private readonly WebObject _monthYearSwitcherBtn = new(By.XPath("//table[@class='uib-daypicker']//button[contains(@id,'datepicker')]"), "Month-Year Toggle Button");
        private readonly WebObject _yearViewBtn = new(By.XPath("//table[@class='uib-monthpicker']//button[contains(@id,'datepicker')]"), "Year View Button");

        private readonly WebObject _nextYearRangeBtn = new(By.XPath("//table[@class='uib-yearpicker']//button[@ng-click='move(1)']"), "Next Year Range");
        private readonly WebObject _prevYearRangeBtn = new(By.XPath("//table[@class='uib-yearpicker']//button[@ng-click='move(-1)']"), "Previous Year Range");
        private readonly WebObject _nextYearBtn = new(By.XPath("//table[@class='uib-monthpicker']//button[@ng-click='move(1)']"), "Next Year");
        private readonly WebObject _prevYearBtn = new(By.XPath("//table[@class='uib-monthpicker']//button[@ng-click='move(-1)']"), "Previous Year");

        private readonly WebObject _yearRangeLabel = new(By.XPath("//table[@class='uib-yearpicker']//button[contains(@id,'datepicker')]//strong"), "Year Range Label");

        private readonly WebObject _targetYearBtn;
        private readonly WebObject _targetMonthBtn;
        private readonly WebObject _targetDayBtn;
        private readonly DateTime _targetDate;

        public DatePicker(WebObject calendarButton, string dateText)
        {
            _calendarToggleBtn = calendarButton;
            _targetDate = DateFormatUtils.ParseDate(dateText);

            _targetYearBtn = new WebObject(By.XPath($"//span[normalize-space()='{_targetDate:yyyy}']/.."), $"Select Year {_targetDate:yyyy}");
            _targetMonthBtn = new WebObject(By.XPath($"//span[normalize-space()='{_targetDate:MMMM}']/.."), $"Select Month {_targetDate:MMMM}");
            _targetDayBtn = new WebObject(By.XPath($"//span[normalize-space()='{_targetDate:dd}'][not(contains(@class,'text-muted'))]/.."), $"Select Day {_targetDate:dd}");
        }

        public void PickDate()
        {
            OpenCalendar();
            NavigateToTargetYearRange();
            _targetYearBtn.ClickOnElement();
            _targetMonthBtn.ClickOnElement();
            _targetDayBtn.ClickOnElement();
        }

        private void OpenCalendar()
        {
            _calendarToggleBtn.ClickOnElement();
        }

        private void NavigateToTargetYearRange()
        {
            _monthYearSwitcherBtn.ClickOnElement();
            _yearViewBtn.ClickOnElement();

            int targetYear = _targetDate.Year;
            var (startYear, endYear) = GetCurrentYearRange();

            while (targetYear < startYear)
            {
                _prevYearRangeBtn.ClickOnElement();
                (startYear, endYear) = GetCurrentYearRange();
            }

            while (targetYear > endYear)
            {
                _nextYearRangeBtn.ClickOnElement();
                (startYear, endYear) = GetCurrentYearRange();
            }
        }

        private (int Start, int End) GetCurrentYearRange()
        {
            string label = _yearRangeLabel.GetTextFromElement();
            return DateFormatUtils.ParseYearRange(label);
        }
    }
}
