using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CloudQA.SeleniumTests.PageObjects;

public class PracticeFormPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;
    private const string BaseUrl = "https://app.cloudqa.io/home/AutomationPracticeForm";

    public PracticeFormPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
    }

    public void NavigateTo()
    {
        _driver.Navigate().GoToUrl(BaseUrl);
        _wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").Equals("complete"));
    }

    /// <summary>
    /// Finds the Last Name field using multiple fallback strategies.
    /// Tries: label text, placeholder, name attribute, position, and context-based matching.
    /// </summary>
    private IWebElement FindLastNameField()
    {
        var strategies = new Func<IWebElement>[]
        {
            // Strategy 1: Find by associated label containing "Last Name"
            () => _driver.FindElement(By.XPath("//label[contains(text(), 'Last Name')]/following-sibling::input | //label[contains(text(), 'Last Name')]/..//input")),
            // Strategy 2: Find by placeholder text
            () => _driver.FindElement(By.XPath("//input[contains(@placeholder, 'Last') or contains(@placeholder, 'last')]")),
            // Strategy 3: Find by name attribute
            () => _driver.FindElement(By.XPath("//input[contains(@name, 'last') or contains(@name, 'Last') or @name='lname' or @name='lastName']")),
            // Strategy 4: Find as second text input in form (assuming First Name is first)
            () => _driver.FindElement(By.XPath("(//form//input[@type='text'])[2]")),
            // Strategy 5: Find by proximity to "Last Name" text
            () => _driver.FindElement(By.XPath("//*[contains(text(), 'Last Name')]/ancestor::*[1]//input | //*[contains(text(), 'Last Name')]/following::input[1]"))
        };

        return FindElementWithFallback(strategies, "Last Name field");
    }

    /// <summary>
    /// Finds the Gender radio button using multiple fallback strategies.
    /// Tries: label text, value attribute, name attribute, and context-based matching.
    /// </summary>
    private IWebElement FindGenderRadioButton(string gender)
    {
        var strategies = new Func<IWebElement>[]
        {
            // Strategy 1: Find radio button by label text
            () => _driver.FindElement(By.XPath($"//label[contains(text(), '{gender}')]/input[@type='radio'] | //input[@type='radio' and @value='{gender.ToLower()}']")),
            // Strategy 2: Find by value attribute matching gender
            () => _driver.FindElement(By.XPath($"//input[@type='radio' and (contains(@value, '{gender}') or contains(@value, '{gender.ToLower()}'))]")),
            // Strategy 3: Find radio with name "gender" and specific value
            () => _driver.FindElement(By.XPath($"//input[@type='radio' and contains(@name, 'gender')]/parent::label[contains(text(), '{gender}')]")),
            // Strategy 4: Find by id containing gender value
            () => _driver.FindElement(By.XPath($"//input[@type='radio' and contains(@id, '{gender.ToLower()}')]")),
            // Strategy 5: Find radio button near text containing gender
            () => _driver.FindElement(By.XPath($"//*[contains(text(), '{gender}')]/input[@type='radio'] | //*[contains(text(), '{gender}')]//preceding-sibling::input[@type='radio'][1]"))
        };

        return FindElementWithFallback(strategies, $"Gender radio button ({gender})");
    }

    /// <summary>
    /// Finds the Date of Birth field using multiple fallback strategies.
    /// Tries: label text, type attribute, placeholder, name attribute, and context-based matching.
    /// </summary>
    private IWebElement FindDateOfBirthField()
    {
        var strategies = new Func<IWebElement>[]
        {
            // Strategy 1: Find by input type date
            () => _driver.FindElement(By.XPath("//input[@type='date']")),
            // Strategy 2: Find by label containing "Date of Birth" or "DOB"
            () => _driver.FindElement(By.XPath("//label[contains(text(), 'Date of Birth') or contains(text(), 'DOB')]/following-sibling::input | //label[contains(text(), 'Date of Birth') or contains(text(), 'DOB')]/..//input")),
            // Strategy 3: Find by placeholder text
            () => _driver.FindElement(By.XPath("//input[contains(@placeholder, 'Date') or contains(@placeholder, 'Birth') or contains(@placeholder, 'DOB')]")),
            // Strategy 4: Find by name attribute
            () => _driver.FindElement(By.XPath("//input[contains(@name, 'dob') or contains(@name, 'DOB') or contains(@name, 'birth') or @name='dateOfBirth']")),
            // Strategy 5: Find by proximity to "Date of Birth" text
            () => _driver.FindElement(By.XPath("//*[contains(text(), 'Date of Birth')]/ancestor::*[1]//input | //*[contains(text(), 'Date of Birth')]/following::input[1]"))
        };

        return FindElementWithFallback(strategies, "Date of Birth field");
    }

    /// <summary>
    /// Generic fallback mechanism that tries multiple strategies to locate an element.
    /// Returns the first successfully located and displayed element.
    /// </summary>
    private IWebElement FindElementWithFallback(Func<IWebElement>[] strategies, string fieldName)
    {
        foreach (var strategy in strategies)
        {
            try
            {
                var element = _wait.Until(d =>
                {
                    try
                    {
                        var el = strategy();
                        return el.Displayed ? el : null;
                    }
                    catch
                    {
                        return null;
                    }
                });

                if (element != null)
                {
                    return element;
                }
            }
            catch (WebDriverTimeoutException)
            {
                continue;
            }
        }

        throw new NoSuchElementException($"Could not locate {fieldName} using any fallback strategy");
    }

    // Public methods to interact with Last Name field
    public void EnterLastName(string lastName)
    {
        var element = FindLastNameField();
        element.Clear();
        element.SendKeys(lastName);
    }

    public string GetLastNameValue()
    {
        var element = FindLastNameField();
        return element.GetAttribute("value") ?? string.Empty;
    }

    // Public methods to interact with Gender radio buttons
    public void SelectGender(string gender)
    {
        var element = FindGenderRadioButton(gender);
        if (!element.Selected)
        {
            // Click the radio button or its parent label
            try
            {
                element.Click();
            }
            catch (ElementClickInterceptedException)
            {
                // If direct click fails, try JavaScript click
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", element);
            }
        }
    }

    public bool IsGenderSelected(string gender)
    {
        var element = FindGenderRadioButton(gender);
        return element.Selected;
    }

    // Public methods to interact with Date of Birth field
    public void EnterDateOfBirth(string date)
    {
        var element = FindDateOfBirthField();
        element.Clear();
        element.SendKeys(date);
    }

    public string GetDateOfBirthValue()
    {
        var element = FindDateOfBirthField();
        return element.GetAttribute("value") ?? string.Empty;
    }
}
