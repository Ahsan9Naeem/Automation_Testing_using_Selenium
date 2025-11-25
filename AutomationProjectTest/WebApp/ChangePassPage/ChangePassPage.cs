using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationProjectTest
{
    class ChangePassPage : CorePage
    {
        By currentPasswordTxt = By.Id("current_pass");
        By newpasswordTxt = By.Id("new_password");
        By ConfirmPasswordTxt = By.Id("re_password");

        public void ChangePass()
        {
            driver.FindElement(currentPasswordTxt).SendKeys("Ahsan123");
            driver.FindElement(newpasswordTxt).SendKeys("Ahsan12345");
            driver.FindElement(ConfirmPasswordTxt).SendKeys("Ahsan12345");
        }


    }
}