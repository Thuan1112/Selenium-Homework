using OpenQA.Selenium;
using Core.Utilities;
using Core.Elements;



namespace Core.Elements
{
    public class BookStorePage
    {
        private WebObject _searchBox = new WebObject(By.Id("searchBox"), "Search Box");
        private WebObject _enterBook = new WebObject(By.Id("searchBox"), "Search Box in Profile Page");
        private WebObject _deleteIcon = new WebObject(By.Id("delete-record-undefined"), "Delete Button");
        private WebObject _bookTitles = new WebObject(By.CssSelector(".rt-tbody .rt-tr-group"), "Book Results");

        private WebObject _userNameInput = new WebObject(By.Id("userName"), "Username Input");
        private WebObject _passwordInput = new WebObject(By.Id("password"), "Password Input");
        private WebObject _loginButton = new WebObject(By.Id("login"), "Login Button");
        private WebObject _confirmButton = new WebObject(By.Id("closeSmallModal-ok"), "Confirm Delete Button");


        public void GoToBookStore()
        {
            DriverUtil.GoToUrl("https://demoqa.com/books");
        }

        public void GoToLogin()
        {
            DriverUtil.GoToUrl("https://demoqa.com/login");
        }

        public void Login(string username, string password)
        {
            _userNameInput.EnterText(username);
            _passwordInput.EnterText(password);
            _loginButton.ClickOnElement();
        }

        public void ClickDeleteIcon()
        {
            _deleteIcon.ClickOnElement();
        }

        public void ConfirmDeleteDialog()
        {
            _confirmButton.ClickOnElement();
        }

        public void HandleAlert(string expectedText)
        {
            var alert = DriverUtil.WaitForAlert();
            if (alert != null)
            {
                var alertText = alert.Text;
                if (alertText.Contains(expectedText))
                {
                    alert.Accept();
                }
                else
                {
                    throw new Exception($"Unexpected alert text: {alertText}");
                }
            }
            else
            {
                throw new Exception("No alert found.");
            }
        }

        public bool IsBookStillVisible(string bookTitle)
        {
            var displayedTitles = GetDisplayedBookTitles();
            return displayedTitles.Any(title => title.Contains(bookTitle.ToLower()));
        }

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