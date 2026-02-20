using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace DemoSelenium;

[TestFixture]
public class LoginTest
{
    private IWebDriver? _driver;
    private List<(string id, string password)>? _testData;

    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        GenReport.GetInstance("LoginTest");
        
        var csvPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "data", "LoginData.csv");
        var fullPath = Path.GetFullPath(csvPath);
        
        var allData = new List<(string id, string password)>();
        var lines = File.ReadAllLines(fullPath);
        
        for (int i = 1; i < lines.Length; i++)
        {
            var parts = lines[i].Split(',');
            if (parts.Length >= 2)
            {
                var id = parts[0].Trim();
                var password = parts[1].Trim();
                
                if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(password))
                {
                    allData.Add((id, password));
                }
            }
        }
        
        var random = new Random();
        _testData = allData.OrderBy(x => random.Next()).Take(5).ToList();
    }

    [SetUp]
    public void Setup()
    {
        GenReport.CreateTest(TestContext.CurrentContext.Test.Name, "Login test with credentials from CSV");
        GenReport.LogInfo("Initializing ChromeDriver");
        var options = new ChromeOptions();
        options.BrowserVersion = "144";
        _driver = new ChromeDriver(options);
        GenReport.LogPass("ChromeDriver initialized successfully");
    }

    [Test, Order(1)]
    public void LoginTest1()
    {
        ExecuteLoginTest(_testData![0]);
    }

    [Test, Order(2)]
    public void LoginTest2()
    {
        ExecuteLoginTest(_testData![1]);
    }

    [Test, Order(3)]
    public void LoginTest3()
    {
        ExecuteLoginTest(_testData![2]);
    }

    [Test, Order(4)]
    public void LoginTest4()
    {
        ExecuteLoginTest(_testData![3]);
    }

    [Test, Order(5)]
    public void LoginTest5()
    {
        ExecuteLoginTest(_testData![4]);
    }

    private void ExecuteLoginTest((string id, string password) credentials)
    {
        GenReport.LogInfo($"Navigating to https://kt1.hksolution.io.vn/");
        _driver!.Navigate().GoToUrl("https://kt1.hksolution.io.vn/");
        _driver.Manage().Window.Maximize();
        GenReport.LogPass("Page loaded and window maximized");

        GenReport.LogInfo("Clicking Login link");
        var loginLink = _driver.FindElement(By.CssSelector("body > div:nth-child(6) > div:nth-child(1) > div:nth-child(2) > ul:nth-child(1) > li:nth-child(2) > a:nth-child(1)"));
        loginLink.Click();
        GenReport.LogPass("Login link clicked");
        
        Thread.Sleep(1000);

        GenReport.LogInfo($"Entering username: {credentials.id}");
        var idInput = _driver.FindElement(By.CssSelector("input[name='id']"));
        idInput.SendKeys(credentials.id);
        GenReport.LogPass("Username entered");

        GenReport.LogInfo("Entering password");
        var passwordInput = _driver.FindElement(By.CssSelector("input[name='password']"));
        passwordInput.SendKeys(credentials.password);
        GenReport.LogPass("Password entered");
        
        Thread.Sleep(1000);

        GenReport.LogInfo("Clicking Login button");
        var loginButton = _driver.FindElement(By.CssSelector("input[value='Login']"));
        loginButton.Click();
        GenReport.LogPass("Login button clicked");
        
        Thread.Sleep(1000);

        GenReport.LogInfo("Verifying login success - checking dashboard elements");
        var element1 = _driver.FindElement(By.CssSelector("div[class='row'] div:nth-child(1) div:nth-child(1) div:nth-child(1) h4:nth-child(1)"));
        Assert.That(element1.Displayed, Is.True);
        GenReport.LogPass("Dashboard element 1 is displayed");

        var element2 = _driver.FindElement(By.CssSelector("div[class='main-panel'] div:nth-child(2) div:nth-child(1) div:nth-child(1) h4:nth-child(1)"));
        Assert.That(element2.Displayed, Is.True);
        GenReport.LogPass("Dashboard element 2 is displayed - Login successful");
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

