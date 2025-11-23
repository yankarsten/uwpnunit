using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Interactions;
using Serilog;
using System.Globalization;
using UWP_Nunit.Pdf;
using ActionHelper = UWP_Nunit.ActionHelpers.ActionHelpers;

namespace UWP_Nunit.Tests.A
{
    internal class A9__SwipeThemeTest : BaseTestClass
    {
        [Test, Order(9)]
        [Apartment(ApartmentState.STA)]
        public async Task A9_SwipeThemeTest()
        {
            Log.Information("Starting test: A9_SwipeThemeTest");

            ActionHelper.Logout();

            SwipeThemeTest();
            session.FindElementByAccessibilityId("NavigationViewBackButton").Click();

            Log.Information("Test A9_SwipeThemeTest succeeded\n");
        }
        public void SwipeThemeTest()
        {

            var creationData = new ProtocolCreationData
            {
                Title = "AutoTesting Protokoll - Swipe Theme Test",
                BeginDate = ActionHelper.GetRandomDate(new DateTime(2025, 1, 1), new DateTime(2025, 6, 30)),
                EndDate = ActionHelper.GetRandomDate(new DateTime(2025, 7, 1), new DateTime(2025, 12, 31)),
                CompletionDate = ActionHelper.GetRandomDate(new DateTime(2025, 7, 1), new DateTime(2025, 12, 31)),
                Location = "Rothenburg",
                ReferenceNumber = new Random().Next(100, 1000).ToString(),
                Participants = new List<Participant>(),
                Themes = new List<string>(),
                MeetingType = "AutoTesting",
                Attachment = "Attachment0",
            };

            ActionHelper.Logout();
            CreateSampleImgAttachments();
            CloseOutlook();

            session.FindElementByAccessibilityId("NavigationViewNewProtocol").Click();
            session.FindElementByAccessibilityId("NavigationViewNewProtocol").Click();

            Log.Information("\tCreating new protocol...");

            var templateList = session.FindElementByAccessibilityId("lvPrtotocolTyp2");
            var testingTemplates = templateList.FindElementsByName(creationData.MeetingType);
            testingTemplates[0].Click();

            #region General Data
            Log.Information("\t\tFilling general data...");
            try
            {
                session.FindElementByAccessibilityId("TitleProtocol").Clear();
                session.FindElementByAccessibilityId("TitleProtocol").SendKeys(creationData.Title);
                var projectSwitch = session.FindElementByAccessibilityId("tsProject");
                var toggleState = projectSwitch.GetAttribute("Toggle.ToggleState");
                if (toggleState != "1")
                    projectSwitch.Click();
                var projectBox = session.FindElementByAccessibilityId("cbProject");
                projectBox.Click();
                projectBox.SendKeys(OpenQA.Selenium.Keys.Home);
                var projectItems = projectBox.FindElementsByClassName("ComboBoxItem");
                var targetItem = projectItems.FirstOrDefault(item => item.GetAttribute("Name").Contains("AutoTesting"));

                var nameAttribute = targetItem.GetAttribute("Name");
                creationData.Project = nameAttribute;

                targetItem.Click();

                session.FindElementByAccessibilityId("tsMeetingSerie").Click();

                var meetingSerieBox = session.FindElementByAccessibilityId("cbMeetingSerie");
                meetingSerieBox.Click();
                meetingSerieBox.SendKeys(OpenQA.Selenium.Keys.Home);
                var meetingItems = meetingSerieBox.FindElementsByClassName("ComboBoxItem");

                creationData.MeetingSeries = meetingItems[0].GetAttribute("Name");
                meetingItems[0].Click();

                session.FindElementByAccessibilityId("PrimaryButton").Click();
                ActionHelper.Wait(2);
                session.FindElementByAccessibilityId("PrimaryButton").Click();

                session.FindElementByAccessibilityId("CDP_FromDate").Click();
                session.FindElementByAccessibilityId("HeaderButton").Click();
                session.FindElementByAccessibilityId("HeaderButton").Click();
                session.FindElementByAccessibilityId("HeaderButton").Click();
                session.FindElementByName(creationData.BeginDate.Year.ToString()).Click();
                session.FindElementByName(new CultureInfo("de-DE").DateTimeFormat.GetMonthName(creationData.BeginDate.Month)).Click();
                session.FindElementByName(creationData.BeginDate.Day.ToString()).Click();

                session.FindElementByAccessibilityId("CDP_ToDate").Click();
                session.FindElementByAccessibilityId("HeaderButton").Click();
                session.FindElementByAccessibilityId("HeaderButton").Click();
                session.FindElementByAccessibilityId("HeaderButton").Click();
                session.FindElementByName(creationData.EndDate.Year.ToString()).Click();
                session.FindElementByName(new CultureInfo("de-DE").DateTimeFormat.GetMonthName(creationData.EndDate.Month)).Click();
                session.FindElementByName(creationData.EndDate.Day.ToString()).Click();

                session.FindElementByAccessibilityId("CDP_CompletationDate").Click();
                session.FindElementByAccessibilityId("HeaderButton").Click();
                session.FindElementByAccessibilityId("HeaderButton").Click();
                session.FindElementByAccessibilityId("HeaderButton").Click();
                session.FindElementByName(creationData.CompletionDate.Year.ToString()).Click();
                session.FindElementByName(new CultureInfo("de-DE").DateTimeFormat.GetMonthName(creationData.CompletionDate.Month)).Click();
                session.FindElementByName(creationData.CompletionDate.Day.ToString()).Click();

                var classificationBox = session.FindElementByAccessibilityId("cbClassification");
                classificationBox.Click();
                classificationBox.SendKeys(OpenQA.Selenium.Keys.Home);
                var classificationItems = classificationBox.FindElementsByClassName("ComboBoxItem");
                classificationItems[1].Click();

                session.FindElementByAccessibilityId("tbReferendenumber").Click();
                session.FindElementByAccessibilityId("tbReferendenumber").Clear();
                session.FindElementByAccessibilityId("tbReferendenumber").SendKeys(creationData.ReferenceNumber);
                session.FindElementByAccessibilityId("tbLocation").Clear();
                session.FindElementByAccessibilityId("tbLocation").SendKeys(creationData.Location);

                Log.Information("\t\tGeneral data sucecsfully filled.");
                Log.Information("");
            }
            catch (Exception ex)
            {
                Log.Error("TEST ABORTED - Failed filling general data.");
                Assert.Fail($"Failed filling general data. Exception {ex}");
            }
            #endregion General Data

            #region Swipe Theme Test
            session.FindElementByAccessibilityId("Themen").Click();
            ActionHelper.Wait(1);
            ActionHelper.WaitForAllThemesToLoad();

            var themeList = session.FindElementByAccessibilityId("LvAgenda");
            var themes = themeList
                .FindElementsByClassName("ListViewItem")
                .Cast<WindowsElement>()
                .ToList();

            var firstTheme = themes.FirstOrDefault();
            var lastTheme = themes.LastOrDefault();
            lastTheme.FindElementByAccessibilityId("expAgenda").Click();

            try
            {
                SwipeLastThemeAboveFirst(firstTheme, lastTheme);

            }
            catch (Exception ex1)
            {
                Log.Error("Swiping Themes Failed");
                Assert.Fail("Swiping Themes Failed");
            }
            #endregion Swipe Theme Test
            ActionHelper.Wait(1);
        }
        public void SwipeLastThemeAboveFirst(WindowsElement firstTheme, WindowsElement lastTheme)
        {
            int XLastTheme = lastTheme.Location.X + (lastTheme.Size.Width / 2);
            int YLastTheme = lastTheme.Location.Y + lastTheme.Size.Height - 50;
            int XFirstTheme = firstTheme.Location.X + (firstTheme.Size.Width / 2);
            int YFirstTheme = firstTheme.Location.Y + firstTheme.Size.Height - 50;

            var touchAction = new PointerInputDevice(PointerKind.Touch);
            var sequence = new ActionSequence(touchAction, 0);
            sequence.AddAction(touchAction.CreatePointerMove(CoordinateOrigin.Viewport, XLastTheme, YLastTheme, TimeSpan.Zero));
            sequence.AddAction(touchAction.CreatePointerDown(MouseButton.Left));
            session.PerformActions(new List<ActionSequence> { sequence });
            Thread.Sleep(1000);

            sequence = new ActionSequence(touchAction, 0);
            sequence.AddAction(touchAction.CreatePointerMove(CoordinateOrigin.Viewport, XFirstTheme, YFirstTheme, TimeSpan.FromSeconds(0.5)));
            sequence.AddAction(touchAction.CreatePointerUp(MouseButton.Left));
            session.PerformActions(new List<ActionSequence> { sequence });
        }
    }
}
