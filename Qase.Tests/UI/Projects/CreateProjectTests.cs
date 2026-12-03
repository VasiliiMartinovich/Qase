
using NUnit.Framework;
using Qase.Framework.Core.Pages;
using Qase.Framework.Core.Pages.Authentication;
using Qase.Tests.Configuration;
using Qase.Tests.Infrastructure;
using Qase.Tests.Utilities;

namespace Qase.Tests.UI.Projects;

[TestFixture]
public class CreateProjectTests : UiBaseTest
{
    private string? _projectName;
    private string? _projectCode;
    private bool _projectCreated;

    [SetUp]
    public void Login()
    {
        var loginPage = new LoginPage();

        loginPage
            .EnterEmail(TestSettings.Username)
            .EnterPassword(TestSettings.Password)
            .LoginSuccessfully();
    }

    [Test]
    public void CreateProject()
    {
        _projectName = "TestProject" + DateTime.Now.ToString("HHmmss");
        _projectCode = RandomDataGenerator.GenerateProjectCode();

        var description = "Test description";

        var projectsPage = new ProjectsPage();

        var createProjectForm = projectsPage.ClickCreateNewProjectBtn();

        Assert.That(createProjectForm.CreateProjectFormIsDisplayed(), Is.True);

        var projectPage = createProjectForm
            .EnterProjectName(_projectName)
            .EnterProjectCode(_projectCode)
            .EnterDescription(description)
            .ClickCreateProject();

        // Mark project as created after successful creation.
        _projectCreated = true;

        Assert.That(
            projectPage.IsProjectUrlCorrect(_projectCode),
            Is.True,
            "User should be redirected to the created project page.");

        Assert.That(
            projectPage.IsProjectHeaderCorrect(_projectCode),
            Is.True,
            "Project header should contain the project code.");
    }

    [TearDown]
    public void DeleteCreatedProject()
    {
        if (!_projectCreated || string.IsNullOrWhiteSpace(_projectCode))
            return;

        var projectsPage = new NavigationMenu().OpenProjects();

        var deleteDialog = projectsPage.ClickRemoveProject(_projectCode);

        Assert.That(
            deleteDialog.IsDisplayed(),
            Is.True,
            "Delete confirmation dialog should be displayed.");

        Assert.That(
            deleteDialog.IsConfirmationMessageCorrect(_projectName!),
            Is.True,
            "Delete confirmation message should contain the project name.");

        deleteDialog.ClickDeleteProject();

        Assert.That(
            projectsPage.WaitUntilProjectIsRemoved(_projectCode),
            Is.True,
            $"Project with code '{_projectCode}' should be deleted.");

        _projectCreated = false;
    }
}
