using Jira010_Practice.DTO;
using Jira010_Practice.PageObjects;
using Jira010_Practice.Utils;
using Newtonsoft.Json;
using System.Collections;

namespace Jira010_Practice.Tests
{
    public class searchProjectTest : BaseTest
    {

        private LoginPage _loginPage;
        private SearchProjectPage _searchProjectPage;

        [Test, TestCaseSource(nameof(GetSearchDataField))]
        public void SearchProjectPage(string username, string password, projectDTO project)
        {
            _loginPage = new LoginPage();
            _searchProjectPage = new SearchProjectPage();
            DriverUtil.GoToUrl("http://192.168.237.15:3000/#!/login");
            _loginPage.ClickLoginButton(username, password);
            _searchProjectPage.ClickProjectsDropdown();
            _searchProjectPage.SearchProject(project);
        }
        public static IEnumerable GetSearchDataField()
        {
            var testData = JsonUtil.GetJsonData("searchProjectData.json");
            foreach (var row in testData)
            {
                var project = JsonConvert.DeserializeObject<projectDTO>(JsonConvert.SerializeObject(row));
                yield return new TestCaseData("admin", "admin", project).SetName($"SearchProject_{row["projectName"]}");
            }

        }
    }
}