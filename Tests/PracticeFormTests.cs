using CloudQA.SeleniumTests.PageObjects;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;

namespace CloudQA.SeleniumTests.Tests;

[TestFixture]
public class PracticeFormTests
{
    private IWebDriver? _driver;
    private PracticeFormPage? _practiceFormPage;

    [SetUp]
    public void Setup()
    {
        new DriverManager().SetUpDriver(new ChromeConfig());

        var options = new ChromeOptions();
        options.AddArgument("--start-maximized");
        options.AddArgument("--disable-notifications");
        options.AddArgument("--disable-popup-blocking");
        
        _driver = new ChromeDriver(options);
        _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        
        _practiceFormPage = new PracticeFormPage(_driver);
        _practiceFormPage.NavigateTo();
    }

    [TearDown]
    public void TearDown()
    {
        _driver?.Quit();
        _driver?.Dispose();
    }

    [Test]
    [Category("FormInput")]
    [Description("Test that Last Name field accepts and retains valid text input")]
    public void Test_LastNameField_ShouldAcceptValidInput()
    {
        const string testLastName = "Smith";

        _practiceFormPage!.EnterLastName(testLastName);
        var actualValue = _practiceFormPage.GetLastNameValue();

        Assert.That(actualValue, Is.EqualTo(testLastName), 
            "Last Name field should contain the entered value");
    }

    [Test]
    [Category("FormInput")]
    [Description("Test that Gender radio button can be selected correctly")]
    public void Test_GenderField_ShouldSelectMaleOption()
    {
        const string selectedGender = "Male";

        _practiceFormPage!.SelectGender(selectedGender);
        var isSelected = _practiceFormPage.IsGenderSelected(selectedGender);

        Assert.That(isSelected, Is.True, 
            $"{selectedGender} radio button should be selected");
    }

    [Test]
    [Category("FormInput")]
    [Description("Test that Date of Birth field accepts valid date input")]
    public void Test_DateOfBirthField_ShouldAcceptValidDate()
    {
        const string testDate = "15-01-1995";

        _practiceFormPage!.EnterDateOfBirth(testDate);
        var actualValue = _practiceFormPage.GetDateOfBirthValue();

        Assert.That(actualValue, Is.Not.Empty, 
            "Date of Birth field should contain a value after input");
        Assert.That(actualValue, Does.Contain("1995").Or.Contain("01").Or.Contain("15"), 
            "Date of Birth field should contain parts of the entered date");
    }

    [Test]
    [Category("Integration")]
    [Description("Integration test to verify all three fields work together correctly")]
    public void Test_AllThreeFields_ShouldWorkTogether()
    {
        const string lastName = "Johnson";
        const string gender = "Female";
        const string dateOfBirth = "20-05-1990";

        _practiceFormPage!.EnterLastName(lastName);
        _practiceFormPage.SelectGender(gender);
        _practiceFormPage.EnterDateOfBirth(dateOfBirth);

        Assert.Multiple(() =>
        {
            Assert.That(_practiceFormPage.GetLastNameValue(), Is.EqualTo(lastName), 
                "Last Name should be populated correctly");
            Assert.That(_practiceFormPage.IsGenderSelected(gender), Is.True, 
                $"{gender} should be selected correctly");
            Assert.That(_practiceFormPage.GetDateOfBirthValue(), Is.Not.Empty, 
                "Date of Birth should be populated");
        });
    }
}
