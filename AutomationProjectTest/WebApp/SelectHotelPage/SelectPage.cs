
using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationProjectTest.WebApp.SelectHotelPage
{
    public class SelectPage : CorePage
    {

        By selectRadioBtn = By.Id("radiobutton_0");
        By ContinueBtn = By.Id("continue");
       // By cancelBtn = By.Id("cancel");

        public void SelectHotel()
        {
            driver.FindElement(selectRadioBtn)
                .Click();
            driver.FindElement(ContinueBtn).Click();
        }
    }
}
