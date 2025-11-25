using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationProjectTest
{
    class BackButton : CorePage
    {
        By Backtxt = By.XPath("/html/body/table[2]/tbody/tr[2]/td/form/table/tbody/tr[1]/td/a");


        public void BackText()
        {
            driver.FindElement(Backtxt).Click();
        }

    }
}



    
