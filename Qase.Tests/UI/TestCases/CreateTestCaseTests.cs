using NUnit.Framework;
using Qase.Framework.Core.Enums.TestCases;
using Qase.Framework.Core.Pages;
using Qase.Framework.Core.Pages.Authentication;
using Qase.Framework.Core.Pages.Projects;
using Qase.Tests.Configuration;
using Qase.Tests.Infrastructure;

namespace Qase.Tests.UI.TestCases;

[TestFixture]
public class CreateTestCaseTests : UiBaseTest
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

    private (ProjectPage Page, string ProjectName, string ProjectCode)
        CreateTestProject()
    {
        var projectCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var projectName = $"Manual{projectCode}";

        var projectsPage = new ProjectsPage();

        var createProjectForm = projectsPage.ClickCreateNewProjectBtn();

        var projectPage = createProjectForm
            .EnterProjectName(projectName)
            .EnterProjectCode(projectCode)
            .EnterDescription("Project for creation TC")
            .ClickCreateProject();
        
        return (projectPage, projectName, projectCode);
    }

    [Test]
    public void CreateTestCase()
    {
        var (projectPage, projectName, projectCode) = CreateTestProject();

        Assert.That(projectPage.IsProjectUrlCorrect(projectCode), Is.True,
            "User should be redirected to the created project page.");

        Assert.That(projectPage.IsProjectHeaderCorrect(projectCode), Is.True,
            "Project should be created successfully.");

        var testCaseTitle = $"LoginTest{Guid.NewGuid():N}"[..18];
        
        var createCasePage = projectPage.ClickCreateCaseBtn();
        createCasePage
            .EnterTitle(testCaseTitle)
            .SelectStatus(Status.Actual)
            .SelectSeverity(Severity.Blocker)
            .SelectPriority(Priority.Low)
            .SelectType(CaseType.Smoke)
            .SelectLayer(Layer.E2E)
            .SelectFlaky(IsFlaky.No)
            .SelectBehavior(Behavior.Negative)
            .SelectAutomationStatus(AutomationStatus.Manual)
            .AddNewStep()
            .EnterStepAction("Enter an email")
            .EnterExpectedResult("Email is displayed")
            .AddNewStep()
            .EnterStepAction("Enter password")
            .EnterExpectedResult("Password is displayed")
            .AddNewStep()
            .EnterStepAction("Click on 'Login' button")
            .EnterExpectedResult("User is logged in")
            .ClickSaveCase();
        
        Assert.That(projectPage.IsTestCaseDisplayed(testCaseTitle), Is.True,
            $"Test Case '{testCaseTitle}' should be displayed in the project.");
    }
}