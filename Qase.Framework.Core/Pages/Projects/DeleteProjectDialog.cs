using System.Linq;
using OpenQA.Selenium;

namespace Qase.Framework.Core.Pages.Projects;

public class DeleteProjectDialog : LoadablePage
{
    private static readonly By DialogHeader =
        By.XPath("//h2[normalize-space()='Delete project']");

    private static readonly By ConfirmationMessage =
        By.XPath("//span[contains(normalize-space(), 'Are you sure that you want to delete the project')]");

    private static readonly By CancelButton =
        By.XPath("//button[.//span[normalize-space()='Cancel']]");

    private static readonly By DeleteProjectButton =
        By.XPath("//button[.//span[normalize-space()='Delete project']]");

    public DeleteProjectDialog() : base(DialogHeader) { }

    public bool IsDisplayed()
    {
        return FindVisibleElement(DialogHeader).Displayed;
    }

    public bool IsConfirmationMessageCorrect(string projectName)
    {
        var message = FindVisibleElement(ConfirmationMessage).Text;

        return message == $"Are you sure that you want to delete the project \"{projectName}\"?";
    }

    public void ClickCancel()
    {
        Click(CancelButton);

        Wait.Until(driver =>
            !driver.FindElements(DialogHeader).Any(element => element.Displayed));
    }

    public void ClickDeleteProject()
    {
        Click(DeleteProjectButton);

        Wait.Until(driver =>
            !driver.FindElements(DialogHeader).Any(element => element.Displayed));
    }
}