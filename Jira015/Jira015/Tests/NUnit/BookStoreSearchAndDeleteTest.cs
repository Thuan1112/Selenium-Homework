// using Core.Elements;
// using Core.Utilities;
// using Service.Services;

// namespace Jira015.Tests
// {
//     public class BookStoreSearchAndDeleteTest : BaseTest
//     {
//         private BookStorePage _bookStorePage;
//         private const string BaseUrl = "https://demoqa.com";
//         private const string Username = "thuannl";
//         private const string Password = "Thuan@1112";

//         [SetUp]
//         public void Init()
//         {
//             _bookStorePage = new BookStorePage();
//             var url = ConfigurationUtils.GetSectionValue("TestURLs", "BookStore");
//             DriverUtil.GoToUrl(url);
//         }

//         [TestCase("Design")]
//         [TestCase("design")]
//         public void SearchBooks_ReturnsMatchingResults(string keyword)
//         {
//             _bookStorePage.Search(keyword);
//             var titles = _bookStorePage.GetDisplayedBookTitles();

//             Assert.That(titles, Is.Not.Empty, "Not found result.");
//             foreach (var title in titles)
//             {
//                 Console.WriteLine("Checking title: " + title);
//                 Assert.That(title, Does.Contain(keyword.ToLower()),
//                     $"'{title}' no keywords '{keyword}'");
//             }
//             Console.WriteLine("All results contain the keyword: " + keyword);
//         }

//         [Test]
//         public void DeleteBook_Successfully()
//         {
//             var service = new BookService(BaseUrl);
//             var token = service.GenerateToken(Username, Password);
//             var userId = service.GetUserId(Username, Password);

//             var addResult = service.AddBook(token, userId, "9781449325862");
//             Assert.That(addResult, Is.EqualTo(201), "Failed to add book before deletion.");

//             var deleteResult = service.DeleteBook(token, userId, "9781449325862");
//             Assert.That(deleteResult, Is.EqualTo(204), "Book not deleted successfully.");

//             var books = service.GetUserBooks(token, userId);
//             Assert.That(books.Count(), Is.EqualTo(0), "Book still exists in user profile.");

//             Console.WriteLine("Book successfully added, deleted, and verified clean.");
//         }

//     }
// }