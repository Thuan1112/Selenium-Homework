using OpenQA.Selenium;
using Jira011_Practice.Core;
using System.Linq;


namespace Jira011_Practice.PageObjects
{
    public class BookStorePage
    {
        private WebObject _searchBox = new WebObject(By.Id("searchBox"), "Search Box");
        private WebObject _bookTitles = new WebObject(By.CssSelector(".rt-tbody .rt-tr-group"), "Book Results");

        public void Search(string keyword)
        {
            _searchBox.EnterText(keyword);
        }

        public List<string> GetDisplayedBookTitles()
        {
            var elements = _bookTitles.WaitForElementsToBeVisible();

            return elements
                .Select(e => e.Text.Trim().ToLower())
                .Where(text => !string.IsNullOrWhiteSpace(text))
                .ToList();
        }


    }
}