using NUnit.Framework;
using Qase.Framework.Core.Pages;
using Qase.Framework.Core.Pages.Authentication;
using Qase.Tests.Configuration;
using Reqnroll;

namespace Qase.Tests.StepDefinitions.Authentication;

[Binding]
public class LoginSteps
{
    private LoginPage _loginPage = null!;
    private ProjectsPage _projectsPage = null!;
    

    [Given("the Qase login page is displayed")]
    public void GivenTheQaseLoginPageIsDisplayed()
    {
        _loginPage = new LoginPage();
    }

    [When("I log in with valid credentials")]
    public void WhenILogInWithValidCredentials()
    {
        _projectsPage = _loginPage
            .EnterEmail(TestSettings.Username)
            .EnterPassword(TestSettings.Password)
            .LoginSuccessfully();
    }

    [Then("the Projects page should be displayed")]
    public void ThenTheProjectsPageShouldBeDisplayed()
    {
        Assert.That(_projectsPage.IsDisplayed(), Is.True);
    }

    [When("I log in with invalid credentials")]
    public void WhenILogInWithInvalidCredentials()
    {
        _loginPage = _loginPage
            .EnterEmail(TestSettings.Username)
            .EnterPassword("1274948J!")
            .ClickSignInBtn();
    }
    
    [Then("the Reset password page is displayed")]
    public void ThenTheResetPasswordPageIsDisplayed()
    {
        Assert.That(_loginPage.IsInvalidCredentialsErrorDisplayed(), Is.True, "Invalid credentials error message was not displayed");
    }
}