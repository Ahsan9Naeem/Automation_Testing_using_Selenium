using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationProjectTest
{
     class SearchPage:CorePage

    {
        #region Locators

        By LocationDropDown = By.Id("location");
        By HotelDropDown = By.Id("hotels");
        By RoomTypeDropDown = By.Id("room_type");
        By NoOfRoomsDropDown = By.Id("room_nos");
        By CheckInDateTxt = By.Id("datepick_in");
        By CheckOutDateTxt = By.Id("datepick_out");
        By AdultPerRoomDropDown = By.Id("adult_room");
        By ChildrenPerRoomDropDown = By.Id("child_room");
        By SearchBtn = By.Id("Submit");
        By ResetBtn = By.Id("Reset");

        #endregion

        public  void SearchHotel()
        {
            driver.FindElement(LocationDropDown).SendKeys("Sydney");
            driver.FindElement(HotelDropDown).SendKeys("Hotel Hervey");
            driver.FindElement(RoomTypeDropDown).SendKeys("Standard");
            driver.FindElement(NoOfRoomsDropDown).SendKeys("2 - Two");
            driver.FindElement(CheckInDateTxt).SendKeys("08/07/2021");
            driver.FindElement(CheckOutDateTxt).SendKeys("09/07/2021");
            driver.FindElement(AdultPerRoomDropDown).SendKeys("2 - Two");
            driver.FindElement(ChildrenPerRoomDropDown).SendKeys("2 - Two");
            driver.FindElement(SearchBtn).Click();
                



        }


    }
}
