using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationProjectTest
{
    public  class CorePage
    {
        public static IWebDriver driver;
        public static  void  SeleniumInit(string browser)
        {
            if (browser == "Chrome")
            {
                var ChromeOptions = new ChromeOptions();
                ChromeOptions.AddArguments("--start-maximized");
                ChromeOptions.AddArguments("--incognito");
                IWebDriver chromeDriver = new ChromeDriver(ChromeOptions);
                driver = chromeDriver;
            }
            else if (browser == "FireFox")
            {
                FirefoxOptions options = new FirefoxOptions();
                options.AddArguments();
                driver = new FirefoxDriver(options);

            }
            else if (browser == "MicrosoftEdge") 
            { 
            
            }


        }
    }
}
