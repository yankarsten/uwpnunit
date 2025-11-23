using Serilog;
using ActionHelper = UWP_Nunit.ActionHelpers.ActionHelpers;

namespace UWP_Nunit.Tests.A
{
    internal class A1__CreateProject : BaseTestClass
    {
        [Test, Order(1)]
        [Apartment(ApartmentState.STA)]
        public void A1_CreateProject()
        {
            Log.Information("Starting test: A1_CreateProject");

            ActionHelper.Logout();

            string projectNumber = new Random().Next(100, 1000).ToString();
            string projectName = "AutoTesting Projekt " + projectNumber;
            CreateProject(projectName, projectNumber);
            Log.Information("Test A1_CreateProject succeeded\n");
        }

        public void CreateProject(string projectName, string projectNumber)
        {
            CreateSampleTxtAttachment();

            string projectManager = "Test-Projektleiter";
            string testMeeting = "Testreihe";
            string basePersonFirstName = "Vorname-";
            string basePersonLastName = "Nachname-";
            string attachmentName = "Test Anhang";
            bool success = true;
            var random = new Random();

            Log.Information($"Creating new project: {projectName}...");

            session.FindElementByAccessibilityId("NavigationViewProject").Click();
            session.FindElementByAccessibilityId("NavigationViewProject").Click();
            session.FindElementByAccessibilityId("navigationView").Click();
            session.FindElementByAccessibilityId("AddProjectButton").Click();

            #region GeneralData
            try
            {
                Log.Information($"\tAdding General Data...");
                session.FindElementByAccessibilityId("Projectname").Clear();
                session.FindElementByAccessibilityId("Projectname").SendKeys(projectName);
                session.FindElementByAccessibilityId("Projectnumber").Clear();
                session.FindElementByAccessibilityId("Projectnumber").SendKeys(projectNumber);
                session.FindElementByAccessibilityId("Projectleader").Clear();
                session.FindElementByAccessibilityId("Projectleader").SendKeys(projectManager);

                session.FindElementByAccessibilityId("CDP_FromDate").Click();
                session.FindElementByAccessibilityId("HeaderButton").Click();
                session.FindElementByAccessibilityId("HeaderButton").Click();
                session.FindElementByAccessibilityId("HeaderButton").Click();
                session.FindElementByName("2025").Click();
                session.FindElementByName("Januar").Click();
                session.FindElementByName("1").Click();

                session.FindElementByAccessibilityId("CDP_ToDate").Click();
                session.FindElementByAccessibilityId("HeaderButton").Click();
                session.FindElementByAccessibilityId("HeaderButton").Click();
                session.FindElementByAccessibilityId("HeaderButton").Click();
                session.FindElementByName("2026").Click();
                session.FindElementByName("Januar").Click();
                session.FindElementByName("1").Click();

                Log.Information($"\t\t377-SRD-511 - OK");
                Log.Information($"\t\t377-SRD-512 - OK");
                Log.Information($"\t\t377-SRD-513 - OK");
                Log.Information($"\t\t377-SRD-515 - OK");
            }
            catch
            {
                Log.Warning($"\t\t377-SRD-511 - FAILED");
                Log.Warning($"\t\t377-SRD-512 - FAILED");
                Log.Warning($"\t\t377-SRD-513 - FAILED");
                Log.Warning($"\t\t377-SRD-515 - FAILED");
                success = false;
            }

            if (success)
            {
                Log.Information($"\tGeneral Data added successfully.");
            }
            else
            {
                Log.Error($"TEST ABORTED - Error filling General Data.");
                Assert.Fail($"Error filling General Data.");
            }
            #endregion GeneralData

            #region Meeting Series

            for (int i = 0; i < 2; i++)
            {
                Log.Information($"\tAdding new meeting series: {testMeeting} {i}...");
                try
                {
                    SendKeys.SendWait("{END}");
                    ActionHelper.Wait(1);
                    SendKeys.SendWait("{END}");
                    session.FindElementByAccessibilityId("AddMetting").Click();
                    ActionHelper.Wait(1);
                    var okButtons = session.FindElementsByAccessibilityId("PrimaryButton");
                    if (okButtons.Count > 0)
                        okButtons.FirstOrDefault().Click();

                    session.FindElementByAccessibilityId("SettingsMeeting").Clear();
                    session.FindElementByAccessibilityId("SettingsMeeting").SendKeys(testMeeting + i);

                    //persons
                    for (int j = 1; j <= 4; j++)
                    {
                        string personFunction = "";
                        string personType = "";
                        if (i == 0)
                            ActionHelper. GetPersonFunctionAndType(DokProBusiness, j, out personFunction, out personType);

                        try
                        {
                            Log.Information($"\t\tAdding Person {j}...");
                            session.FindElementByAccessibilityId("AddMetting").Click();

                            ActionHelper.Wait(1);
                            okButtons = session.FindElementsByAccessibilityId("PrimaryButton");
                            if (okButtons.Count > 0)
                                okButtons.FirstOrDefault().Click();

                            session.FindElementByAccessibilityId("Firstname").Clear();
                            session.FindElementByAccessibilityId("Firstname").SendKeys(basePersonFirstName + j);
                            session.FindElementByAccessibilityId("Surname").Clear();
                            session.FindElementByAccessibilityId("Surname").SendKeys(basePersonLastName + j);
                            session.FindElementByAccessibilityId("Email").Clear();
                            session.FindElementByAccessibilityId("Email").SendKeys($"test{j}@gmx.ch");

                            //function
                            ActionHelper.SelectCombo("Function", i == 0 ? personFunction : null);

                            //type
                            ActionHelper.SelectCombo("PersonTyp", i == 0 ? personType : null);

                            //distribution list
                            ActionHelper.SelectCombo("DistributionList", null);

                            session.FindElementByAccessibilityId("Save").Click();

                            Log.Information($"\t\tPerson {j} succesfully added.");
                        }
                        catch (Exception ex)
                        {
                            Log.Error($"TEST ABORTED - Failed to add Person {j}.");
                            Assert.Fail($"Failed to Person {j}. Exception: {ex.Message}");
                        }
                    }

                    //attachment
                    session.FindElementByAccessibilityId("AddAttachment").Click();
                    ActionHelper.Wait(2);
                    session.FindElementByAccessibilityId("PickFile").Click();
                    ActionHelper.Wait(5);
                    Clipboard.SetText(TxtFilePath);
                    SendKeys.SendWait("^v");
                    SendKeys.SendWait("{ENTER}");
                    ActionHelper.Wait(1);
                    session.FindElementByName("Beschreibung").Clear();
                    session.FindElementByName("Beschreibung").SendKeys("Attachment" + i);
                    session.FindElementByAccessibilityId("Save").Click();

                    session.FindElementByAccessibilityId("Save").Click();

                    Log.Information($"\t\t377-SRD-516 - OK");
                    Log.Information($"\tMeeting {i} succesfully added.");
                }
                catch (Exception ex)
                {
                    Log.Warning($"\t\t377-SRD-516 - FAILED");
                    Log.Error($"TEST ABORTED - Failed to add meeting {i}.");
                    Assert.Fail($"Failed to meeting. Exception: {ex.Message}");
                }
            }

            #endregion Meeting Series

            try
            {
                session.FindElementByAccessibilityId("Save").Click();
                Log.Information($"\t\t377-SRD-510 - OK");
            }
            catch
            {
                Log.Information($"\t\t377-SRD-510 - FAILED");
                Assert.Fail("Failed creating project.");
            }

            Log.Information($"\tProject succesfully saved.");

            ActionHelper.Wait(2);
        }

    }
}
