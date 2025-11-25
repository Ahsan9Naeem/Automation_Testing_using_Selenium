using AutomationProjectTest.WebApp.SelectHotelPage;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Configuration;


namespace AutomationProjectTest
{
    [TestClass]
    public class TestExecution
    {
        #region Setups and Cleanups

        public TestContext instance;
        public TestContext TestContext
        {
            set { instance = value; }
            get { return instance;  } 
        }
        [ClassInitialize()]
        public static void ClassInit(TestContext context)
        {


        }
        [ClassCleanup()]
        public static void ClassCleanup()
        { 
        
        }

        [TestInitialize()]
        public void TestInit()
        {
            CorePage.SeleniumInit("Chrome");//ConfigurationManager.AppSettings["Browser"].ToString()
        }
        [TestCleanup()]
        public void TestCleanup()
        {
            CorePage.driver.Close();
        }
        #endregion

        //  IWebDriver driver = new ChromeDriver();
        LoginPage loginpage = new LoginPage();
        SearchPage searchpage = new SearchPage();
        SelectPage selectpage = new SelectPage();
        BookingPage bookingpage = new BookingPage();
        ForgotText forgottext = new ForgotText();
        ChangePassPage changepasspage = new ChangePassPage();
        LogoutPage logoutpage = new LogoutPage();
        BackButton backbutton = new BackButton();

        [TestMethod]
        public void LoginWithValidUserValidPassword_TC001()
        {
            loginpage.Login("https://adactinhotelapp.com/", "ahsantester", "Ahsan123");
            string actualText = CorePage.driver.FindElement(By.ClassName("welcome_menu")).Text;
            Assert.AreEqual("Welcome to Adactin Group of Hotels", actualText);
        }
       
        [TestMethod]
        public void LoginWithInvalidUserInvalidPassword_TC002()
        {
            loginpage.Login("https://adactinhotelapp.com/", "ahsantester", "Ahsan1234");
            string actualText = CorePage.driver.FindElement(By.ClassName("auth_error")).Text;
            Assert.AreEqual("Invalid Login details or Your Password might have expired. Click here to reset your password", actualText);
        }

        [TestMethod]
        public void SearchHotel_TC001()
        {
            loginpage.Login("https://adactinhotelapp.com/", "ahsantester", "Ahsan123");
            searchpage.SearchHotel();
        }

        [TestMethod]
        public void SelectHotel_TC001()
        {
            loginpage.Login("https://adactinhotelapp.com/", "ahsantester", "Ahsan123");
            searchpage.SearchHotel();
            selectpage.SelectHotel();
        }
       
        [TestMethod]
        public void BookHotel_TC001()
        {
            loginpage.Login("https://adactinhotelapp.com/", "ahsantester", "Ahsan123");
            searchpage.SearchHotel();
            selectpage.SelectHotel();
            bookingpage.BookHotel();
        }
        [TestMethod]
        public void Forgotpassword_001()
        {
            loginpage.Login("https://adactinhotelapp.com/", "ahsantester", "Ahsan123");
            forgottext.Forgotpassword();
        }

        [TestMethod]
        public void ChangePass_001()
        {
            loginpage.Login("https://adactinhotelapp.com/", "ahsantester", "Ahsan123");
            forgottext.Forgotpassword();
            changepasspage.ChangePass();
        }

        [TestMethod]
        public void LogoutText_001()
        {
            loginpage.Login("https://adactinhotelapp.com/", "ahsantester", "Ahsan123");
            logoutpage.LogoutText();

        }

        [TestMethod]
        public void BackText()
        {
            loginpage.Login("https://adactinhotelapp.com/", "ahsantester", "Ahsan123");
            searchpage.SearchHotel();
            selectpage.SelectHotel();
            backbutton.BackText();

        }

    }


}
