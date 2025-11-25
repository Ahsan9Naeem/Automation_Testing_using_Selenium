using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationProjectTest
{
    class ForgotText : CorePage
    {
        By ForgotpasswordTxt = By.XPath("/ html / body / table[2] / tbody / tr[1] / td[2] / a[3]");

        public void Forgotpassword()
        {
            driver.FindElement(ForgotpasswordTxt).Click();


        }






    }
}