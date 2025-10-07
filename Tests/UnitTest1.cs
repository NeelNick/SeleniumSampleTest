//using Microsoft.VisualStudio.TestTools.UnitTesting;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
//using OpenQA.Selenium.Chrome;
using System;
using System.Drawing;
using UnitTestProject1.Configutrations;
using UnitTestProject1.Tests;

namespace UnitTestProject1
{
    [TestFixture(Environments.QA)]
    public class UnitTest1 : BaseTestClass
    {
        private IWebDriver driver;
        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            //driver.Navigate().GoToUrl("https://www.federated.ca/");
            driver.Navigate().GoToUrl(CurrentEnvironmentURL);
        }
        [Test]
        public void CheckGetMyQuote()
        {
            IWebElement btnGetQuote = driver.FindElement(By.XPath("//span[@class='elementor-button-text' and text()='Get a quote now']"));
            // to check position
            Point location = btnGetQuote.Location;
            int xCoordinate = location.X;
            int yCoordinate = location.Y;

            //to check navigation 
            //if it contains href
            string hrefvalue = btnGetQuote.GetAttribute("href");
            Assert.Equals("Get a quote now", btnGetQuote.Text);
           
        }
        [TearDown]
        public void TearDown()
        {
            driver.Quit();
        }
    }
}
