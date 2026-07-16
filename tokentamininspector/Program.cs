using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace tokentamininspector
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                var options = new ChromeOptions();
                options.SetLoggingPreference(LogType.Performance, LogLevel.All);

                var driver = new ChromeDriver(options);
                options.AddArgument(@"--user-data-dir=C:\ChromeAutomationProfile");
                options.AddUserProfilePreference(
        "profile.default_content_setting_values.local_network_access",
        1); // 1 = Allow

                driver.Navigate().GoToUrl("https://ap.tamin.ir/view/#/main");

                Thread.Sleep(4000);
                driver.FindElement(By.ClassName("portal-main-registration-button")).Click();

                Thread.Sleep(2000);

                driver.FindElement(By.ClassName("username")).SendKeys("0032975333");
                driver.FindElement(By.ClassName("password")).SendKeys("M9574M65592n");
                driver.FindElement(By.TagName("form")).Submit();

                Thread.Sleep(3000);


                bool logging = true;

                Console.WriteLine("Commands:");
                Console.WriteLine("start  -> begin logging");
                Console.WriteLine("stop   -> stop logging");
                Console.WriteLine("exit   -> close browser");

                while (logging)
                {
                    var logs = driver.Manage().Logs.GetLog(LogType.Performance);

                    foreach (var log in logs)
                    {
                        if (log.Message.Contains("Bearer"))
                        {
                            int startindex = log.Message.ToLower().IndexOf("\"authorization\"");
                            int endindex = log.Message.ToLower().IndexOf("\"referer\"");
                            string SubToken = log.Message.Substring(startindex, endindex - startindex);
                            string CleanToken = SubToken.Split(',')[0].Split('\"')[3];

                            Console.Clear();
                            Console.WriteLine(CleanToken);
                            Console.WriteLine("-----------------------------------------");
                        }
                    }
                }
            }
            catch
            {

            }
            var process = Process.GetProcessesByName("ChromeDriver");
            foreach(Process pro in process)
            {
                pro.Kill();
            }
        }
    }
}
