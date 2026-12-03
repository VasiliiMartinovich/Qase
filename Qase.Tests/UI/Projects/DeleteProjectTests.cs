using NUnit.Framework;
using Qase.Framework.Core.Pages;
using Qase.Framework.Core.Pages.Authentication;
using Qase.Tests.Configuration;
using Qase.Tests.Infrastructure;

namespace Qase.Tests.UI.Projects;

[TestFixture]
public class DeleteProjectTests : UiBaseTest
{
    [SetUp]
    public void Login()
    {
        var loginPage = new LoginPage();

        loginPage
            .EnterEmail(TestSettings.Username)
            .EnterPassword(TestSettings.Password)
            .LoginSuccessfully();
    }

    private (ProjectsPage Page, string ProjectName, string ProjectCode)
        CreateTestProject()
    {
        var projectCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var projectName = $"DeleteTest{projectCode}";

        var projectsPage = new ProjectsPage();

        var createProjectForm = projectsPage
            .ClickCreateNewProjectBtn();

        createProjectForm
            .EnterProjectName(projectName)
            .EnterProjectCode(projectCode)
            .EnterDescription("Project for deletion tests")
            .ClickCreateProject();

        // Return to the Projects list.
        var projectsPageAfterCreation = new NavigationMenu()
            .OpenProjects();

        return (projectsPageAfterCreation, projectName, projectCode);
    }

    [Test]
    public void DeleteProject()
    {
        // Arrange
        var (projectsPage, projectName, projectCode) = CreateTestProject();

        Assert.That(
            projectsPage.IsProjectDisplayed(projectName),
            Is.True,
            "Project should exist before deletion.");

        // Act
        var deleteDialog = projectsPage.ClickRemoveProject(projectCode);

        // Assert confirmation dialog
        Assert.That(
            deleteDialog.IsDisplayed(),
            Is.True,
            "Delete confirmation dialog should be displayed.");

        Assert.That(
            deleteDialog.IsConfirmationMessageCorrect(projectName),
            Is.True,
            "Confirmation message should contain the correct project name.");

        // Confirm deletion
        deleteDialog.ClickDeleteProject();

        // Assert project deletion
        Assert.That(
            projectsPage.WaitUntilProjectIsRemoved(projectCode),
            Is.True,
            "Deleted project should disappear from the Projects list.");
    }

    [Test]
    public void CancelDeleteProject()
    {
        // Arrange
        var (projectsPage, projectName, projectCode) = CreateTestProject();

        // Act
        var deleteDialog = projectsPage.ClickRemoveProject(projectCode);

        // Assert confirmation dialog
        Assert.That(
            deleteDialog.IsDisplayed(),
            Is.True,
            "Delete confirmation dialog should be displayed.");

        Assert.That(
            deleteDialog.IsConfirmationMessageCorrect(projectName),
            Is.True,
            "Confirmation message should contain the correct project name.");

        // Cancel deletion
        deleteDialog.ClickCancel();

        // Assert project still exists
        Assert.That(
            projectsPage.IsProjectDisplayed(projectName),
            Is.True,
            "Project should remain after canceling deletion.");

        // Cleanup: delete the test project
        var cleanupDialog = projectsPage.ClickRemoveProject(projectCode);

        cleanupDialog.ClickDeleteProject();

        Assert.That(
            projectsPage.WaitUntilProjectIsRemoved(projectCode),
            Is.True,
            "Test project should be deleted during cleanup.");
    }
}
