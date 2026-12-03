using OpenQA.Selenium;
using Qase.Framework.Core.Pages.Projects;

namespace Qase.Framework.Core.Pages;

public class ProjectsPage : LoadablePage
{
    private static readonly By ProjectsHeader = By.CssSelector("h1._5GG77s");
    private static readonly By CreateNewProjectBtn = By.XPath("//button[.//span[normalize-space()='Create new project']]");
    private static readonly By SearchInput = By.CssSelector("[placeholder='Search for projects']");
    private static readonly By AddFilterBtn = By.XPath("//span[normalize-space()='Add filter']");
    private static readonly By ListViewBtn = By.CssSelector("[data-icon='list']");
    private static readonly By CellViewBtn = By.CssSelector("[data-icon='table-cells']");
    private static readonly By MoreOptionsBtn = By.XPath("//svg[@data-icon='ellipsis-vertical']/ancestor::button");
    private static readonly By RemoveBtn = By.CssSelector("[data-testid='remove']");
    private static By ProjectRow(string projectCode) => By.XPath($"//tr[.//a[@href='/project/{projectCode}']]");

    private static By ProjectMenuButton(string projectCode) => By.XPath(
            $"//tr[.//a[@href='/project/{projectCode}']]//button[@aria-label='Open action menu']");
    private static By ProjectLink(string projectName) =>
        By.XPath($"//a[normalize-space()='{projectName}']");
    
    public ProjectsPage() : base(ProjectsHeader)
    {
    }
    
    public bool IsDisplayed()
    {
        return Driver.FindElement(ProjectsHeader).Displayed;
    }
    
    public NavigationMenu NavigationMenu => new NavigationMenu();
    
    public CreateProjectForm ClickCreateNewProjectBtn()
    {
        Click(CreateNewProjectBtn);
        return new CreateProjectForm();
    }
    
    public bool IsProjectDisplayed(string projectName)
    {
        var projectLink = FindVisibleElement(ProjectLink(projectName));
        return projectLink.Displayed;
    }
    
    public DeleteProjectDialog ClickRemoveProject(string projectCode)
    {
        Click(ProjectMenuButton(projectCode));
        Click(RemoveBtn);

        return new DeleteProjectDialog();
    }

    public bool WaitUntilProjectIsRemoved(string projectCode)
    {
        return Wait.Until(driver => driver.FindElements(ProjectRow(projectCode)).Count == 0);
    }
    
}