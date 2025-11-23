using Serilog;
using System.Globalization;
using UWP_Nunit.Pdf;
using ActionHelper = UWP_Nunit.ActionHelpers.ActionHelpers;

namespace UWP_Nunit.Tests.A
{
    internal class A6__CreateSpecificTemplateProtocol : BaseTestClass
    {
        [Test, Order(6)]
        [Apartment(ApartmentState.STA)]
        public void A6_CreateSpecificTemplateProtocol()
        {
            if (!DokProBusiness)
            {
                Log.Information("Starting test: A6_CreateSpecificTemplateProtocol");

                var creationData = new ProtocolCreationData
                {
                    Title = "AutoTesting Protokoll 3",
                    BeginDate = ActionHelper.GetRandomDate(new DateTime(2025, 1, 1), new DateTime(2025, 6, 30)),
                    EndDate = ActionHelper.GetRandomDate(new DateTime(2025, 7, 1), new DateTime(2025, 12, 31)),
                    CompletionDate = ActionHelper.GetRandomDate(new DateTime(2025, 7, 1), new DateTime(2025, 12, 31)),
                    Location = "Rothenburg",
                    ReferenceNumber = new Random().Next(100, 1000).ToString(),
                    Participants = new List<Participant>(),
                };

                ActionHelper.AddDokProLicense();
                AppManager.RestartApp();
                ActionHelper.Logout();

                List<string> templates = new List<string> { "Abnahme des Werkes", "Abnahme des Werkes SIA" };

                foreach (string template in templates)
                {
                    session.FindElementByAccessibilityId("NavigationViewNewProtocol").Click();

                    session.FindElementByAccessibilityId("NavigationViewNewProtocol").Click();
                    session.FindElementByName(template).Click();

                    ActionHelper.Wait(2);
                    var expectedThemesListElement = session.FindElementsByClassName("ListViewItem");
                    var expectedThemesItemElements = expectedThemesListElement
                        .SelectMany(item => item.FindElementsByClassName("TextBlock"))
                        .ToList();

                    var expectedThemes = new List<string>();
                    foreach (var item in expectedThemesItemElements)
                        expectedThemes.Add(item.Text);

                    session.FindElementByAccessibilityId("Ok").Click();

                    #region General Data
                    Log.Information("\t\tFilling general data...");
                    try
                    {
                        session.FindElementByAccessibilityId("TitleProtocol").Clear();
                        session.FindElementByAccessibilityId("TitleProtocol").SendKeys(creationData.Title + " - " + template);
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
                            session.FindElementByAccessibilityId("AddPerson").Click();

                            var participant = new Participant
                            {
                                FirstName = "VName-" + i,
                                LastName = "NName-" + i,
                                Email = $"additionaltest{i}@gmx.ch"
                            };

                            try
                            {
                                ActionHelper.WaitForElement("id", "PrimaryButton", 1);
                                session.FindElementByAccessibilityId("PrimaryButton").Click();
                            }
                            catch { }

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


                            if (template == "Abnahme des Werkes")
                            {
                                try
                                {
                                    ActionHelper.WaitForElement("name", "Bitte geben Sie korrekte Daten ein.", 2);
                                    session.FindElementByAccessibilityId("CloseButton").Click();
                                    session.FindElementByAccessibilityId("Company").Click();
                                    session.FindElementByAccessibilityId("Company").SendKeys("Test Company");
                                    session.FindElementByAccessibilityId("Save").Click();
                                    ActionHelper.WaitForElement("id", "AddPerson", 2);
                                }
                                catch
                                {
                                    Log.Error("TEST ABORTED - Abnahme des Werkes' Person Company functionality did not work.");
                                    Assert.Fail("Abnahme des Werkes' Person Company functionality did not work.");
                                }
                            }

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
                    #endregion Persons

                    #region Themes
                    session.FindElementByAccessibilityId("Themen").Click();
                    ActionHelper.Wait(1);
                    ActionHelper.WaitForAllThemesToLoad();

                    Log.Information($"\tVerifying all themes.");
                    var actualThemesListElement = session.FindElementsByClassName("ListViewItem");
                    var actualThemesItemElements = actualThemesListElement
                        .SelectMany(item => item.FindElementsByClassName("TextBlock"))
                        .ToList();

                    var actualThemes = new List<string>();
                    foreach (var item in actualThemesItemElements)
                        actualThemes.Add(item.Text);

                    bool themesSuccess = true;
                    foreach (var theme in expectedThemes)
                    {
                        if (!actualThemes.Contains(theme))
                        {
                            Log.Warning($"\tTheme '{theme}' not found in Protocol's themes.");
                            themesSuccess = false;
                        }
                    }
                    if (!themesSuccess)
                    {
                        Log.Warning("TEST ABORTED -Not all expected themes found in Protocol's themes.");
                        Assert.Fail("Not all expected themes found in Protocol's themes.");
                    }
                    else
                        Log.Information($"\tAll expected themes correctly found.");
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
                }
                #endregion Signatures

                #region Pdf
                string datajson = System.Text.Json.JsonSerializer.Serialize(creationData);
                session.FindElementByAccessibilityId("Pdf").Click();
                ActionHelper.SaveProtocolPdf();
                ActionHelper.SendProtocolPdf();
                #endregion Pdf

                Log.Information("Test A6_CreateSpecificTemplateProtocol succeeded\n");
                ActionHelper.Wait(2);
            }
        }
    }
}
