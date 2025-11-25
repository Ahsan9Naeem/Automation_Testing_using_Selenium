using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationProjectTest
{
    class LogoutPage : CorePage
    {
        By LogoutTxt = By.XPath("/html/body/table[2]/tbody/tr[1]/td[2]/a[4]");
        By ClickHere = By.XPath("/html/body/table[2]/tbody/tr/td[1]/table/tbody/tr/td/a");
        By usernameTxt = By.Id("username");
        By passwordTxt = By.Id("password");
        By loginBtn = By.Id("login");

        public void LogoutText()
        {
            driver.FindElement(LogoutTxt).Click();
            driver.FindElement(ClickHere).Click();
            driver.FindElement(usernameTxt).SendKeys("ahsantester");
            driver.FindElement(passwordTxt).SendKeys("Ahsan12345");
            driver.FindElement(loginBtn).Click();

        }






    }
}