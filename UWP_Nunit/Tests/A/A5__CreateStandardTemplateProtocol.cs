using Serilog;
using System.Globalization;
using UWP_Nunit.Pdf;
using ActionHelper = UWP_Nunit.ActionHelpers.ActionHelpers;

namespace UWP_Nunit.Tests.A
{
    internal class A5__CreateStandardTemplateProtocol : BaseTestClass
    {
        [Test, Order(5)]
        [Apartment(ApartmentState.STA)]
        public void A5_CreateStandardTemplateProtocol()
        {
            Log.Information("Starting test: A5_CreateStandardTemplateProtocol");

            ActionHelper.Logout();

            CreateStandardTemplateProtocol("AutoTesting Protokoll 2", "AutoTesting");

            Log.Information("Test A5_CreateStandardTemplateProtocol succeeded\n");
        }

        public void CreateStandardTemplateProtocol(string protocolName, string customProofObject)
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

            var themeList = session.FindElementByClassName("ListView");
            var themeRows = themeList.FindElementsByClassName("ListViewItem");
            random = new Random();
            index = random.Next(themeRows.Count);
            var randomRow = themeRows[index];

            var randomThemeName = randomRow.FindElementByClassName("TextBlock").Text;
            randomRow.FindElementByClassName("ToggleSwitch").Click();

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

                //var durationBox = session.FindElementByAccessibilityId("pProtocolDuration");
                //durationBox.Click();
                //durationBox.SendKeys(OpenQA.Selenium.Keys.Home);
                //var durationItems = durationBox.FindElementsByClassName("ComboBoxItem");
                //durationItems[1].Click();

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

            #region Persons

            Log.Information("\t\tAdding persons...");
            session.FindElementByAccessibilityId("Participant").Click();

            //check persons
            for (int i = 1; i <= 4; i++)
            {
                try
                {
                    ActionHelper.WaitForElement("name", $"Nachname-{i} Vorname-{i}", 1);
                }
                catch
                {
                    Assert.Fail($"Expected participant not found");
                }
            }

            //add persons
            for (int i = 1; i <= 3; i++)
            {
                Log.Information($"\t\t\tAdding person {i}...");

                try
                {
                    var participant = new Participant
                    {
                        FirstName = "VName-" + i,
                        LastName = "NName-" + i,
                        Email = $"additionaltest{i}@gmx.ch"
                    };

                    session.FindElementByAccessibilityId("AddPerson").Click();
                    if (i == 1)
                        session.FindElementByAccessibilityId("PrimaryButton").Click();
                    session.FindElementByAccessibilityId("Firstname").Click();
                    session.FindElementByAccessibilityId("Firstname").SendKeys(participant.FirstName);
                    session.FindElementByAccessibilityId("Surname").Click();
                    session.FindElementByAccessibilityId("Surname").SendKeys(participant.LastName);
                    session.FindElementByAccessibilityId("Email").Click();
                    session.FindElementByAccessibilityId("Email").SendKeys(participant.Email);

                    //function
                    participant.Function = ActionHelper.SelectCombo("Function", null);

                    //type
                    participant.Type = ActionHelper.SelectCombo("PersonTyp", null);

                    //distribution list
                    participant.Distribution = ActionHelper.SelectCombo("DistributionList", null);

                    session.FindElementByAccessibilityId("Save").Click();

                    creationData.Participants.Add(participant);

                    Log.Information($"\t\t\tPerson {i} added successfully.");
                }
                catch (Exception ex)
                {
                    Log.Error($"TEST ABORTED - Failed adding person {i}.");
                    Assert.Fail($"Failed adding person {i}. Exception: {ex}");
                }
            }
            Log.Information("\t\tAll persons succesfully added.");
            Log.Information("");

            Console.WriteLine(creationData);

            #endregion Persons

            #region Themes

            session.FindElementByAccessibilityId("Themen").Click();
            ActionHelper.Wait(1);
            ActionHelper.WaitForAllThemesToLoad();

            Log.Information("\t\tAdding themes...");
            try
            {
                session.FindElementByName("Traktandum hinzufügen").Click();
                session.FindElementByAccessibilityId("btnAgendaItemTitle").Click();
                session.FindElementByAccessibilityId("btnAgendaItemTitle").SendKeys("Extra Theme");
                session.FindElementByAccessibilityId("Save").Click();

                Log.Information("\t\t\t377-SRD-344 - OK");
            }
            catch
            {
                Log.Information("\t\t\t377-SRD-344 - FAILED");
                Assert.Fail("377-SRD-344 - FAILED");
            }

            // info
            Log.Information("\t\t\tAdding info...");
            try
            {
                string[] filePaths = Directory.GetFiles(ImgFilesDir);
                var elements = session.FindElementsByAccessibilityId("addAgenda");
                elements.Last().Click();
                session.FindElementByAccessibilityId("EdText").Click();
                session.FindElementByAccessibilityId("EdText").SendKeys("Info");

                for (int i = 0; i <= 3; i++)
                {
                    session.FindElementByAccessibilityId("PickPhoto").Click();
                    ActionHelper.Wait(3);
                    Clipboard.SetText(filePaths[i]);
                    SendKeys.SendWait("^v");
                    SendKeys.SendWait("{ENTER}");
                    ActionHelper.Wait(2);
                }

                session.FindElementByAccessibilityId("Save").Click();

                Log.Information("\t\t\tInfo item added successfully.");
            }
            catch (Exception ex)
            {
                Log.Error($"TEST ABORTED - Error adding Information item.");
                Assert.Fail($"Error adding Information item: {ex.Message}");
            }

            // pendenz
            Log.Information("\t\t\tAdding pendenz...");
            try
            {
                ActionHelper.Wait(2);
                var elements = session.FindElementsByAccessibilityId("addAgenda");
                ActionHelper.Wait(1);
                elements.Last().Click();
                ActionHelper.Wait(4);
                var classificationBoxP = session.FindElementByAccessibilityId("PiClassification");
                classificationBoxP.Click();
                ActionHelper.Wait(4);
                var classificationItemsP = classificationBoxP.FindElementsByClassName("ComboBoxItem");
                classificationItemsP[1].Click();
                session.FindElementByAccessibilityId("EdText").Click();
                session.FindElementByAccessibilityId("EdText").SendKeys("Pendenz Test");
                session.FindElementByAccessibilityId("PiWho").Click();
                var whoBox = session.FindElementByAccessibilityId("PiWho");
                var whoItems = whoBox.FindElementsByClassName("ComboBoxItem");
                whoItems[1].Click();
                session.FindElementByAccessibilityId("Save").Click();
                Log.Information("\t\t\tPendenz item added successfully.");
            }
            catch (Exception ex)
            {
                Log.Error($"TEST ABORTED - Error adding Pendenz item.");
                Assert.Fail($"Error adding Pendenz item: {ex.Message}");
            }

            // beschluss
            Log.Information("\t\t\tAdding beschluss...");
            try
            {
                ActionHelper.Wait(2);
                var elements = session.FindElementsByAccessibilityId("addAgenda");
                elements.Last().Click();
                ActionHelper.Wait(4);
                var classificationBoxB = session.FindElementByAccessibilityId("PiClassification");
                classificationBoxB.Click();
                var classificationItemsB = classificationBoxB.FindElementsByClassName("ComboBoxItem");
                classificationItemsB[2].Click();
                session.FindElementByAccessibilityId("EdText").Click();
                session.FindElementByAccessibilityId("EdText").SendKeys("Beschluss Test");
                session.FindElementByAccessibilityId("PiWho").Click();
                var whoBox = session.FindElementByAccessibilityId("PiWho");
                var whoItems = whoBox.FindElementsByClassName("ComboBoxItem");
                whoItems[1].Click();
                session.FindElementByAccessibilityId("Save").Click();
                Log.Information("\t\t\tBeschluss item added successfully.");
            }
            catch (Exception ex)
            {
                Log.Error($"TEST ABORTED - Error adding Beschluss item.");
                Assert.Fail($"Error adding Beschluss item: {ex.Message}");
            }

            // prüfobjekt
            Log.Information("\t\t\tAdding proof object...");
            try
            {
                ActionHelper.Wait(2);
                var elements = session.FindElementsByAccessibilityId("addAgenda");
                elements.Last().Click();
                ActionHelper.Wait(1);
                var classificationBoxPO = session.FindElementByAccessibilityId("PiClassification");
                classificationBoxPO.Click();
                var classificationItemsPO = classificationBoxPO.FindElementsByClassName("ComboBoxItem");
                classificationItemsPO[3].Click();
                var buttons = session.FindElementsByClassName("Button");
                buttons[4].Click();
                session.FindElementByName("Suchen").SendKeys(customProofObject);
                session.FindElementByName("Suchen").SendKeys(OpenQA.Selenium.Keys.Enter);
                Thread.Sleep(2500);
                var el = session.FindElementByXPath($"//*[contains(@Name, '{customProofObject} Prüfobjekt')]");
                el.Click();
                var editBox = session.FindElementByAccessibilityId("EdText");
                editBox.Click();
                editBox.SendKeys(OpenQA.Selenium.Keys.Enter + "Prüfobjekt Test");
                session.FindElementByAccessibilityId("Save").Click();
                Log.Information("\t\t\tPrüfobjekt item added successfully.");
            }
            catch (Exception ex)
            {
                Log.Error($"TEST ABORTED - Error adding Prüfobjekt item.");
                Assert.Fail($"Error adding Prüfobjekt item: {ex.Message}");
            }
            Log.Information("\t\tThemes added succesfully.");

            #endregion Themes

            #region Signatures

            Log.Information($"\t\tAdding signatures...");
            session.FindElementByAccessibilityId("Signature").Click();

            Random rand = new Random();
            int peopleToSign = rand.Next(0, 5);

            for (int i = 0; i <= peopleToSign; i++)
            {
                try
                {
                    ActionHelper.Wait(1);
                    session.FindElementByAccessibilityId("NewSignature").Click();

                    if (i == 0)
                    {
                        try
                        {
                            ActionHelper.WaitForElement("id", "CloseButton", 1);
                            session.FindElementByAccessibilityId("CloseButton").Click();
                        }
                        catch { }
                        try
                        {
                            ActionHelper.WaitForElement("id", "PrimaryButton", 1);
                            session.FindElementByAccessibilityId("PrimaryButton").Click();
                        }
                        catch { }
                    }
                    else
                    {
                        ActionHelper.Wait(1);
                        var textBlocks = session.FindElementsByClassName("TextBlock");
                        var targetItem = textBlocks.FirstOrDefault(p => p.GetAttribute("Name")?.Contains("Es gibt keine Personen") == true);
                        if (targetItem != null)
                            break;
                    }

                    ActionHelper.Wait(1);

                    var personBox = session.FindElementByClassName("ComboBox");
                    personBox.Click();
                    var personList = personBox.FindElementsByClassName("ComboBoxItem");
                    int personToSign = rand.Next(0, personList.Count);
                    personList[personToSign].Click();
                    ActionHelper.Wait(1);
                    ActionHelper.DrawLine();

                    var saveButton = session.FindElementByXPath("//Text[@Name='Speichern']");
                    saveButton.Click();
                    Log.Information($"\t\t\tSignature {i} succesfully added.");
                }
                catch (Exception ex)
                {
                    Log.Error($"TEST ABORTED - Error adding Signature.");
                    Assert.Fail($"Error adding Signature item: {ex.Message}");
                }
            }

            try
            {
                ActionHelper.WaitForElement("id", "CloseButton", 2);
                session.FindElementByAccessibilityId("CloseButton").Click();
            }
            catch { }

            Log.Information($"\t\tAll signatures succesfully added.");

            #endregion Signatures

            #region Pdf
            string datajson = System.Text.Json.JsonSerializer.Serialize(creationData);
            session.FindElementByAccessibilityId("Pdf").Click();
            ActionHelper.SaveProtocolPdf();
            ActionHelper.SendProtocolPdf();
            #endregion Pdf

            ActionHelper.Wait(2);
        }
    }
}
