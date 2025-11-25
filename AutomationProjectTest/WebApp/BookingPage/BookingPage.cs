using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationProjectTest
{
    class BookingPage : CorePage
    {
        By FirstNameTxt = By.Id("first_name");
        By LastNameTxt = By.Id("last_name");
        By BillingAddressTxt = By.Id("address");
        By CreditCardNoTxt = By.Id("cc_num");
        By CreditCardTypeDropDown = By.Id("cc_type");
        By ExpiryDateDropDown = By.Id("cc_exp_month");
        By ExpiryYearDropDown = By.Id("cc_exp_year");
        By CVVNumberTxt = By.Id("cc_cvv");
        By BooknowBtn = By.Id("book_now");
        By CancelBtn = By.Id("cancel");


        public void BookHotel()
        {
            driver.FindElement(FirstNameTxt).SendKeys("Ahsan");
            driver.FindElement(LastNameTxt).SendKeys("Naeem");
            driver.FindElement(BillingAddressTxt).SendKeys("blocl_10 , Karachi");
            driver.FindElement(CreditCardNoTxt).SendKeys("4242424242424242424242");
            driver.FindElement(CreditCardTypeDropDown).SendKeys("VISA");
            driver.FindElement(ExpiryDateDropDown).SendKeys("April");
            driver.FindElement(ExpiryYearDropDown).SendKeys("2027");
            driver.FindElement(CVVNumberTxt).SendKeys("1234");
            driver.FindElement(BooknowBtn).Click();
            driver.FindElement(CancelBtn).Click();
        }






    }
}