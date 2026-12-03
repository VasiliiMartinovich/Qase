using OpenQA.Selenium;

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
    private static readonly By StepActionField = By.CssSelector("[contenteditable='true'][data-placeholder='Step action']");
    private static readonly By DataField = By.CssSelector("[contenteditable='true'][data-placeholder='Data']");
    private static readonly By ExpectedResultField = By.CssSelector("[contenteditable='true'][data-placeholder='Expected result']");
    private static readonly By SaveBtn = By.Id("save-case");
   
    public CreateCasePage() : base(CreateCaseHeader)
    {
    }
    
    public CreateCasePage EnterTitle(string title)
    {
        Type(TitleField, title);
        return this;
    }
    
    public CreateCasePage SelectStatus(string status)
    {
        SelectDropdownOption(StatusDropdown, status);
        return this;
    }

    public CreateCasePage SelectSeverity(string severity)
    {
        SelectDropdownOption(SeverityDropdown, severity);
        return this;
    }

    public CreateCasePage SelectPriority(string priority)
    {
        SelectDropdownOption(PriorityDropdown, priority);
        return this;
    }
    
    public CreateCasePage SelectLayer(string layer)
    {
        SelectDropdownOption(LayerDropdown, layer);
        return this;
    }
    
    public CreateCasePage SelectFlaky(string flaky)
    {
        SelectDropdownOption(IsFlakyDropdown, flaky);
        return this;
    }
    
    public CreateCasePage SelectType(string type)
    {
        SelectDropdownOption(TypeDropdown, type);
        return this;
    }
    
    public CreateCasePage SelectBehavior(string behavior)
    {
        SelectDropdownOption(BehaviorDropdown, behavior);
        return this;
    }

    public CreateCasePage SelectAutomationStatus(string status)
    {
        SelectDropdownOption(AutomationStatusDropdown, status);
        return this;
    }
    
    public CreateCasePage AddNewStep()
    {
        Click(NewStepButton);
        return this;
    }
    
    public CreateCasePage EnterStepAction(string action)
    {
        Type(StepActionField, action);
        return this;
    }

    public CreateCasePage EnterStepData(string data)
    {
        Type(DataField, data);
        return this;
    }

    public CreateCasePage EnterExpectedResult(string expectedResult)
    {
        Type(ExpectedResultField, expectedResult);
        return this;
    }
    
    public CreateCasePage SaveCase()
    {
        Click(SaveBtn);
        return this;
    }
}