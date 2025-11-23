using System.Diagnostics;
using System.Drawing.Imaging;
using System.Reflection;
using ActionHelper = UWP_Nunit.ActionHelpers.ActionHelpers;

namespace UWP_Nunit.Tests.B
{
    internal class B1__SaveResultProtocol : BaseTestClass
    {
        [Test, Order(99)]
        [Apartment(ApartmentState.STA)]
        public async Task B1_SaveResultProtocol()
        {
            var uwpTestVersion = Assembly.GetExecutingAssembly().GetName().Version.ToString();

            ActionHelper.ChangeEnvSwitch(true);
            ActionHelper.Login();
            ActionHelper.ChooseTenant("PSE Solutions GmbH");

            string nowString = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            string protocolTitle = $"Automatisierter Systemtest - DokPro UWP - Version {uwpTestVersion} - {nowString}";

            string logsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

            string lastLogPath = Directory.GetFiles(logsPath)
                                          .Select(f => new FileInfo(f))
                                          .OrderByDescending(f => f.LastWriteTime)
                                          .Skip(1)
                                          .FirstOrDefault()?.FullName;

            string localSaveDirPath = @"C:\DokProUWPTestFiles";
            if (!Directory.Exists(localSaveDirPath))
            {
                Directory.CreateDirectory(localSaveDirPath);
            }

            CloseOutlook();

            session.FindElementByAccessibilityId("SettingsItem").Click();
            ActionHelper.Wait(1);
            session.FindElementByAccessibilityId("info").Click();
            ActionHelper.Wait(2);
            var versionElement = session.FindElementByXPath("//*[contains(@Name, 'Software Version')]");

            #region Screenshot
            Rectangle bounds = Screen.PrimaryScreen.Bounds;
            string screenshotGuid = Guid.NewGuid().ToString();
            string screenshotPath = "";
            using (Bitmap bitmap = new Bitmap(bounds.Width, bounds.Height))
            {
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    g.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);
                }
                screenshotPath = Path.Combine(localSaveDirPath, screenshotGuid + ".png");
                bitmap.Save(screenshotPath, ImageFormat.Png);
                Console.WriteLine($"Screenshot saved to {screenshotPath}");
            }
            #endregion Screenshot

            string completeVersionName = versionElement.GetAttribute("Name");
            string dokProVersion = completeVersionName.Split(':')[1].Trim();

            WaitForAutoTestingProjectToLoad();

            WaitForAutoTestingProtocolToLoad();

            ActionHelper.Wait(1);
            session.FindElementByAccessibilityId("TitleProtocol").Clear();
            session.FindElementByAccessibilityId("TitleProtocol").SendKeys(protocolTitle);

            var projectSwitch = session.FindElementByAccessibilityId("tsProject");
            var toggleState = projectSwitch.GetAttribute("Toggle.ToggleState");
            if (toggleState != "1")
                projectSwitch.Click();
            var projectBox = session.FindElementByAccessibilityId("cbProject");
            projectBox.Click();
            projectBox.SendKeys("2383");
            var projectItems = projectBox.FindElementsByClassName("ComboBoxItem");
            var targetItem = projectItems.FirstOrDefault(item => item.GetAttribute("Name").Contains("2383 - AutoTesting"));
            targetItem.Click();

            #region Entries
            session.FindElementByAccessibilityId("Themen").Click();
            ActionHelper.Wait(3);
            var elements = session.FindElementsByAccessibilityId("expAgenda");
            elements.Skip(1).FirstOrDefault().Click();
            var element = session.FindElementByXPath("//*[contains(@Name, 'Getestete DokPro Version')]");
            element.Click();
            session.FindElementByAccessibilityId("PrimaryButton").Click();
            session.FindElementByAccessibilityId("EdText").Click();
            session.FindElementByAccessibilityId("EdText").SendKeys(dokProVersion);
            session.FindElementByAccessibilityId("PickPhoto").Click();
            ActionHelper.Wait(3);
            Clipboard.SetText(screenshotPath);
            SendKeys.SendWait("^v");
            SendKeys.SendWait("{ENTER}");
            ActionHelper.Wait(1);
            session.FindElementByAccessibilityId("Save").Click();
            ActionHelper.Wait(3);
            element = session.FindElementByXPath("//*[contains(@Name, 'Version der Testsoftware')]");
            element.Click();
            session.FindElementByAccessibilityId("EdText").Click();
            session.FindElementByAccessibilityId("EdText").SendKeys(uwpTestVersion);
            session.FindElementByAccessibilityId("Save").Click();
            #endregion Entries

            #region Attachments
            session.FindElementByAccessibilityId("Attachment").Click();
            session.FindElementByAccessibilityId("AddAttachment").Click();
            ActionHelper.Wait(1);
            session.FindElementByAccessibilityId("SelectFile").Click();
            Clipboard.SetText(lastLogPath);
            ActionHelper.Wait(3);
            SendKeys.SendWait("^v");
            SendKeys.SendWait("{ENTER}");
            ActionHelper.Wait(1);
            session.FindElementByName("Beschreibung").Clear();
            session.FindElementByName("Beschreibung").SendKeys("Logfile Autotesting - " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
            session.FindElementByAccessibilityId("Save").Click();
            #endregion Attachments

            #region Pdf
            session.FindElementByAccessibilityId("Pdf").Click();
            ActionHelper.SendProtocolPdf();
            #endregion Pdf

            try
            {
                ActionHelper.Wait(4);
                session.FindElementByAccessibilityId("PrimaryButton").Click();
                ActionHelper.Wait(1);
                session.FindElementByAccessibilityId("PrimaryButton").Click();
            }
            catch { }
        }
        private void WaitForAutoTestingProjectToLoad()
        {
            session.FindElementByAccessibilityId("NavigationViewProject").Click();
            ActionHelper.Wait(1);
            session.FindElementByAccessibilityId("TextBox").Clear();
            session.FindElementByAccessibilityId("TextBox").Click();
            session.FindElementByAccessibilityId("TextBox").SendKeys("2383");
            session.FindElementByAccessibilityId("TextBox").SendKeys(OpenQA.Selenium.Keys.Enter);

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            while (true)
            {
                if (stopwatch.Elapsed.TotalMinutes >= 10)
                {
                    stopwatch.Stop();
                    Assert.Fail("AutoTesting Project did not load up after 10 minutes");
                }

                try
                {
                    ActionHelper.WaitForElement("name", "2383 | AutoTesting", 2);
                    break;
                }
                catch
                {
                    session.FindElementByAccessibilityId("RefreshList").Click();
                }
            }
            stopwatch.Stop();
        }

        private void WaitForAutoTestingProtocolToLoad()
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            while (true)
            {
                if (stopwatch.Elapsed.TotalMinutes >= 10)
                {
                    stopwatch.Stop();
                    Assert.Fail("AutoTesting Protokollierung did not load up after 10 minutes");
                }
                session.FindElementByAccessibilityId("NavigationViewProtocolTemplates").Click();
                ActionHelper.Wait(1);
                session.FindElementByAccessibilityId("NavigationViewNewProtocol").Click();
                ActionHelper.Wait(1);
                try
                {
                    var templateList = session.FindElementByAccessibilityId("lvPrtotocolTyp2");
                    var testingTemplates = templateList.FindElementsByName("AutoTesting Protokollierung");
                    testingTemplates[0].Click();
                    break;
                }
                catch { }
            }
            stopwatch.Stop();
        }
    }
}
