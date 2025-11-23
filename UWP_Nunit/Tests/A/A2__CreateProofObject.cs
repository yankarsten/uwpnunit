using Serilog;
using ActionHelper = UWP_Nunit.ActionHelpers.ActionHelpers;

namespace UWP_Nunit.Tests.A
{
    internal class A2__CreateProofObject : BaseTestClass
    {
        [Test, Order(2)]
        [Apartment(ApartmentState.STA)]
        public void A2_CreateProofObject()
        {
            Log.Information("Starting test: A2_CreateProofObject");

            ActionHelper.Logout();

            string objectNumber = new Random().Next(100, 1000).ToString();
            string objectName = $"AutoTesting Prüfobjekt {objectNumber}";

            CreateProofObject(objectName);

            ActionHelper.Wait(2);
        }

        public void CreateProofObject(string objectName)
        {
            session.FindElementByAccessibilityId("NavigationViewDeficiencyTemplates").Click();
            session.FindElementByAccessibilityId("NavigationViewDeficiencyTemplates").Click();

            Log.Information("\tCreating new proof object...");
            try
            {
                session.FindElementByAccessibilityId("AddDeficiency").Click();

                session.FindElementByAccessibilityId("TitleObjetkt").Click();
                session.FindElementByAccessibilityId("TitleObjetkt").SendKeys(objectName);

                session.FindElementByAccessibilityId("CheckList").Click();

                for (int i = 1; i <= 5; i++)
                {
                    Log.Information($"\t\tAdding proof position {i}...");
                    try
                    {
                        session.FindElementByAccessibilityId("AddTestPostion").Click();
                        if (i == 1)
                            session.FindElementByAccessibilityId("PrimaryButton").Click();
                        session.FindElementByAccessibilityId("TitlePosition").SendKeys("P" + i);
                        session.FindElementByAccessibilityId("TextPosition").SendKeys("Text" + i);
                        session.FindElementByAccessibilityId("Save").Click();

                        Log.Information($"\t\tProof position {i} succesfully created.");
                    }
                    catch (Exception ex)
                    {
                        Log.Error($"TEST ABORTED - Failed to create proof position {i}.");
                        Assert.Fail($"Failed to create proof position {i}. Exception: {ex.Message}");
                    }
                }
                session.FindElementByAccessibilityId("Save").Click();

                Log.Information("\tProof object succesfully created.");
            }
            catch (Exception ex)
            {
                Log.Error("TEST ABORTED - Failed to create proof object.");
                Assert.Fail($"Failed to create proof object. Exception: {ex.Message}");
            }
            Log.Information("Test A2_CreateProofObject succeeded\n");
        }

    }
}
