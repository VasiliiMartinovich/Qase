using NUnit.Framework;
using Qase.Framework.Core.Pages;
using Qase.Framework.Core.Pages.Authentication;
using Qase.Tests.Configuration;
using Qase.Tests.Infrastructure;

namespace Qase.Tests;

[TestFixture]
public class LogoutTests : UiBaseTest
{
    [SetUp]
    public void SetUp()
    {
        var loginPage =  new LoginPage();
        var projectsPage = loginPage
            .EnterEmail(TestSettings.Username)
            .EnterPassword(TestSettings.Password)
            .LoginSuccessfully();
    }
    
    [Test]
    public void SuccessLogOut()
    {
        var projectsPage = new ProjectsPage();
        
        var loginPageAfterLogout = new NavigationMenu()
            .OpenUserMenu()
            .ClickLogOut();
        Assert.That(
            loginPageAfterLogout.LogInPageIsDIsplayed(),
            Is.True,
            "User should be redirected to the login page after logout.");
    }
}