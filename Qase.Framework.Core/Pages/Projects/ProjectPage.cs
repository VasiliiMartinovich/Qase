using OpenQA.Selenium;

namespace Qase.Framework.Core.Pages.Projects;

public class ProjectPage : LoadablePage
{
    private static readonly By ProjectHeader = By.CssSelector("h1.ByXYSI");
    private static readonly By CreateCaseBtn = By.LinkText("Create new case");
    private static By TestCaseTitle(string title) => By.XPath($"//span[normalize-space()='{title}']");

    public ProjectPage() : base(ProjectHeader)
    {
    }

    public bool IsProjectUrlCorrect(string projectCode)
    {
        var expectedPath = $"/project/{projectCode}";

        return Wait.Until(driver =>
        {
            var currentPath = new Uri(driver.Url).AbsolutePath.TrimEnd('/');
            return currentPath.Equals(expectedPath, StringComparison.OrdinalIgnoreCase);
        });
    }
    
    public string GetProjectCode()
    {
        var currentUrl = Driver.Url;
        return new Uri(currentUrl).Segments.Last().TrimEnd('/');
    }

    public bool IsProjectHeaderCorrect(string projectCode)
    {
        var header = FindVisibleElement(ProjectHeader);
        return header.Text.Contains(projectCode);
    }

    public CreateCasePage ClickCreateCaseBtn()
    {
        Click(CreateCaseBtn);
        return new CreateCasePage();
    }
    
    public bool IsTestCaseDisplayed(string title)
    {
        return Wait.Until(driver =>
            driver.FindElements(TestCaseTitle(title))
                .Any(element => element.Displayed));
    }
}