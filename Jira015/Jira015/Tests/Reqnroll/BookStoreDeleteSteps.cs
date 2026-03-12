using Core.Elements;
using TechTalk.SpecFlow;
using Core.Utilities;
using Service.Services;

namespace Jira015.Tests.Reqnroll
{
    [Binding]
    public class BookStoreDeleteSteps
    {
        private readonly BookStorePage _bookStorePage = new();
        private readonly BookService _bookService = new("https://demoqa.com");
        private string _token;
        private string _userId;
        private const string Username = "thuannl";
        private const string Password = "Thuan@1112";

        [Given(@"there is a book named ""(.*)""")]
        public void GivenThereIsABookNamed(string BookName)
        {
            _token = _bookService.GenerateToken(Username, Password);
            _userId = _bookService.GetUserId(Username, Password);

            var isbn = "9781449325862";
            var addResult = _bookService.AddBook(_token, _userId, isbn);

            Console.WriteLine($"AddBook status: {addResult}");
        }

        [Given("the user logs into the application and redirects to the Profile page")]
        public void GivenUserIsOnProfilePage()
        {
            _bookStorePage.GoToLogin();
            _bookStorePage.Login(Username, Password);
        }

        [When(@"the user searches for the book ""(.*)""")]
        public void WhenUserSearchesBook(string keyword)
        {
            _bookStorePage.Search(keyword);
        }

        [When("the user clicks on the Delete icon")]
        public void WhenUserClicksDeleteIcon()
        {
            _bookStorePage.ClickDeleteIcon();
        }

        [When("the user clicks on the OK button")]
        public void WhenUserClicksOk()
        {
            _bookStorePage.ConfirmDeleteDialog();
        }

        [When(@"the user clicks the OK button of the alert, ""(.*)""")]
        public void WhenUserClicksFinalAlert(string expectedText)
        {
            _bookStorePage.HandleAlert(expectedText);
        }

        [Then("the book is not shown")]
        public void ThenTheBookShouldNotBeVisible()
        {
            var isBookVisible = _bookStorePage.IsBookStillVisible("Git Pocket Guide");
            Assert.That(isBookVisible, Is.False, "Book still visible after deletion");
        }
    }
}