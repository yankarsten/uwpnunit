using Serilog;
using System.Globalization;
using UWP_Nunit.Pdf;
using ActionHelper = UWP_Nunit.ActionHelpers.ActionHelpers;

namespace UWP_Nunit.Tests.A
{
    internal class A8__SignaturesTest : BaseTestClass
    {
        [Test, Order(8)]
        [Apartment(ApartmentState.STA)]
        public async Task A8_SignaturesTest()
        {
            Log.Information("Starting test: AS_SignaturesTest");

            ActionHelper.Logout();

            SignaturesTest("AutoTesting Protokoll - Unterschrift Test", "AutoTesting");

            Log.Information("Test AS_SignaturesTest succeeded\n");
        }
        public void SignaturesTest(string protocolName, string customProofObject)
        {
            var creationData = new ProtocolCreationData
            {
                Title = protocolName,
                BeginDate = ActionHelper.GetRandomDate(new DateTime(2025, 1, 1), new DateTime(2025, 6, 30)),
                EndDate = ActionHelper.GetRandomDate(new DateTime(2025, 7, 1), new DateTime(2025, 12, 31)),
                CompletionDate = ActionHelper.GetRandomDate(new DateTime(2025, 7, 1), new DateTime(2025, 12, 31)),
                Location = "Rothenburg",
                ReferenceNumber = new Random().Next(100, 1000).ToString(),
                Participants = new List<Participant>(),
            };

            CloseOutlook();
            CreateSampleImgAttachments();

            session.FindElementByAccessibilityId("NavigationViewNewProtocol").Click();
            session.FindElementByAccessibilityId("NavigationViewNewProtocol").Click();

            var protocolList = session.FindElementByAccessibilityId("lvPrtotocolTyp");
            var protocolElements = protocolList.FindElementsByClassName("ListViewItem");
            var random = new Random();
            var index = random.Next(1, protocolElements.Count);
            creationData.MeetingType = protocolElements[index].GetAttribute("Name");
            protocolElements[index].Click();

            try
            {
                session.FindElementByAccessibilityId("Ok").Click();
                Log.Information("\t\t377-SRD-345 - OK");
            }
            catch
            {
                Log.Information("\t\t377-SRD-345 - FAILED");
                Assert.Fail("Couldn't check theme from template");
            }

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
                meetingItems[0].Click();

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

            #region Signature Test
            Log.Information($"\t\tAdding signatures...");
            session.FindElementByAccessibilityId("Signature").Click();

            ActionHelper.Wait(1);
            session.FindElementByAccessibilityId("NewSignature").Click();

            try
            {
                ActionHelper.WaitForElement("id", "PrimaryButton", 1);
                session.FindElementByAccessibilityId("PrimaryButton").Click();
            }
            catch { }

            ActionHelper.Wait(1);

            var personBox = session.FindElementByClassName("ComboBox");
            personBox.Click();
            var personList = personBox.FindElementsByClassName("ComboBoxItem");
            string personName = personList[0].Text;
            personList[0].Click();
            ActionHelper.Wait(1);
            ActionHelper.DrawLine();

            session.FindElementByXPath("//Text[@Name='Speichern']").Click();
            session.FindElementByAccessibilityId("NavigationViewBackButton").Click();

            session.FindElementByAccessibilityId("NavigationViewProtocols").Click();
            session.FindElementByName("Suchen").SendKeys("Unterschrift Test");
            session.FindElementByName("Suchen").SendKeys(OpenQA.Selenium.Keys.Enter);
            session.FindElementByName("AutoTesting Protokoll - Unterschrift Test").Click();
            session.FindElementByAccessibilityId("Signature").Click();

            try
            {
                session.FindElementByAccessibilityId("NewSignature").Click();
                try
                {
                    ActionHelper.WaitForElement("id", "PrimaryButton", 1);
                    session.FindElementByAccessibilityId("PrimaryButton").Click();
                }
                catch { }
                ActionHelper.Wait(1);
                personBox = session.FindElementByClassName("ComboBox");
                personBox.Click();
                personList = personBox.FindElementsByClassName("ComboBoxItem");
                personList[0].Click();
                ActionHelper.Wait(1);
                ActionHelper.DrawLine();
                session.FindElementByXPath("//Text[@Name='Speichern']").Click();
                session.FindElementByAccessibilityId("NavigationViewBackButton").Click();
            }
            catch
            {
                Log.Error("Signature not found");
                Assert.Fail("Signature not found");
            }

            session.FindElementByAccessibilityId("NavigationViewBackButton").Click();

            ActionHelper.Wait(1);
            #endregion Signature Test
        }
    }
}
