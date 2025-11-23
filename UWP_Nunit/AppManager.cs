using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Remote;


namespace UWP_Nunit
{
    internal static class AppManager
    {
        private const string WindowsApplicationDriverUrl = "http://127.0.0.1:4723";

        private const string DokProId = "PSESolutions.DokPro_sw895w74ayc5w!App";
        private const string DokProBusinessId = "PSESolutions.10856DEF15849_sw895w74ayc5w!App";

        private static WindowsDriver<WindowsElement> app;

        public static WindowsDriver<WindowsElement> App
        {
            get
            {
                if (app == null)
                {
                    throw new NullReferenceException("'AppManager.App' not set. Call 'AppManager.StartApp()' before trying to access it.");
                }

                return app;
            }
        }

        public static RemoteTouchScreen TouchScreen { get; set; }

        public static void StartApp()
        {
            string appId;
            bool dokProBusiness = bool.Parse(ConfigManager.Configuration["DokProBusiness"]);

            if (dokProBusiness)
                appId = DokProBusinessId;
            else
                appId = DokProId;

            StopApp();

            var opts = new AppiumOptions();
            opts.AddAdditionalCapability("app", appId);
            opts.AddAdditionalCapability("waitForIdleTimeout", 150);

            app = new WindowsDriver<WindowsElement>(new Uri(WindowsApplicationDriverUrl), opts);
            Thread.Sleep(5000);
            Assert.IsNotNull(app);
            Assert.IsNotNull(app.SessionId);

            app.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3);
            app.Manage().Window.Maximize();

            TouchScreen = new RemoteTouchScreen(app);
            Assert.IsNotNull(TouchScreen);
        }

        public static void StopApp()
        {
            TouchScreen = null;

            if (app == null)
            {
                return;
            }

            app.Quit();
            app = null;
        }

        public static void RestartApp()
        {
            StopApp();
            StartApp();
            ActionHelpers.ActionHelpers.ClosePopups();
        }
    }

}
