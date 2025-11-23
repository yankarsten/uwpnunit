using PDFGenerator.Models.Dto;
using PDFGenerator.Models.Enums;
using Serilog;
using System.Globalization;
using UWP_Nunit.Pdf;
using ActionHelper = UWP_Nunit.ActionHelpers.ActionHelpers;

namespace UWP_Nunit.Tests.A
{
    internal class A7__CreateInspectionProtocol : BaseTestClass
    {
        [Test, Order(7)]
        [Apartment(ApartmentState.STA)]
        public async Task A7_CreateInspectionProtocol()
        {
            if (!DokProBusiness)
            {
                Log.Information("Starting test: A7_CreateInspectionProtocol");

                var jsonData = new ProtocolJsonData
                {
                    Protocols = new CloudProtocolDto
                    {
                        Id = Guid.NewGuid(),
                        ProtocolState = PDFGenerator.Models.Enums.ProtocolState.Finish,
                        Title = "AutoTesting Protokoll 4 - Inspectionsbericht",
                        StartDate = ActionHelper.GetRandomDate(new DateTime(2025, 1, 1), new DateTime(2025, 6, 30)),
                        EndDate = ActionHelper.GetRandomDate(new DateTime(2025, 7, 1), new DateTime(2025, 12, 31)),
                        CompletionDate = ActionHelper.GetRandomDate(new DateTime(2025, 7, 1), new DateTime(2025, 12, 31)),
                        Location = "Rothenburg",
                        Logo = "",
                        ProtocolNr = 53,
                        DocumentKey = "",
                        ReferenceNumber = "123",
                        HeadRevision = 1,
                        Subrevision = 0,
                        ProtocolTyp = PDFGenerator.Models.Enums.ProtocolTyp.InspectionReport,
                        PdfName = "MOM-250519132837_Inspektionsbericht_elektrischer_Anlage_nach_NIN_2025_A.00.pdf",
                        ProtocolheaderGuid = Guid.NewGuid(),
                        CloudAgendaItems = new List<CloudAgendaItemDto>(),
                        OptionalField = new ProtocolOptionalField
                        {
                            UrgencyOption = UrgencyOption.NoDefects
                        },
                    },
                    Attachments = new List<CloudAttachmentDto>()
                {
                    new CloudAttachmentDto
                    {
                        Id = Guid.NewGuid(),
                        FileDescription = "Attachment0",
                        FileName = "Attachment0.txt",
                        FileExtension = ".txt",
                    }
                },
                    Persons = new List<CloudPersonDto>(),
                    Signatures = new List<CloudSignatureDto>(),
                };

                //for (int t = 0; t <= 6; t++)
                //{

                session.FindElementByAccessibilityId("NavigationViewNewProtocol").Click();
                session.FindElementByName("Inspektionsbericht").Click();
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
                    // Check Title
                    var titleField = session.FindElementByAccessibilityId("TitleProtocol");
                    if (!titleField.Text.Contains("Inspektionsbericht elektrischer Anlage nach NIN"))
                    {
                        Log.Error("TEST ABORTED - Title preset is wrong.");
                        Assert.Fail($"Title preset is wrong.");
                    }

                    // Set Title
                    session.FindElementByAccessibilityId("TitleProtocol").Clear();
                    session.FindElementByAccessibilityId("TitleProtocol").SendKeys(jsonData.Protocols.Title);

                    // Set Project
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
                    targetItem.Click();

                    // Set Inspection Reason
                    session.FindElementByAccessibilityId("InspectionReason").Click();
                    var inspReasonComboBox = session.FindElementByAccessibilityId("InspectionReason");
                    var inspReasons = inspReasonComboBox.FindElementsByClassName("ComboBoxItem");
                    inspReasons[0].Click();
                    jsonData.Protocols.InspectionReason = InspectionReason.Initial;

                    // Meeting Series
                    session.FindElementByAccessibilityId("tsMeetingSerie").Click();
                    var meetingSerieBox = session.FindElementByAccessibilityId("cbMeetingSerie");
                    meetingSerieBox.Click();
                    meetingSerieBox.SendKeys(OpenQA.Selenium.Keys.Home);
                    var meetingItems = meetingSerieBox.FindElementsByClassName("ComboBoxItem");
                    meetingItems[0].Click();
                    meetingItems[0].Click();
                    session.FindElementByAccessibilityId("PrimaryButton").Click();
                    ActionHelper.Wait(2);
                    session.FindElementByAccessibilityId("PrimaryButton").Click();

                    // Dates
                    session.FindElementByAccessibilityId("CDP_FromDate").Click();
                    session.FindElementByAccessibilityId("HeaderButton").Click();
                    session.FindElementByAccessibilityId("HeaderButton").Click();
                    session.FindElementByAccessibilityId("HeaderButton").Click();
                    session.FindElementByName(jsonData.Protocols.StartDate.Year.ToString()).Click();
                    session.FindElementByName(new CultureInfo("de-DE").DateTimeFormat.GetMonthName(jsonData.Protocols.StartDate.Month)).Click();
                    session.FindElementByName(jsonData.Protocols.StartDate.Day.ToString()).Click();
                    session.FindElementByAccessibilityId("CDP_ToDate").Click();
                    session.FindElementByAccessibilityId("HeaderButton").Click();
                    session.FindElementByAccessibilityId("HeaderButton").Click();
                    session.FindElementByAccessibilityId("HeaderButton").Click();
                    session.FindElementByName(jsonData.Protocols.EndDate.Year.ToString()).Click();
                    session.FindElementByName(new CultureInfo("de-DE").DateTimeFormat.GetMonthName(jsonData.Protocols.EndDate.Month)).Click();
                    session.FindElementByName(jsonData.Protocols.EndDate.Day.ToString()).Click();
                    session.FindElementByAccessibilityId("CDP_CompletationDate").Click();
                    session.FindElementByAccessibilityId("HeaderButton").Click();
                    session.FindElementByAccessibilityId("HeaderButton").Click();
                    session.FindElementByAccessibilityId("HeaderButton").Click();
                    session.FindElementByName(jsonData.Protocols.CompletionDate?.Year.ToString()).Click();
                    session.FindElementByName(new CultureInfo("de-DE").DateTimeFormat.GetMonthName(jsonData.Protocols.CompletionDate?.Month ?? 0)).Click();
                    session.FindElementByName(jsonData.Protocols.CompletionDate?.Day.ToString()).Click();

                    // Classification
                    var classificationBox = session.FindElementByAccessibilityId("cbClassification");
                    classificationBox.Click();
                    classificationBox.SendKeys(OpenQA.Selenium.Keys.Home);
                    var classificationItems = classificationBox.FindElementsByClassName("ComboBoxItem");
                    classificationItems[1].Click();

                    jsonData.Protocols.DocumentKey = session.FindElementByAccessibilityId("tbProtocolNumRef").Text.Split('/')[0].Trim();

                    session.FindElementByAccessibilityId("tbReferendenumber").Click();
                    session.FindElementByAccessibilityId("tbReferendenumber").Clear();
                    session.FindElementByAccessibilityId("tbReferendenumber").SendKeys(jsonData.Protocols.ReferenceNumber);
                    session.FindElementByAccessibilityId("tbLocation").Clear();
                    session.FindElementByAccessibilityId("tbLocation").SendKeys(jsonData.Protocols.Location);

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
                var persons = new List<CloudPersonDto>();

                Log.Information("\t\tAdding persons...");
                session.FindElementByAccessibilityId("Participant").Click();

                int index = 1;
                for (int i = 1; i <= 4; i++)
                {
                    string firstName = $"Vorname-{i}";
                    string lastName = $"Nachname-{i}";
                    try
                    {
                        session.FindElementByName($"{lastName} {firstName}");
                    }
                    catch
                    {
                        Assert.Fail($"Expected participant not found");
                    }

                    var personsTabs = session.FindElementsByClassName("ListViewItem");
                    var personTab = personsTabs[index - 1];
                    personTab.Click();

                    if (i == 1)
                        session.FindElementByAccessibilityId("PrimaryButton").Click();

                    string email = session.FindElementByAccessibilityId("Email").Text;
                    string function = session.FindElementByAccessibilityId("Function").Text;
                    string personType = session.FindElementByAccessibilityId("PersonTyp").Text;
                    string distributionList = session.FindElementByAccessibilityId("DistributionList").Text;

                    var personDto = new CloudPersonDto()
                    {
                        Id = Guid.NewGuid(),
                        Firstname = firstName,
                        Surname = lastName,
                        EMailAddress = $"test{i}@gmx.ch",

                        //PLACEHOLDER
                        Distribution = Distribution.Cc,
                        PersonFunction = PersonFunction.Finances,
                    };
                    session.FindElementByAccessibilityId("Save").Click();
                    persons.Add(personDto);
                }

                //add persons
                for (int i = 1; i <= 3; i++)
                {
                    Log.Information($"\t\t\tAdding person {i}...");

                    try
                    {
                        session.FindElementByAccessibilityId("AddPerson").Click();

                        var personDto = new CloudPersonDto()
                        {
                            Id = Guid.NewGuid(),
                            Firstname = "VName-" + i,
                            Surname = "NName-" + i,
                            EMailAddress = $"additionaltest{i}@gmx.ch",

                            PersonTyp = PersonTyp.Participant,
                            Distribution = Distribution.To,
                        };

                        try
                        {
                            ActionHelper.WaitForElement("id", "PrimaryButton", 1);
                            session.FindElementByAccessibilityId("PrimaryButton").Click();
                        }
                        catch { }

                        session.FindElementByAccessibilityId("Firstname").Click();
                        session.FindElementByAccessibilityId("Firstname").SendKeys(personDto.Firstname);
                        session.FindElementByAccessibilityId("Surname").Click();
                        session.FindElementByAccessibilityId("Surname").SendKeys(personDto.Surname);
                        session.FindElementByAccessibilityId("Email").Click();
                        session.FindElementByAccessibilityId("Email").SendKeys(personDto.EMailAddress);

                        // Function
                        string function = string.Empty;
                        switch (i)
                        {
                            case 1:
                                function = "Eigentümer";
                                personDto.PersonFunction = PersonFunction.Owner;
                                break;
                            case 2:
                                function = "Elektrokontrolleur";
                                personDto.PersonFunction = PersonFunction.ElectricalInspector;
                                break;
                            case 3:
                                function = "Betreiber/Anlagenverantwortlicher";
                                personDto.PersonFunction = PersonFunction.Operator;
                                break;

                        }

                        // Function
                        ActionHelper.SelectCombo("Function", function);

                        // Type
                        ActionHelper.SelectCombo("PersonTyp", "Teilnehmer");

                        // Distribution List
                        ActionHelper.SelectCombo("DistributionList", "An");

                        session.FindElementByAccessibilityId("Save").Click();

                        persons.Add(personDto);

                        Log.Information($"\t\t\tPerson {i} added successfully.");
                    }
                    catch (Exception ex)
                    {
                        Log.Error($"TEST ABORTED - Failed adding person {i}.");
                        Assert.Fail($"Failed adding person {i}. Exception: {ex}");
                    }
                }
                jsonData.Persons = persons;
                Log.Information("\t\tAll persons succesfully added.");
                Log.Information("");
                #endregion Persons

                #region Themes
                session.FindElementByAccessibilityId("Themen").Click();
                ActionHelper.Wait(2);

                var cloudAgendaItems = new List<CloudAgendaItemDto>();

                var themeBars = session.FindElementsByClassName("ListViewItem");
                for (int i = 0; i < themeBars.Count; i++)
                {
                    var themeBar = themeBars[i];
                    var themeTitle = themeBar.FindElementByClassName("TextBlock").Text;

                    string text = themeBar.FindElementByClassName("TextBlock").Text;

                    var agendaItemDto = new CloudAgendaItemDto(
                        id: Guid.NewGuid(),
                        position: i,
                        priority: 0,
                        title: text,
                        protocolGuid: Guid.NewGuid(),
                        createdAt: DateTime.UtcNow,
                        updatedAt: null,
                        deletedAt: null);
                    agendaItemDto.AgendaEntries = new List<CloudAgendaEntryDto>();

                    cloudAgendaItems.Add(agendaItemDto);
                }

                session.FindElementsByAccessibilityId("expAgenda").FirstOrDefault().Click();
                session.FindElementByName("Information").Click();
                session.FindElementByAccessibilityId("EdText").Clear();
                session.FindElementByAccessibilityId("EdText").SendKeys("Synch Test Information");

                var agendaEntry = new CloudAgendaEntryDto()
                {
                    Id = Guid.NewGuid(),
                    Position = 0,
                    Priority = 0,
                    Text = "Synch Test Information",
                    AgendaEntryClassification = AgendaEntryClassification.Information,
                    AgendaItemGuid = Guid.NewGuid(),
                    DeficiencyOK = false,
                    DeficiencyNok = false,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                var firstTheme = cloudAgendaItems
                  .FirstOrDefault(x => x.Title == "Sichtprüfung");

                var agendaEntries = new List<CloudAgendaEntryDto> { agendaEntry };
                firstTheme.AgendaEntries = agendaEntries;

                jsonData.Protocols.CloudAgendaItems = cloudAgendaItems;

                session.FindElementByAccessibilityId("Save").Click();

                #endregion Themes

                #region Signatures

                Log.Information($"\t\tAdding signatures...");
                session.FindElementByAccessibilityId("Signature").Click();

                var checkListBox = session.FindElementByAccessibilityId("UrgencyOptionButtons");
                var proofDecisionOptions = checkListBox.FindElementsByClassName("RadioButton");
                proofDecisionOptions[0].Click();

                var signatures = new List<CloudSignatureDto>();

                for (int i = 0; i <= 6; i++)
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

                        Random rand = new Random();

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

                jsonData.Signatures = signatures;

                try
                {
                    ActionHelper.WaitForElement("id", "CloseButton", 2);
                    session.FindElementByAccessibilityId("CloseButton").Click();
                }
                catch { }
                var signature = new CloudSignatureDto
                {
                    Id = Guid.NewGuid(),
                    PersonGuid = Guid.NewGuid(),
                    PictureName = "sign.jpg",
                    Position = 0,
                    ProtocolGuid = jsonData.Protocols.Id,
                };

                signature.PersonGuid = jsonData.Persons.FirstOrDefault(p => p.PersonFunction == PersonFunction.ElectricalInspector).Id;

                string signatureGuid = signature.Id.ToString();

                signatures.Add(signature);
                Log.Information($"\t\tAll signatures succesfully added.");
                #endregion Signatures

                #region Pdf
                string datajson = System.Text.Json.JsonSerializer.Serialize(jsonData);
                session.FindElementByAccessibilityId("Pdf").Click();
                ActionHelper.SaveProtocolPdf();
                Thread.Sleep(2000);
                await PdfUtilities.GetSignatureImgFromPdfAndRename(signatureGuid + ".png");
                await PdfUtilities.AssertEqualPdfs(datajson);
                ActionHelper.SendProtocolPdf();
                #endregion Pdf

                session.FindElementByAccessibilityId("NavigationViewBackButton").Click();


                Log.Information("Test A7_CreateInspectionProtocol succeeded\n");
                ActionHelper.Wait(2);
            }
        }
    }
}
