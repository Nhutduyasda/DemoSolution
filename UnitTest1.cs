using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using WebDriverManager.Helpers;
using System.IO;
using DemoSelenium;


namespace DemoSolution
{
    [TestFixture]
    public class Tests
    {
        private IWebDriver? _driver;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            GenReport.GetInstance("UnitTests");
        }

        [SetUp]
        public void Setup()
        {
            GenReport.CreateTest(TestContext.CurrentContext.Test.Name, "Automated UI test execution");
            GenReport.LogInfo("Initializing ChromeDriver");
            var options = new ChromeOptions();
            options.BrowserVersion = "144";
            _driver = new ChromeDriver(options);
            GenReport.LogPass("ChromeDriver initialized successfully");
        }

        [Test]
        public void LoginTestWithAdminAccount()
        {
            GenReport.LogInfo("Navigating to https://kt1.hksolution.io.vn/");
            _driver!.Navigate().GoToUrl("https://kt1.hksolution.io.vn/");
            _driver.Manage().Window.Maximize();
            GenReport.LogPass("Page loaded and window maximized");

            GenReport.LogInfo("Clicking Login link");
            var loginLink = _driver.FindElement(By.CssSelector("body > div:nth-child(6) > div:nth-child(1) > div:nth-child(2) > ul:nth-child(1) > li:nth-child(2) > a:nth-child(1)"));
            loginLink.Click();
            GenReport.LogPass("Login link clicked");

            System.Threading.Thread.Sleep(1000);

            GenReport.LogInfo("Entering username: admin2nd");
            var idInput = _driver.FindElement(By.CssSelector("input[name='id']"));
            idInput.SendKeys("admin2nd");
            GenReport.LogPass("Username entered");

            GenReport.LogInfo("Entering password");
            var passwordInput = _driver.FindElement(By.CssSelector("input[name='password']"));
            passwordInput.SendKeys("Abc@123456");
            GenReport.LogPass("Password entered");

            System.Threading.Thread.Sleep(1000);

            GenReport.LogInfo("Clicking Login button");
            var loginButton = _driver.FindElement(By.CssSelector("input[value='Login']"));
            loginButton.Click();
            GenReport.LogPass("Login button clicked");

            System.Threading.Thread.Sleep(1000);

            GenReport.LogInfo("Verifying dashboard elements are displayed");
            var element1 = _driver.FindElement(By.CssSelector("div[class='row'] div:nth-child(1) div:nth-child(1) div:nth-child(1)"));
            Assert.That(element1.Displayed, Is.True);
            GenReport.LogPass("Dashboard element 1 is displayed");

            var element2 = _driver.FindElement(By.CssSelector("div[class='main-panel'] div:nth-child(2) div:nth-child(1) div:nth-child(1) h4:nth-child(1)"));
            Assert.That(element2.Displayed, Is.True);
            GenReport.LogPass("Dashboard element 2 is displayed - Login successful");

            Assert.Pass();
        }

        [Test]
        public void VerifySuccessfulProductCreationWithValidData_HappyPath()
        {
            GenReport.LogInfo("Navigating to https://kt1.hksolution.io.vn/");
            _driver!.Navigate().GoToUrl("https://kt1.hksolution.io.vn/");
            _driver.Manage().Window.Maximize();
            GenReport.LogPass("Page loaded and window maximized");

            GenReport.LogInfo("Clicking menu list");
            var menuList = _driver.FindElement(By.CssSelector(".agile-login > ul"));
            menuList.Click();
            System.Threading.Thread.Sleep(500);
            GenReport.LogPass("Menu list clicked");

            GenReport.LogInfo("Clicking Login link");
            var loginLink = _driver.FindElement(By.LinkText("Login"));
            loginLink.Click();
            System.Threading.Thread.Sleep(1000);
            GenReport.LogPass("Login link clicked");

            GenReport.LogInfo("Entering username: nhutduy051");
            var idInputField = _driver.FindElement(By.Name("id"));
            idInputField.Click();
            System.Threading.Thread.Sleep(300);
            idInputField.SendKeys("nhutduy051");
            System.Threading.Thread.Sleep(500);
            GenReport.LogPass("Username entered");

            GenReport.LogInfo("Entering password");
            var passwordInput = _driver.FindElement(By.Name("password"));
            passwordInput.SendKeys("Nhutduy0501@");
            System.Threading.Thread.Sleep(500);
            GenReport.LogPass("Password entered");

            GenReport.LogInfo("Clicking Login button");
            var loginButton = _driver.FindElement(By.CssSelector(".login-form-grids input:nth-child(5)"));
            loginButton.Click();
            System.Threading.Thread.Sleep(2000);
            GenReport.LogPass("Login button clicked - User logged in");

            GenReport.LogInfo("Clicking Dashboard menu");
            var dashboardMenu = _driver.FindElement(By.CssSelector("li:nth-child(1) p:nth-child(2)"));
            dashboardMenu.Click();
            System.Threading.Thread.Sleep(1000);
            GenReport.LogPass("Dashboard menu clicked");

            GenReport.LogInfo("Clicking Products menu");
            var productsMenu = _driver.FindElement(By.CssSelector("li:nth-child(5) p"));
            productsMenu.Click();
            System.Threading.Thread.Sleep(1000);
            GenReport.LogPass("Products menu opened");

            GenReport.LogInfo("Entering product name: con chó");
            var nameInputField = _driver.FindElement(By.Id("name"));
            nameInputField.Click();
            System.Threading.Thread.Sleep(300);
            nameInputField.SendKeys("con chó");
            System.Threading.Thread.Sleep(500);
            GenReport.LogPass("Product name entered");

            GenReport.LogInfo("Entering unit price: 1000");
            var unitPriceField = _driver.FindElement(By.Id("unitPrice"));
            unitPriceField.Click();
            System.Threading.Thread.Sleep(300);
            unitPriceField.SendKeys("1000");
            System.Threading.Thread.Sleep(500);
            GenReport.LogPass("Unit price entered");

            GenReport.LogInfo("Entering discount: 10");
            var discountField = _driver.FindElement(By.Id("discount"));
            discountField.Click();
            System.Threading.Thread.Sleep(300);
            discountField.SendKeys("10");
            System.Threading.Thread.Sleep(500);
            GenReport.LogPass("Discount entered");

            GenReport.LogInfo("Entering quantity: 100");
            var quantityField = _driver.FindElement(By.Id("quantity"));
            quantityField.Click();
            System.Threading.Thread.Sleep(300);
            quantityField.SendKeys("100");
            System.Threading.Thread.Sleep(500);
            GenReport.LogPass("Quantity entered");

            GenReport.LogInfo("Entering product date: 1/29/2026");
            var productDateField = _driver.FindElement(By.Id("productDate"));
            productDateField.Click();
            System.Threading.Thread.Sleep(300);
            productDateField.Click();
            System.Threading.Thread.Sleep(300);
            productDateField.SendKeys("1/29/2026");
            System.Threading.Thread.Sleep(1000);
            GenReport.LogPass("Product date entered");

            GenReport.LogInfo("Selecting supplier with value '33'");
            var supplierDropdown = _driver.FindElement(By.Id("supplier.id"));
            var supplierOption = supplierDropdown.FindElement(By.CssSelector("option[value='33']"));
            supplierOption.Click();
            System.Threading.Thread.Sleep(500);
            GenReport.LogPass("Supplier selected");

            GenReport.LogInfo("Selecting category with value '34'");
            var categoryDropdown = _driver.FindElement(By.Id("category.id"));
            categoryDropdown.Click();
            System.Threading.Thread.Sleep(300);
            var categoryOption = categoryDropdown.FindElement(By.CssSelector("option[value='34']"));
            categoryOption.Click();
            System.Threading.Thread.Sleep(500);
            GenReport.LogPass("Category selected");

            GenReport.LogInfo("Uploading product image: CafeDa.png");
            var fileUploadInput = _driver.FindElement(By.Id("files"));
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestData", "CafeDa.png");
            if (File.Exists(filePath))
            {
                fileUploadInput.SendKeys(filePath);
                GenReport.LogPass("Product image uploaded successfully");
            }
            else
            {
                GenReport.LogWarning($"Image file not found at path: {filePath}");
            }
            System.Threading.Thread.Sleep(1000);

            GenReport.LogInfo("Entering product description: Con chó biết đi");
            var descriptionField = _driver.FindElement(By.Id("description"));
            descriptionField.Click();
            System.Threading.Thread.Sleep(300);
            descriptionField.SendKeys("Con chó biết đi");
            System.Threading.Thread.Sleep(500);
            GenReport.LogPass("Product description entered");

            GenReport.LogInfo("Clicking Submit button");
            var submitButton = _driver.FindElement(By.CssSelector(".btn-info"));
            submitButton.Click();
            System.Threading.Thread.Sleep(2000);
            GenReport.LogPass("Submit button clicked");

            GenReport.LogInfo("Verifying successful product creation");
            var currentUrl = _driver.Url;
            Assert.That(currentUrl, Does.Contain("product").Or.Contain("success"));
            GenReport.LogPass("Product created successfully - URL verified");

            Assert.Pass();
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
}