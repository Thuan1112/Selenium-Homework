using Core.Elements;
using Core.Models;
using Core.Utilities;
using NUnit.Framework;
using TechTalk.SpecFlow;

namespace Jira014_practice.StepDefinitions
{
    [Binding]
    public class ProjectSteps
    {
        private readonly CreateProjectPage _createPage = new();
        private readonly SearchProjectPage _searchPage = new();

        private static List<ProjectDTO> _projectData;


        //[BeforeTestRun]
        static ProjectSteps()
        {
            _projectData = JsonUtil.ReadJsonSectionArray<ProjectDTO>("createProjectData.json", "createProjectData");
            _projectData = JsonUtil.ReadJsonSectionArray<ProjectDTO>("searchProjectData.json", "searchProjectData");
        }

        // [Test, TestCaseSource(nameof(GetProjectData))]
        // public void TestCreateProject(ProjectDTO project)
        // {
        //     _createPage.GoToCreateProjectPage();
        //     _createPage.FillProjectForm(project);
        //     _createPage.ClickCreate();
        //     Assert.That(_createPage.IsProjectDisplayed());
        // }

        // [Test, TestCaseSource(nameof(GetSearchData))]
        // public void TestSearchProject(ProjectDTO item)
        // {
        //     _searchPage.GoToSearchPage();
        //     _searchPage.EnterSearchCriteria(item.projectName, item.projectType, item.location);
        //     _searchPage.ClickSearch();
        //     Assert.That(_searchPage.IsSearchResultShown(), Is.True);
        // }

        public static IEnumerable<TestCaseData> GetProjectData()
        {
            foreach (var row in _projectData)
            {
                yield return new TestCaseData(row).SetName($"CreateProject_{row.projectName}");
            }
        }

        public static IEnumerable<TestCaseData> GetSearchData()
        {
            foreach (var item in _projectData)
            {
                yield return new TestCaseData(item).SetName($"Search_{item.projectName}_{item.location}");
            }
        }
    }
}
