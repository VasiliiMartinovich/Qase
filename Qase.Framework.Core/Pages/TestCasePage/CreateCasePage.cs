using OpenQA.Selenium;
using Qase.Framework.Core.Enums.TestCases;
using Type = System.Type;

namespace Qase.Framework.Core.Pages;

public class CreateCasePage : LoadablePage
{
    private static readonly By CreateCaseHeader = By.ClassName("ZXDE2o");
    private static readonly By TitleField = By.Name("title");
    private static By Dropdown(string fieldName) => By.XPath($"//label[normalize-space()='{fieldName}']/following::div[@role='combobox'][1]");

    private static readonly By StatusDropdown = Dropdown("Status");
    private static readonly By SeverityDropdown = Dropdown("Severity");
    private static readonly By PriorityDropdown = Dropdown("Priority");
    private static readonly By LayerDropdown = Dropdown("Layer");
    private static readonly By IsFlakyDropdown = Dropdown("Is flaky");
    private static readonly By TypeDropdown = Dropdown("Type");
    private static readonly By BehaviorDropdown = Dropdown("Behavior");
    private static readonly By AutomationStatusDropdown = Dropdown("Automation status");
    private static readonly By NewStepButton = By.XPath("//button[.//span[normalize-space()='New step']]");
    private static readonly By StepActionFields = By.CssSelector("[contenteditable='true'][data-placeholder='Step action']");

    private static readonly By DataFields = By.CssSelector("[contenteditable='true'][data-placeholder='Data']");

    private static readonly By ExpectedResultFields = By.CssSelector("[contenteditable='true'][data-placeholder='Expected result']");
    private static readonly By SaveBtn = By.Id("save-case");
   
    public CreateCasePage() : base(CreateCaseHeader)
    {
    }
    
    public CreateCasePage EnterTitle(string title)
    {
        Type(TitleField, title);
        return this;
    }
    
    public CreateCasePage SelectStatus(Status status)
    {
        SelectDropdownOption(StatusDropdown, status.ToString());
        return this;
    }

    public CreateCasePage SelectSeverity(Severity severity)
    {
        SelectDropdownOption(SeverityDropdown, severity.ToString());
        return this;
    }

    public CreateCasePage SelectPriority(Priority priority)
    {
        SelectDropdownOption(PriorityDropdown, priority.ToString());
        return this;
    }
    
    public CreateCasePage SelectLayer(Layer layer)
    {
        SelectDropdownOption(LayerDropdown, layer.ToString());
        return this;
    }
    
    public CreateCasePage SelectFlaky(IsFlaky flaky)
    {
        SelectDropdownOption(IsFlakyDropdown, flaky.ToString());
        return this;
    }
    
    public CreateCasePage SelectType(CaseType type)
    {
        SelectDropdownOption(TypeDropdown, type.ToString());
        return this;
    }
    
    public CreateCasePage SelectBehavior(Behavior behavior)
    {
        SelectDropdownOption(BehaviorDropdown, behavior.ToString());
        return this;
    }

    public CreateCasePage SelectAutomationStatus(AutomationStatus status)
    {
        SelectDropdownOption(AutomationStatusDropdown, status.ToString());
        return this;
    }
    
    public CreateCasePage AddNewStep()
    {
        Click(NewStepButton);
        return this;
    }
    
    public CreateCasePage EnterStepAction(string action)
    {
        var fields = Wait.Until(driver =>
        {
            var elements = driver.FindElements(StepActionFields);
            return elements.Count > 0 ? elements : null;
        });

        fields.Last().SendKeys(action);
        return this;
    }

    public CreateCasePage EnterStepData(string data)
    {
        var fields = Wait.Until(driver =>
        {
            var elements = driver.FindElements(DataFields);
            return elements.Count > 0 ? elements : null;
        });

        fields.Last().SendKeys(data);
        return this;
    }

    public CreateCasePage EnterExpectedResult(string expectedResult)
    {
        var fields = Wait.Until(driver =>
        {
            var elements = driver.FindElements(ExpectedResultFields);
            return elements.Count > 0 ? elements : null;
        });

        fields.Last().SendKeys(expectedResult);
        return this;
    }
    
    public CreateCasePage ClickSaveCase()
    {
        Click(SaveBtn);
        return this;
    }
}