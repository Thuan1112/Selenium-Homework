using Core.Elements;
using TechTalk.SpecFlow;

namespace Jira015.Tests.Reqnroll
{
    [Binding]
    public class BookStoreSearchSteps
    {
        private readonly BookStorePage _bookStorePage = new();

        [Given("there are books named 'Learning JavaScript Design Patterns' and 'Designing Evolvable Web APIs with ASP.NET'")]
        public void GivenThereAreBooksNamed()
        { }

        [Given("the user is on the Book Store page")]
        public void GivenTheUserIsOnTheBookStorePage()
        {
            _bookStorePage.GoToBookStore();
        }

        private string _keyword = "";

        [When("the user inputs book name \"(.*)\"")]
        public void WhenTheUserInputsBookName(string keyword)
        {
            _keyword = keyword;
            _bookStorePage.Search(keyword);
        }


        [Then("all books displayed should contain the (.*) in their title")]
        public void ThenAllBooksDisplayedShouldContainTheKeyword(string keyword)
        {
            var titles = _bookStorePage.GetDisplayedBookTitles();
            Assert.That(titles, Is.Not.Empty, $"No results for '{keyword}'");

            foreach (var title in titles)
            {
                Assert.That(title.ToLower(), Does.Contain(keyword.ToLower()), $"'{title}' does not contain '{keyword}'");
            }
        }

    }
}