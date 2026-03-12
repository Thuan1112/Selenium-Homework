using Jira010_Practice.DTO;
using Jira010_Practice.PageObjects;
using Jira010_Practice.Utils;
using Newtonsoft.Json;
using System.Collections;

namespace Jira010_Practice.Tests
{
    public class CreateProjectTest : BaseTest
    {
        private LoginPage _loginPage;
        private CreateProjectPage _createProjectPage;

        [Test, TestCaseSource(nameof(GetCreateProjectData))]
        public void CreateProjectPage(string username, string password, projectDTO project)
        {
            _loginPage = new LoginPage();
            _createProjectPage = new CreateProjectPage();
            DriverUtil.GoToUrl("http://192.168.237.15:3000/#!/login");
            _loginPage.ClickLoginButton(username, password);
            _createProjectPage.ClickProjectsDropdown();
            _createProjectPage.FillProjectDetails(project);
        }

        public static IEnumerable GetCreateProjectData()
        {
            var testData = JsonUtil.GetJsonData("createProjectData.json");
            foreach (var row in testData)
            {
                var project = JsonConvert.DeserializeObject<projectDTO>(JsonConvert.SerializeObject(row));
                yield return new TestCaseData("admin", "admin", project).SetName($"CreateProject_{row["projectName"]}");
            }
        }

    }
}