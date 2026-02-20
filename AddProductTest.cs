using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace DemoSelenium;

[TestFixture]
public class AddProductTest
{
    private IWebDriver? _driver;

    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        GenReport.GetInstance("AddProductTest");
    }

    [SetUp]
    public void Setup()
    {
        GenReport.CreateTest(TestContext.CurrentContext.Test.Name, "Add new product to the system");
        GenReport.LogInfo("Initializing ChromeDriver");
        var options = new ChromeOptions();
        options.BrowserVersion = "144";
        _driver = new ChromeDriver(options);
        GenReport.LogPass("ChromeDriver initialized successfully");
    }

    [Test]
    public void AddProduct()
    {
        GenReport.LogInfo("Navigating to https://kt1.hksolution.io.vn/");
        _driver!.Navigate().GoToUrl("https://kt1.hksolution.io.vn/");
        _driver.Manage().Window.Maximize();
        GenReport.LogPass("Page loaded and window maximized");

        GenReport.LogInfo("Clicking Login link");
        var loginLink = _driver.FindElement(By.LinkText("Login"));
        loginLink.Click();
        GenReport.LogPass("Login link clicked");

        GenReport.LogInfo("Entering username: hoangnhut123");
        var idInput = _driver.FindElement(By.Name("id"));
        idInput.Click();
        idInput.SendKeys("hoangnhut123");
        GenReport.LogPass("Username entered");

        GenReport.LogInfo("Entering password");
        var passwordInput = _driver.FindElement(By.Name("password"));
        passwordInput.Click();
        passwordInput.SendKeys("Abc123456@");
        GenReport.LogPass("Password entered");

        GenReport.LogInfo("Clicking Login button");
        var loginButton = _driver.FindElement(By.CssSelector(".login-form-grids input:nth-child(5)"));
        loginButton.Click();
        GenReport.LogPass("Login button clicked - User logged in");

        GenReport.LogInfo("Opening Product menu");
        var productMenu = _driver.FindElement(By.CssSelector("li:nth-child(5) p"));
        productMenu.Click();
        GenReport.LogPass("Product menu opened");

        GenReport.LogInfo("Entering product name: Cà Phê Tây Nguyên");
        var nameInput = _driver.FindElement(By.Id("name"));
        nameInput.Click();
        nameInput.SendKeys("Cà Phê Tây Nguyên");
        GenReport.LogPass("Product name entered");

        GenReport.LogInfo("Entering unit price: 5");
        var unitPriceInput = _driver.FindElement(By.Id("unitPrice"));
        unitPriceInput.SendKeys("12");
        unitPriceInput.Click();
        unitPriceInput.Clear();
        unitPriceInput.SendKeys("5");
        GenReport.LogPass("Unit price entered");

        GenReport.LogInfo("Entering discount: 4");
        var discountInput = _driver.FindElement(By.Id("discount"));
        discountInput.Click();
        discountInput.SendKeys("4");
        GenReport.LogPass("Discount entered");

        GenReport.LogInfo("Entering quantity: 2");
        var quantityInput = _driver.FindElement(By.Id("quantity"));
        quantityInput.Click();
        quantityInput.SendKeys("2");
        GenReport.LogPass("Quantity entered");

        GenReport.LogInfo("Entering product date: 02/02/2026");
        var productDateInput = _driver.FindElement(By.Id("productDate"));
        productDateInput.Click();
        productDateInput.Clear();
        productDateInput.SendKeys("02/02/2026");
        GenReport.LogPass("Product date entered");

        GenReport.LogInfo("Selecting supplier: Nhà cung cấp 2");
        var supplierDropdown = _driver.FindElement(By.Id("supplier.id"));
        var supplierOption = supplierDropdown.FindElement(By.CssSelector("option[value='33']"));
        GenReport.LogPass("Supplier selected");

        GenReport.LogInfo("Selecting category: Cafe");
        var categoryDropdown = _driver.FindElement(By.Id("category.id"));
        categoryDropdown.Click();
        System.Threading.Thread.Sleep(300);
        var categoryOption = categoryDropdown.FindElement(By.CssSelector("option[value='34']"));
        categoryOption.Click();
        GenReport.LogPass("Category selected");

        GenReport.LogInfo("Uploading product image: Logo.png");
        var fileInput = _driver.FindElement(By.Id("files"));
        fileInput.SendKeys("F:\\Demo\\C\\DemoSelenium\\img\\Logo.png");
        GenReport.LogPass("Product image uploaded");

        GenReport.LogInfo("Entering description: Rat ngon");
        var descriptionInput = _driver.FindElement(By.Id("description"));
        descriptionInput.Click();
        descriptionInput.SendKeys("Rat ngon");
        GenReport.LogPass("Description entered");

        Thread.Sleep(5000);
        
        GenReport.LogInfo("Clicking Add Product button");
        var submitButton = _driver.FindElement(By.CssSelector(".btn-info"));
        submitButton.Click();
        GenReport.LogPass("Add Product button clicked - Product added successfully");
    }

    [TearDown]
    public void TearDown()
    {
        var status = TestContext.CurrentContext.Result.Outcome.Status;
        var message = TestContext.CurrentContext.Result.Message;
        
        GenReport.SetTestResult(status, message);
        GenReport.LogInfo("Closing browser");
        
        _driver?.Quit();
        _driver?.Dispose();
    }
    
    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        GenReport.FlushReport();
        GenReport.Reset();
    }
}

