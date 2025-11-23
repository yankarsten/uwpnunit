using Serilog;
using ActionHelper = UWP_Nunit.ActionHelpers.ActionHelpers;

namespace UWP_Nunit.Tests.S
{
    internal class S3__SynchTest : BaseTestClass
    {
        [Test, Order(12)]
        [Apartment(ApartmentState.STA)]
        public async Task S3_SynchTest()
        {
            Log.Information("Starting test: S3_SynchTest");

            ActionHelper.Login();

            ActionHelper.ChooseTenant("PSE Solutions GmbH");

            CheckSynchTestProject();
            CheckSynchTestProofObject();
            CheckSynchTestProtocolTemplate();
            CheckSynchTestProtocol();

            Log.Information("Test S3_SynchTest succeeded\n");
        }
        public void CheckSynchTestProject()
        {
            string projectNumber = "4089";
            string projectName = "Synch Test Projekt";

            session.FindElementByAccessibilityId("NavigationViewProject").Click();
            ActionHelper.Wait(1);
            session.FindElementByAccessibilityId("TextBox").Clear();
            session.FindElementByAccessibilityId("TextBox").SendKeys(projectName);
            session.FindElementByAccessibilityId("TextBox").SendKeys(OpenQA.Selenium.Keys.Enter);
            ActionHelper.Wait(1);

            try
            {
                ActionHelper.WaitForElement("name", $"{projectNumber} | {projectName}", 2);
                session.FindElementByName($"{projectNumber} | {projectName}").Click();
            }
            catch
            {
                Log.Error("Project not found");
                Assert.Fail("Project not found");
            }

            try
            {
                ActionHelper.WaitForElement("name", "Test Sitzungsreihe", 2);
                session.FindElementByName("Test Sitzungsreihe").Click();

                ActionHelper.WaitForElement("name", "Karsten Yan", 2);
                ActionHelper.WaitForElement("name", "Bot AutoTesting", 2);
                ActionHelper.WaitForElement("name", "Rotes Quadrat Png", 2);

                session.FindElementByAccessibilityId("NavigationViewBackButton").Click();
                session.FindElementByAccessibilityId("NavigationViewBackButton").Click();
            }
            catch
            {
                Log.Error("Sitzungsreihe not found");
                Assert.Fail("Sitzungsreihe not found");
            }
        }
        public void CheckSynchTestProofObject()
        {
            session.FindElementByAccessibilityId("NavigationViewDeficiencyTemplates").Click();
            session.FindElementByName("Suchen").Clear();
            session.FindElementByName("Suchen").SendKeys("Synch Test");
            session.FindElementByName("Suchen").SendKeys(OpenQA.Selenium.Keys.Enter);

            session.FindElementByName("Synch Test Prüfobjekt").Click();

            for (int i = 1; i <= 3; i++)
            {
                try
                {
                    session.FindElementByName($"PP{i}").Click();
                }
                catch
                {
                    Log.Error($"Proofobject {i} not found");
                    Assert.Fail($"Proofobject {i} not found");
                }

                var positionText = session.FindElementByAccessibilityId("TextPosition").Text;

                if (positionText != $"Synch Test Prüfposition {i}")
                {
                    Log.Error($"Prüfposition {i} not found");
                    Assert.Fail($"Prüfposition {i} not found");
                }

                session.FindElementByAccessibilityId("NavigationViewBackButton").Click();
            }
            session.FindElementByAccessibilityId("NavigationViewBackButton").Click();
        }
        public void CheckSynchTestProtocolTemplate()
        {
            session.FindElementByAccessibilityId("NavigationViewProtocolTemplates").Click();
            session.FindElementByName("Suchen").Clear();
            session.FindElementByName("Suchen").SendKeys("Synch Test");
            session.FindElementByName("Suchen").SendKeys(OpenQA.Selenium.Keys.Enter);

            try
            {
                session.FindElementByName("Synch Test Protocol Template").Click();
            }
            catch
            {
                Log.Error("Protocol Template not found");
                Assert.Fail("Protocol Template not found");
            }

            session.FindElementByAccessibilityId("Participant").Click();

            session.FindElementByName("Karsten Yan");
            session.FindElementByName("Bot AutoTesting");

            session.FindElementByAccessibilityId("AgendaItems").Click();

            session.FindElementByAccessibilityId("expAgenda").Click();

            var textItems = session.FindElementsByClassName("TextBlock");

            for (int i = 1; i <= 3; i++)
            {
                var expected = $"Synch Test Eintrag {i}";
                var match = textItems.FirstOrDefault(item =>
                    (item?.GetAttribute("Name") ?? string.Empty).Contains(expected));

                if (match == null)
                {
                    Log.Error($"Agenda Item not found: {i}");
                    Assert.Fail($"Agenda Item not found: {i}");
                }
            }

            session.FindElementByAccessibilityId("NavigationViewBackButton").Click();
        }
        public void CheckSynchTestProtocol()
        {
            session.FindElementByAccessibilityId("NavigationViewProtocols").Click();

            session.FindElementByName("Suchen").Clear();
            session.FindElementByName("Suchen").SendKeys("Synch Test");
            session.FindElementByName("Suchen").SendKeys(OpenQA.Selenium.Keys.Enter);

            session.FindElementByName("Synch Test Protokoll").Click();

            try
            {
                session.FindElementByName("Synch Test Protokoll").Click();
            }
            catch
            {
                Log.Error("Protocol not found");
                Assert.Fail("Protocol not found");
            }

            // Teilnehmer
            session.FindElementByAccessibilityId("Participant").Click();
            try
            {
                session.FindElementByName("Bot AutoTesting");
            }
            catch
            {
                Log.Error("Participant not found");
                Assert.Fail("Participant not found");
            }

            // Traktanden
            session.FindElementByAccessibilityId("Themen").Click();
            session.FindElementByAccessibilityId("expAgenda").Click();
            var textItems = session.FindElementsByClassName("TextBlock");
            for (int i = 1; i <= 3; i++)
            {
                var expected = $"Synch Test Eintrag {i}";
                var match = textItems.FirstOrDefault(item =>
                    (item?.GetAttribute("Name") ?? string.Empty).Contains(expected));
                if (match == null)
                {
                    Log.Error($"Agenda Item not found: {i}");
                    Assert.Fail($"Agenda Item not found: {i}");
                }
            }
            // Anhang
            session.FindElementByAccessibilityId("Attachment").Click();
            session.FindElementByName("Rotes Quadrat Png");

            session.FindElementByAccessibilityId("NavigationViewBackButton").Click();

            session.FindElementByAccessibilityId("CloseButton").Click();
        }
    }
}
