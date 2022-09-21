using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading;

using OpenQA.Selenium.Chrome;
using OpenQA.Selenium;
using System.Reflection.Emit;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System.Collections.Generic;
using System;


namespace Assign_8
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
            IWebDriver driver = new ChromeDriver();

            driver.Url = "https://adactinhotelapp.com/";

            driver.FindElement(By.Id("username")).SendKeys("AmirTester");

            driver.FindElement(By.Id("password")).SendKeys("AmirTester");

            driver.FindElement(By.Id("login")).Click();

            driver.Close();

        }
        [TestMethod]

        public void TestMethod2()

        {

            IWebDriver driver = new ChromeDriver();

            driver.Url = "https://adactinhotelapp.com/";

            driver.FindElement(By.Id("username")).SendKeys("AmirTester");

            driver.FindElement(By.Id("password")).SendKeys("AmirTester");

            driver.FindElement(By.Id("login")).Click();

            driver.Close();

        }
        [TestMethod]

        public void TestMethod3()

        {

            IWebDriver driver = new ChromeDriver();

            driver.Url = "https://adactinhotelapp.com/";

            driver.FindElement(By.Id("username")).SendKeys("AmirTester");

            driver.FindElement(By.Id("username")).Clear();

            driver.FindElement(By.Id("login")).Click();

            driver.Close();

        }
        [TestMethod]

        public void Test001()

        {

            IWebDriver driver = new ChromeDriver();

            driver.Url = "https://demoqa.com/browser-windows";

            driver.FindElement(By.Id("tabButton")).Click();

            driver.SwitchTo().Window(driver.WindowHandles[1]);

            string text = driver.FindElement(By.Id("sampleHeading")).Text;

            Console.WriteLine(text);

            Thread.Sleep(5000);

            driver.Quit();

        }
        [TestMethod]

        public void TestMethod5()

        {

            IWebDriver driver = new ChromeDriver();

            driver.Url = "https://adactinhotelapp.com/";

            var Btn = driver.FindElement(By.Id("login"));

            bool Element_Enabled = Btn.Enabled;

            Assert.IsTrue(Element_Enabled);

        }

        [TestMethod]

        public void TestMethod8()

        {

            IWebDriver driver = new ChromeDriver();

            driver.Url = "https://adactinhotelapp.com/";

            var Btn = driver.FindElement(By.Id("login"));

            bool Element_Displayed = Btn.Displayed;

            Assert.IsTrue(Element_Displayed);

        }
        [TestMethod]

        public void WindowManageCommand()

        {

            IWebDriver driver = new ChromeDriver();

            driver.Url = "https://adactinhotelapp.com/";

            driver.Manage().Window.Maximize();

            driver.Manage().Window.Minimize();

            driver.Manage().Window.FullScreen();

            driver.Close();

        }
        [TestMethod]

        public void BrowserNavigationCommand()

        {

            IWebDriver driver = new ChromeDriver();

            driver.Url = "https://demoqa.com/";

            driver.Navigate().GoToUrl("https://adactinhotelapp.com/");

            //driver.Navigate().Back();

            //driver.Navigate().Forward();

            //driver.Navigate().Refresh();

            driver.Close();

        }

        [TestMethod]

        public void GetElementCommand()

        {

            IWebDriver driver = new ChromeDriver();

            driver.Url = "http://automationpractice.com/index.php?controller=authentication&back=my-account";

            var element = driver.FindElement(By.Id("SubmitLogin"));

            element.GetAttribute("value");

           // element.GetAttribute("text");

            //element.GetAttribute("innerHTML");

        }

        [TestMethod]

        public void GetElementState()

        {

            IWebDriver driver = new ChromeDriver();

            driver.Url = "http://automationpractice.com/index.php?controller=authentication&back=my-account";

            var element = driver.FindElement(By.Id("SubmitLogin"));

            string elementState = element.GetAttribute("Disabled");

            if (elementState == null)

            {

                elementState = "enabled";

            }

            else if (elementState == "true")

            {

                elementState = "disabled";

            }

        }

        [TestMethod]

        public void DriverTearDownCommand()

        {

            IWebDriver driver = new ChromeDriver();

            // DRIVER Tear Down Commands

            driver.Close(); // Close the browser window that the driver has focus of

            driver.Quit(); // Quits all browser windows and Calls Dispose()

            driver.Dispose(); // Closes all browser windows and safely ends the session

        }



        [TestMethod]

        public void TaboutElement()

        {

            IWebDriver driver = new ChromeDriver();

            driver.Url = "https://adactinhotelapp.com/";

            driver.FindElement(By.Id("username")).SendKeys("AmirTester");

            var element = driver.FindElement(By.Id("username"));

            element.SendKeys(Keys.Tab);

            driver.FindElement(By.Id("login")).Click();

            Thread.Sleep(5000);

        }

        [TestMethod]

        public void TakeScreenShot()

        {

            IWebDriver driver = new ChromeDriver();

            driver.Url = "https://adactinhotelapp.com/";

            // Taking a full-screen screenshot

            Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();

            screenshot.SaveAsFile(@".\\Screenshot.png", ScreenshotImageFormat.Png);

        }


    }

}
