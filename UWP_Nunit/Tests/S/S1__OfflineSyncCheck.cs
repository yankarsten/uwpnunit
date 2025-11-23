using Serilog;
using ActionHelper = UWP_Nunit.ActionHelpers.ActionHelpers;

namespace UWP_Nunit.Tests.S
{
    internal class S1__OfflineSyncCheck : BaseTestClass
    {
        [Test, Order(10)]
        [Apartment(ApartmentState.STA)]
        public async Task S1_OfflineSyncCheck()
        {
            Log.Information("Starting test: S1_OfflineSyncCheck");

            ActionHelper.Logout();

            AppManager.RestartApp();

            ActionHelper.BlockInternetAccess();

            session.FindElementByAccessibilityId("SettingsItem").Click();
            session.FindElementByAccessibilityId("synchronization").Click();
            var syncSwitch = session.FindElementByAccessibilityId("Synchronize");

            var toggleState = syncSwitch.GetAttribute("Toggle.ToggleState");
            Log.Information("\tVerifying sync settings...");

            if (toggleState == "1")
            {
                Log.Warning("TEST ABORTED - Sync switch is on while the device is offline.");
                Assert.Fail("Synch switch is on while the device is offline");
            }
            else
            {
                syncSwitch.Click();
                session.FindElementByAccessibilityId("Save").Click();

                try
                {
                    ActionHelper.WaitForElement("name", "Warnung", 1);
                    session.FindElementByAccessibilityId("CloseButton").Click();
                }
                catch
                {
                    Log.Warning("TEST ABORTED - Error with sync popup.");
                    Assert.Fail("Error with sync popup");
                }
            }
            Log.Information("\tSync settings are set correctly.");
            Log.Information("Test S1_OfflineSyncCheck succeeded\n");

            ActionHelper.EnableInternetAccess();
            AppManager.RestartApp();
        }
    }
}
