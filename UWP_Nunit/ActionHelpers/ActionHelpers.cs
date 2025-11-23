using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Remote;
using OpenQA.Selenium.Support.UI;
using Serilog;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Management.Automation;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace UWP_Nunit.ActionHelpers
{
    public static class ActionHelpers
    {
        private static WindowsDriver<WindowsElement>? sessionOutlook;
        public static void Wait(int seconds)
        {
            Thread.Sleep(seconds * 1000);
        }
        public static WindowsElement WaitForElement(string IDType, string elementName, int time)
        {
            var session = AppManager.App;

            var wait = new DefaultWait<WindowsDriver<WindowsElement>>(session)
            {
                Timeout = TimeSpan.FromSeconds(time),
                PollingInterval = TimeSpan.FromSeconds(0.5)
            };

            wait.IgnoreExceptionTypes(typeof(InvalidOperationException), typeof(NoSuchElementException));

            return wait.Until(driver =>
            {
                IReadOnlyCollection<WindowsElement> elements = null;

                switch (IDType.ToLower())
                {
                    case "id":
                        elements = driver.FindElementsByAccessibilityId(elementName);
                        break;
                    case "xpath":
                        elements = driver.FindElementsByXPath(elementName);
                        break;
                    case "name":
                        elements = driver.FindElementsByName(elementName);
                        break;
                }

                return elements?.FirstOrDefault();
            });
        }
        public static void ClosePopups()
        {
            var session = AppManager.App;

            var popups = session.FindElementsByClassName("Popup");
            if (popups.Count > 0)
            {
                var button1 = session.FindElementsByAccessibilityId("PrimaryButton");
                if (button1.Count > 0)
                    button1.FirstOrDefault().Click();

                var button2 = session.FindElementsByName("OK");
                if (button2.Count > 0)
                    button2.FirstOrDefault().Click();

                var button3 = session.FindElementsByName("Nicht Kaufen");
                if (button3.Count > 0)
                    button3.FirstOrDefault().Click();
            }
        }
        public static void SetAppDefaultLanguage()
        {
            var session = AppManager.App;

            session.FindElementByAccessibilityId("SettingsItem").Click();

            try
            {
                WaitForElement("name", "Allgemein", 1);
                session.FindElementByName("Allgemein").Click();
            }
            catch
            {
                try
                {
                    WaitForElement("name", "General", 1);
                    session.FindElementByName("General").Click();
                }
                catch { }
            }
            Wait(3);
            try
            {
                WaitForElement("name", "Deutsch (Schweiz)", 1);
            }
            catch
            {
                session.FindElementByAccessibilityId("Language").Click();

                try
                {
                    WaitForElement("name", "Deutsch (Schweiz)", 1);
                    session.FindElementByName("Deutsch (Schweiz)").Click();
                }
                catch
                {
                    WaitForElement("name", "German (Switzerland)", 1);
                    session.FindElementByName("German (Switzerland)").Click();
                }

                session.FindElementByAccessibilityId("Save").Click();
                try
                {
                    session.FindElementByAccessibilityId("PrimaryButton").Click();
                    AppManager.RestartApp();
                }
                catch { }
            }
        }
        public static void DokProSyncInitialization()
        {
            var session = AppManager.App;

            Login();
            try
            {
                WaitForElement("name", "OK", 1);
                session.FindElementByName("OK").Click();
            }
            catch { }
            session.FindElementByAccessibilityId("Profile").Click();
            ChooseTenant("PSE Solutions GmbH");
            SetSyncSwitch(true);
            session.FindElementByAccessibilityId("NavigationViewProject").Click();

            session.FindElementByAccessibilityId("TextBox").Click();
            session.FindElementByAccessibilityId("TextBox").Clear();
            session.FindElementByAccessibilityId("TextBox").SendKeys("SwitchEnvironment");
            session.FindElementByAccessibilityId("TextBox").SendKeys(OpenQA.Selenium.Keys.Enter);

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            while (true)
            {
                if (stopwatch.Elapsed.TotalMinutes >= 10)
                {
                    stopwatch.Stop();
                    Assert.Fail("SwitchEnvProject did not load up after 10 minutes");
                }

                try
                {
                    WaitForElement("name", "12120 | SwitchEnvironment", 2);
                    session.FindElementByName("12120 | SwitchEnvironment").Click();
                    WaitForElement("name", "Allgemein", 10);
                    Wait(1);
                    session.FindElementByAccessibilityId("NavigationViewBackButton").Click();
                    break;
                }
                catch
                {
                    session.FindElementByAccessibilityId("RefreshList").Click();
                    Wait(1);
                }
            }
            stopwatch.Stop();
            ChangeEnvSwitch(false);
            Logout();
            AppManager.RestartApp();
        }
        public static void Login()
        {
            var session = AppManager.App;

            try
            {
                WaitForElement("id", "Profile", 2);
                return;
            }
            catch { }

            string email = ConfigManager.Configuration["UserCredentials:Email"];
            string password = ConfigManager.Configuration["UserCredentials:Password"];

            Log.Information("Logging in...");
            Log.Information($"\tEmail:{email}");
            Log.Information($"\tPassword:{password}");
            session.FindElementByAccessibilityId("Login").Click();
            session.FindElementByAccessibilityId("Email").Clear();
            session.FindElementByAccessibilityId("Email").SendKeys(email);
            session.FindElementByAccessibilityId("Password").Clear();
            session.FindElementByAccessibilityId("Password").SendKeys(password);
            session.FindElementByAccessibilityId("Login").Click();
            WaitForElement("name", "Firma", 30);
            Log.Information($"Login successful.");
        }
        public static void Logout()
        {
            var session = AppManager.App;

            try
            {
                WaitForElement("id", "Login", 1);
                return;
            }
            catch { }

            Log.Information("Logging out...");
            session.FindElementByAccessibilityId("Profile").Click();
            Wait(2);
            session.FindElementByName("Abmelden").Click();
            Wait(1);

            while (true)
            {
                var wait = new DefaultWait<WindowsDriver<WindowsElement>>(session)
                {
                    Timeout = TimeSpan.FromSeconds(10),
                    PollingInterval = TimeSpan.FromSeconds(0.5)
                };

                try
                {
                    wait.Until(session =>
                    {
                        int elementCount = 0;
                        elementCount = session.FindElementsByName("Konto eingeben").Count;
                        return elementCount > 0;
                    });
                }
                catch
                {
                }
                break;
            }
            Wait(1);
            Log.Information("Logout successful.");
        }
        public static void ChooseTenant(string tenantString)
        {
            var session = AppManager.App;

            var tenantBox = session.FindElementByAccessibilityId("lvMultitenant");
            var items = tenantBox.FindElementsByClassName("TextBlock");
            var targetItem = items.FirstOrDefault(item => item.GetAttribute("Name") == tenantString);
            targetItem?.Click();
            Wait(1);
            try
            {
                WaitForElement("id", "RefreshButton", 1);
                session.FindElementByAccessibilityId("RefreshButton").Click();
            }
            catch { }
            Wait(2);
        }
        private static void SetSyncSwitch(bool on)
        {
            var session = AppManager.App;

            session.FindElementByAccessibilityId("SettingsItem").Click();
            Wait(1);
            session.FindElementByAccessibilityId("synchronization").Click();
            Wait(1);
            var syncSwitch = session.FindElementByAccessibilityId("Synchronize");
            var toggleState = syncSwitch.GetAttribute("Toggle.ToggleState");
            if ((on && toggleState == "0") || (!on && toggleState == "1"))
            {
                syncSwitch.Click();
                session.FindElementByAccessibilityId("Save").Click();
                Wait(1);
            }
        }
        public static void ChangeEnvSwitch(bool prod)
        {
            var session = AppManager.App;

            session.FindElementByAccessibilityId("SettingsItem").Click();
            Wait(1);
            session.FindElementByName("Allgemein").Click();
            Wait(2);
            var envSwitch = session.FindElementByAccessibilityId("Synchronize");
            var toggleState = envSwitch.GetAttribute("Toggle.ToggleState");
            if ((prod && toggleState == "0") || (!prod && toggleState == "1"))
            {
                envSwitch.Click();
                session.FindElementByAccessibilityId("PrimaryButton").Click();
                Wait(1);
                AppManager.RestartApp();
            }
        }
        public static DateTime GetRandomDate(DateTime lowerLimit, DateTime upperLimit)
        {
            var random = new Random();
            int range = (upperLimit - lowerLimit).Days;
            DateTime randomDate = lowerLimit.AddDays(random.Next(range + 1));
            return randomDate;
        }
        public static void CreatePremiumCheatProjectIfMissing()
        {
            var session = AppManager.App;

            Log.Information("Checking if Cheat Project exists...");

            session.FindElementByAccessibilityId("NavigationViewProject").Click();
            session.FindElementByAccessibilityId("navigationView").Click();

            session.FindElementByAccessibilityId("TextBox").Click();
            session.FindElementByAccessibilityId("TextBox").Clear();
            session.FindElementByAccessibilityId("TextBox").SendKeys("PSE Solutions GmbH");
            session.FindElementByAccessibilityId("TextBox").SendKeys(OpenQA.Selenium.Keys.Enter);

            try
            {
                WaitForElement("name", "300 | PSE Solutions GmbH", 2);
                Log.Information("Cheat Project found.");
                Log.Information("");
                return;
            }
            catch
            {
                Log.Information("Cheat Project not found. Creating Cheat Project...");

                string projectNumber = "300";
                string projectName = "PSE Solutions GmbH";
                string projectManager = "Jonas Kümin";

                session.FindElementByAccessibilityId("AddProjectButton").Click();
                session.FindElementByAccessibilityId("Projectname").Clear();
                session.FindElementByAccessibilityId("Projectname").SendKeys(projectName);
                session.FindElementByAccessibilityId("Projectnumber").Clear();
                session.FindElementByAccessibilityId("Projectnumber").Click();
                session.FindElementByAccessibilityId("Projectnumber").SendKeys(projectNumber);
                session.FindElementByAccessibilityId("Projectleader").Clear();
                session.FindElementByAccessibilityId("Projectleader").SendKeys(projectManager);
                session.FindElementByAccessibilityId("CDP_FromDate").Click();
                session.FindElementByAccessibilityId("HeaderButton").Click();
                session.FindElementByAccessibilityId("HeaderButton").Click();
                session.FindElementByAccessibilityId("HeaderButton").Click();
                session.FindElementByAccessibilityId("PreviousButton").Click();
                session.FindElementByAccessibilityId("PreviousButton").Click();

                session.FindElementByName("2010").Click();
                session.FindElementByName("August").Click();
                session.FindElementByName("11").Click();

                session.FindElementByAccessibilityId("content_background").Click();
                session.FindElementByAccessibilityId("Save").Click();

                Log.Information("Cheat Project succesfully created.");
            }
        }
        public static void GetPersonFunctionAndType(bool dokProBusiness, int j, out string personFunction, out string personType)
        {
            personFunction = "";
            personType = "";

            if (dokProBusiness)
            {
                switch (j)
                {
                    case 1:
                        personFunction = "Architekt";
                        personType = "Teilnehmer";
                        break;
                    case 2:
                        personFunction = "Informatik";
                        personType = "Sitzungsleiter";
                        break;
                    case 3:
                        personFunction = "Logistik";
                        personType = "Zur Kenntnis";
                        break;
                    case 4:
                        personFunction = "Geschäftsführer";
                        personType = "Protokoll Ersteller";
                        break;
                }
            }
            else
            {
                switch (j)
                {
                    case 1:
                        personFunction = "Bauherrschaft";
                        personType = "Teilnehmer";
                        break;
                    case 2:
                        personFunction = "Bauleitung";
                        personType = "Sitzungsleiter";
                        break;
                    case 3:
                        personFunction = "Projektleitung";
                        personType = "Zur Kenntnis";
                        break;
                    case 4:
                        personFunction = "Unternehmer";
                        personType = "Protokoll Ersteller";
                        break;
                }
            }
        }
        public static string SelectCombo(string accessibilityId, string value)
        {
            var session = AppManager.App;

            string name = null;
            var random = new Random();
            var combo = session.FindElementByAccessibilityId(accessibilityId);
            combo.Click();
            var items = combo.FindElementsByClassName("ComboBoxItem");
            if (value == null)
            {
                var index = random.Next(items.Count);
                var item = items[index];
                name = item.GetAttribute("Name");
                try
                {
                    item.Click();
                }
                catch
                {
                    combo.SendKeys(OpenQA.Selenium.Keys.End);
                    item.Click();
                }
            }
            else
            {
                var match = items.FirstOrDefault(x => x.Text == value || x.GetAttribute("Name") == value);
                if (match != null)
                {
                    try
                    {
                        match.Click();
                    }
                    catch
                    {
                        combo.SendKeys(OpenQA.Selenium.Keys.End);
                        match.Click();
                    }
                }
                else
                    throw new Exception($"ComboBox item with value '{value}' not found");
            }
            try
            {
                WaitForElement("id", "PrimaryButton", 1);
                session.FindElementByAccessibilityId("PrimaryButton").Click();
            }
            catch { }
            return name;
        }
        public static void WaitForAllThemesToLoad()
        {
            var session = AppManager.App;

            int oldCount = 0;
            int newCount = 0;
            while (true)
            {
                newCount = session.FindElementsByAccessibilityId("addAgenda").Count;

                if (oldCount == newCount)
                {
                    break;
                }
                else
                {
                    oldCount = newCount;
                }
                Wait(2);
            }
        }
        public static void SaveProtocolPdf()
        {
            var session = AppManager.App;

            string localSaveDirPath = @"C:\DokProUWPTestFiles";
            if (!Directory.Exists(localSaveDirPath))
                Directory.CreateDirectory(localSaveDirPath);

            WaitForEnabledButton("StoreProtocolButton");
            Wait(3);
            session.FindElementByAccessibilityId("StoreProtocolButton").Click();

            try
            {
                WaitForElement("id", "CloseButton", 2);
                session.FindElementByAccessibilityId("CloseButton").Click();
            }
            catch { }

            Wait(6);
            Clipboard.SetText("C:");
            SendKeys.SendWait("^v");
            Thread.Sleep(500);
            SendKeys.SendWait("{ENTER}");
            Thread.Sleep(500);
            SendKeys.SendWait("{DELETE}");
            Thread.Sleep(500);
            Clipboard.SetText("DokProUWPTestFiles");
            SendKeys.SendWait("^v");
            Thread.Sleep(500);
            SendKeys.SendWait("{ENTER}");
            Thread.Sleep(500);
            SendKeys.SendWait("{ENTER}");
            session.FindElementByAccessibilityId("CloseButton").Click();
        }
        public static void SendProtocolPdf()
        {
            var session = AppManager.App;

            WaitForEnabledButton("SendPdf");
            Wait(2);
            session.FindElementByAccessibilityId("SendPdf").Click();
            CreateOutlookSession();
            Wait(2);
            var textBoxes = sessionOutlook.FindElementsByClassName("RichEdit20WPT");
            var sendTo = textBoxes.FirstOrDefault(item => item.GetAttribute("Name").Contains("An"));
            sendTo.Click();
            Thread.Sleep(500);
            SendKeys.SendWait("^a");
            SendKeys.SendWait("{DELETE}");
            sendTo.SendKeys("support@pse-solutions.ch");
            Wait(1);
            textBoxes = sessionOutlook.FindElementsByClassName("RichEdit20WPT");
            var sendCc = textBoxes.FirstOrDefault(item => item.GetAttribute("Name").Contains("Cc"));
            sendCc.Click();
            Thread.Sleep(500);
            SendKeys.SendWait("^a");
            SendKeys.SendWait("{DELETE}");
            Wait(1);
            try
            {
                textBoxes = sessionOutlook.FindElementsByClassName("RichEdit20WPT");
                var sendBcc = textBoxes.FirstOrDefault(item => item.GetAttribute("Name").Contains("Bcc"));
                sendBcc.Click();
                SendKeys.SendWait("^a");
                SendKeys.SendWait("{DELETE}");
                Wait(1);
            }
            catch { }
            var now = DateTime.Now;
            string formatted = now.ToString("dd-MM-yyyy HH:mm", CultureInfo.InvariantCulture);
            textBoxes = sessionOutlook.FindElementsByClassName("RichEdit20WPT");
            var sendSubject = textBoxes.FirstOrDefault(item => item.GetAttribute("Name").Contains("Betreff"));
            sendSubject.Click();
            Thread.Sleep(500);
            SendKeys.SendWait("{END}");
            sendSubject.SendKeys($"UWP AutoTesting - {formatted}");
            sessionOutlook.FindElementByName("Senden").Click();
        }
        public static WindowsDriver<WindowsElement> CreateOutlookSession()
        {
            const string WindowsApplicationDriverUrl = "http://127.0.0.1:4723";

            // Create desktop session to find Outlook window
            var desktopOptions = new AppiumOptions();
            desktopOptions.AddAdditionalCapability("app", "Root");
            var desktopSession = new WindowsDriver<WindowsElement>(new Uri(WindowsApplicationDriverUrl), desktopOptions);

            WindowsElement? outlookWindow = null;
            int timeoutSeconds = 15;
            int elapsedSeconds = 0;

            while (elapsedSeconds < timeoutSeconds)
            {
                outlookWindow = desktopSession.FindElementsByClassName("rctrl_renwnd32")
                                          .FirstOrDefault(win => win.Text.Contains("Nachricht"));

                if (outlookWindow != null)
                    break;

                Thread.Sleep(1000);
                elapsedSeconds++;
            }

            Assert.IsNotNull(outlookWindow, "Outlook compose window not found.");

            string windowHandle = outlookWindow.GetAttribute("NativeWindowHandle");
            string hexHandle = int.Parse(windowHandle).ToString("x");

            // Create Outlook session using the window handle
            var appOptions = new AppiumOptions();
            appOptions.AddAdditionalCapability("appTopLevelWindow", hexHandle);
            sessionOutlook = new WindowsDriver<WindowsElement>(new Uri(WindowsApplicationDriverUrl), appOptions);

            return sessionOutlook;
        }
        public static WindowsDriver<WindowsElement> GetOutlookSession()
        {
            if (sessionOutlook == null)
            {
                throw new NullReferenceException("'ActionHelpers.sessionOutlook' not set. Call 'ActionHelpers.CreateOutlookSession()' before trying to access it.");
            }

            return sessionOutlook;
        }
        public static void CloseOutlookSession()
        {
            if (sessionOutlook != null)
            {
                sessionOutlook.Quit();
                sessionOutlook = null;
            }
        }
        public static void WaitForEnabledButton(string id)
        {
            var session = AppManager.App;

            var wait = new DefaultWait<WindowsDriver<WindowsElement>>(session)
            {
                Timeout = TimeSpan.FromSeconds(30),
                PollingInterval = TimeSpan.FromMilliseconds(100)
            };
            wait.IgnoreExceptionTypes(typeof(Exception));
            wait.Until(driver =>
            {
                var btn = driver.FindElementByAccessibilityId(id);
                return btn.Enabled && btn.Displayed;
            });
        }
        public static void DrawLine()
        {
            var session = AppManager.App;

            var element = session.FindElementByAccessibilityId("PickerChoosePerson");
            int X = element.Location.X + (element.Size.Width / 2);
            int Y = element.Location.Y + element.Size.Height + 50;
            var touchAction = new PointerInputDevice(PointerKind.Touch);
            var sequence = new ActionSequence(touchAction, 0);
            sequence.AddAction(touchAction.CreatePointerMove(CoordinateOrigin.Viewport, X, Y, TimeSpan.Zero));
            sequence.AddAction(touchAction.CreatePointerDown(MouseButton.Left));
            sequence.AddAction(touchAction.CreatePointerMove(CoordinateOrigin.Viewport, X + 50, Y + 50, TimeSpan.FromSeconds(0.6)));
            sequence.AddAction(touchAction.CreatePointerUp(MouseButton.Left));
            session.PerformActions(new List<ActionSequence> { sequence });
        }
        public static void AddDokProLicense()
        {
            string roamingStateDir = GetRoamingStateDir();
            string licenseFilePath = Path.Combine("Resources", "License.lic");
            string destinationFilePath = Path.Combine(roamingStateDir, "License.lic");
            File.Copy(licenseFilePath, destinationFilePath, true);
        }
        private static string GetRoamingStateDir()
        {
            string packagesPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Packages"
            );

            string dokProAppDir = Directory
                .EnumerateDirectories(packagesPath, "PSESolutions.DokPro*")
                .FirstOrDefault();

            string roamingStateDir = Path.Combine(dokProAppDir, "RoamingState");
            return roamingStateDir;
        }
        public static void BlockInternetAccess()
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = @"-Command ""New-NetFirewallRule -DisplayName 'Block DokPro Internet' -Direction Outbound -Action Block -Program 'C:\Program Files\WindowsApps\PSESolutions.DokPro_2.2.20.0_x64__sw895w74ayc5w\DokPro.exe' -Profile Any""",
                Verb = "runas",
                UseShellExecute = true,
                CreateNoWindow = true
            };

            try
            {
                Process.Start(psi);
            }
            catch (System.ComponentModel.Win32Exception ex)
            {
                Console.WriteLine("User cancelled or UAC not approved: " + ex.Message);
            }
        }
        public static void EnableInternetAccess()
        {
            using (PowerShell ps = PowerShell.Create())
            {
                string script = $@"
Remove-NetFirewallRule
-DisplayName ""Block DokPro Internet""
";
                ps.AddScript(script);
                Collection<PSObject> results = ps.Invoke();

                if (ps.HadErrors)
                {
                    foreach (var error in ps.Streams.Error)
                    {
                        Console.WriteLine("Error: " + error.ToString());
                    }
                }
            }
        }
        public static void WaitForElementClassName(string className, int time)
        {
            var session = AppManager.App;

            var wait = new DefaultWait<WindowsDriver<WindowsElement>>(session)
            {
                Timeout = TimeSpan.FromSeconds(time),
                PollingInterval = TimeSpan.FromSeconds(0.5)
            };

            wait.IgnoreExceptionTypes(typeof(InvalidOperationException));

            wait.Until(session =>
            {
                int elementCount = 0;
                elementCount = session.FindElementsByClassName(className).Count;
                return elementCount > 0;
            });
        }
    }
}
