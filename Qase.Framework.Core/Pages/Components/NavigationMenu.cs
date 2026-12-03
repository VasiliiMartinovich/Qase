using OpenQA.Selenium;
using Qase.Framework.Core.Pages.Authentication;

namespace Qase.Framework.Core.Pages;

public class NavigationMenu : BasePage
{
    private static readonly By ProjectsMenu = By.CssSelector(".b8HUG7.xmY5KU");
    private static readonly By UserMenuView = By.CssSelector("button[aria-label='user']");
    private static readonly By LogOutButton = By.CssSelector("[data-testid='user-menu-point-sign-out']");
    public NavigationMenu()
    {
        
    }
    
    public ProjectsPage OpenProjects()
    {
        Click(ProjectsMenu);
        return new ProjectsPage();
    }
    
    public NavigationMenu  OpenUserMenu()
    {
        Click(UserMenuView);
        return this;
    }
    
    public LoginPage ClickLogOut()
    {
        Click(LogOutButton);
        return new LoginPage();
    }
}