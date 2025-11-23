using OpenQA.Selenium.Appium.Windows;
using Serilog;
using ActionHelper = UWP_Nunit.ActionHelpers.ActionHelpers;

namespace UWP_Nunit.Tests.A
{
    internal class A3__CreateProtocolTemplate : BaseTestClass
    {
        [Test, Order(3)]
        [Apartment(ApartmentState.STA)]
        public void A3_CreateProtocolTemplate()
        {
            Log.Information("Starting test: A3_CreateProtocolTemplate");

            ActionHelper.Logout();

            CreateProtocolTemplate("AutoTesting Protokollvorlage", "AutoTesting");

            Log.Information("Test A3_CreateProtocolTemplate succeeded\n");
        }

        public void CreateProtocolTemplate(string protocolName, string customProofObject)
        {
            session.FindElementByAccessibilityId("NavigationViewProtocolTemplates").Click();
            session.FindElementByAccessibilityId("NavigationViewProtocolTemplates").Click();

            Log.Information("\tCreating new protocol template...");
            try
            {
                session.FindElementByAccessibilityId("AddProtocol").Click();
                session.FindElementByAccessibilityId("Title").Click();
                session.FindElementByAccessibilityId("Title").SendKeys(protocolName);
                session.FindElementByAccessibilityId("Type").Click();
                session.FindElementByAccessibilityId("Type").SendKeys("AutoTesting");

                session.FindElementByAccessibilityId("Participant").Click();

                //persons
                Log.Information("\t\tAdding persons...");
                for (int i = 1; i <= 5; i++)
                {
                    try
                    {
                        Log.Information($"\t\t\tAdding person {i}...");

                        session.FindElementByAccessibilityId("NewPerson").Click();

                        if (i == 1)
                            session.FindElementByAccessibilityId("PrimaryButton").Click();

                        session.FindElementByAccessibilityId("Firstname").Click();
                        session.FindElementByAccessibilityId("Firstname").SendKeys("Vorname-" + i);
                        session.FindElementByAccessibilityId("Surname").Click();
                        session.FindElementByAccessibilityId("Surname").SendKeys("Nachname-" + i);
                        session.FindElementByAccessibilityId("Email").Click();
                        session.FindElementByAccessibilityId("Email").SendKeys($"test{i}@gmx.ch");

                        //function
                        ActionHelper.SelectCombo("Function", null);

                        //type
                        ActionHelper.SelectCombo("PersonTyp", null);

                        //distribution list
                        ActionHelper.SelectCombo("DistributionList", null);

                        session.FindElementByAccessibilityId("Save").Click();
                        ActionHelper.Wait(1);
                        Log.Information($"\t\t\tPerson {i} succesfully added.");
                    }
                    catch (Exception ex)
                    {
                        Log.Error($"TEST ABORTED - Failed adding person {i}.");
                        Assert.Fail($"Failed adding person {i}. Exception: {ex}");
                    }
                }
                Log.Information("\t\tAll persons succesfully added.");
                Log.Information("");

                session.FindElementByAccessibilityId("AgendaItems").Click();

                //themes
                Log.Information("\tAdding themes...");


                try
                {
                    for (int i = 1; i <= 6; i++)
                    {
                        WindowsElement element;

                        ActionHelper.Wait(1);

                        session.FindElementByAccessibilityId("NewAgenda").Click();
                        session.FindElementByAccessibilityId("btnAgendaItemTitle").Click();
                        session.FindElementByAccessibilityId("btnAgendaItemTitle").SendKeys("Theme-" + i);
                        session.FindElementByAccessibilityId("Save").Click();

                        if (i == 1)
                        {
                            //info
                            var elements = session.FindElementsByAccessibilityId("AddAgendaEntry");
                            elements.Last().Click();
                            session.FindElementByAccessibilityId("EdText").Click();
                            session.FindElementByAccessibilityId("EdText").SendKeys("Info-" + i);
                            session.FindElementByAccessibilityId("Save").Click();

                            //pendenz
                            elements = session.FindElementsByAccessibilityId("AddAgendaEntry");
                            elements.Last().Click();
                            ActionHelper.Wait(1);
                            var classificationBox = session.FindElementByAccessibilityId("PiClassification");
                            classificationBox.Click();
                            var classificationItems = classificationBox.FindElementsByClassName("ComboBoxItem");
                            classificationItems[1].Click();
                            session.FindElementByAccessibilityId("EdText").Click();
                            session.FindElementByAccessibilityId("EdText").SendKeys("Pendenz Test");
                            session.FindElementByAccessibilityId("PiWho").Click();
                            var whoBox = session.FindElementByAccessibilityId("PiWho");
                            var whoItems = whoBox.FindElementsByClassName("ComboBoxItem");
                            whoItems[1].Click();
                            session.FindElementByAccessibilityId("Save").Click();

                            //beschluss
                            elements = session.FindElementsByAccessibilityId("AddAgendaEntry");
                            elements.Last().Click();
                            ActionHelper.Wait(1);
                            classificationBox = session.FindElementByAccessibilityId("PiClassification");
                            classificationBox.Click();
                            classificationItems = classificationBox.FindElementsByClassName("ComboBoxItem");
                            classificationItems[2].Click();
                            session.FindElementByAccessibilityId("EdText").Click();
                            session.FindElementByAccessibilityId("EdText").SendKeys("Beschluss Test");
                            session.FindElementByAccessibilityId("PiWho").Click();
                            whoBox = session.FindElementByAccessibilityId("PiWho");
                            whoItems = whoBox.FindElementsByClassName("ComboBoxItem");
                            whoItems[1].Click();
                            session.FindElementByAccessibilityId("Save").Click();

                            //prüfobjekt
                            elements = session.FindElementsByAccessibilityId("AddAgendaEntry");
                            elements.Last().Click();
                            ActionHelper.Wait(1);
                            classificationBox = session.FindElementByAccessibilityId("PiClassification");
                            classificationBox.Click();
                            classificationItems = classificationBox.FindElementsByClassName("ComboBoxItem");
                            classificationItems[3].Click();

                            var buttons = session.FindElementsByClassName("Button");
                            buttons[2].Click();
                            session.FindElementByName("Suchen").SendKeys(customProofObject);
                            session.FindElementByName("Suchen").SendKeys(OpenQA.Selenium.Keys.Enter);
                            Thread.Sleep(2500);
                            var el = session.FindElementByXPath($"//*[contains(@Name, '{customProofObject} Prüfobjekt')]");
                            el.Click();
                            Thread.Sleep(2500);

                            session.FindElementByName("Prüfposition Hinzufügen").Click();
                            session.FindElementByAccessibilityId("PrimaryButton").Click();
                            ActionHelper.Wait(2);
                            session.FindElementByName("Text").Clear();
                            session.FindElementByName("Text").SendKeys("Test Prüfposition 1");
                            session.FindElementByName("Speichern").Click();

                            session.FindElementByName("Prüfposition Hinzufügen").Click();
                            ActionHelper.Wait(2);
                            session.FindElementByName("Text").Clear();
                            session.FindElementByName("Text").SendKeys("Test Prüfposition 2");
                            session.FindElementByName("Speichern").Click();

                            session.FindElementByAccessibilityId("Save").Click();
                        }

                        if (i > 1 && i < 6)
                        {
                            var elements = session.FindElementsByAccessibilityId("AddAgendaEntry");
                            elements.Last().Click();
                            session.FindElementByAccessibilityId("EdText").Click();
                            session.FindElementByAccessibilityId("EdText").SendKeys("Info-" + i);
                            session.FindElementByAccessibilityId("Save").Click();
                        }
                        if (i == 6)
                        {
                            for (int j = 1; j <= 4; j++)
                            {
                                var elements = session.FindElementsByAccessibilityId("AddAgendaEntry");
                                elements.Last().Click();
                                ActionHelper.Wait(1);
                                var classificationBox = session.FindElementByAccessibilityId("PiClassification");
                                classificationBox.Click();
                                var classificationItems = classificationBox.FindElementsByClassName("ComboBoxItem");
                                classificationItems[3].Click();

                                var objectBox = session.FindElementByAccessibilityId("PiObject");
                                objectBox.Click();
                                ActionHelper.Wait(1);
                                objectBox.SendKeys(OpenQA.Selenium.Keys.Home);
                                var items = session.FindElementsByClassName("ComboBoxItem");
                                var targetItem = items[0].FindElementByClassName("TextBlock");
                                targetItem.SendKeys(OpenQA.Selenium.Keys.Enter);


                                var editBox = session.FindElementByAccessibilityId("EdText");
                                editBox.Click();
                                editBox.SendKeys(OpenQA.Selenium.Keys.Enter + $"Prüfobjekt Test-{j}");

                                session.FindElementByName("Prüfposition Hinzufügen").Click();
                                session.FindElementByAccessibilityId("PrimaryButton").Click();
                                ActionHelper.Wait(2);
                                session.FindElementByName("Text").Clear();
                                session.FindElementByName("Text").SendKeys("Test Prüfposition 1");
                                session.FindElementByName("Speichern").Click();

                                session.FindElementByName("Prüfposition Hinzufügen").Click();
                                ActionHelper.Wait(2);
                                session.FindElementByName("Text").Clear();
                                session.FindElementByName("Text").SendKeys("Test Prüfposition 2");
                                session.FindElementByName("Speichern").Click();

                                session.FindElementByAccessibilityId("Save").Click();
                            }
                        }
                        var elements2 = session.FindElementsByAccessibilityId("expAgenda");
                        elements2.Last().Click();
                    }
                    Log.Information("\tThemes succesfully added.");
                }
                catch (Exception ex)
                {
                    Log.Error("TEST ABORTED - Failed to add themes.");
                    Assert.Fail($"Failed to add themes. Exception: {ex}");
                }

            }
            catch (Exception ex)
            {
                Log.Error("TEST ABORTED - Failed to create protocol template.");
                Assert.Fail($"Failed to create protocol template. Exception: {ex}");
            }
            Log.Information("Protocol template succesfully created.");
            Log.Information("");


            ActionHelper.Wait(2);
        }
    }
}
