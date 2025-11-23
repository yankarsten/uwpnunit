using Serilog;
using ActionHelper = UWP_Nunit.ActionHelpers.ActionHelpers;

namespace UWP_Nunit.Tests.S
{
    internal class S2__SynchSwitch : BaseTestClass
    {
        [Test, Order(11)]
        [Apartment(ApartmentState.STA)]
        public async Task S2_SynchSwitch()
        {
            Log.Information("Starting test: S2_SynchSwitch");
            ActionHelper.Login();

            ActionHelper.ChooseTenant("Private");
            session.FindElementByAccessibilityId("SettingsItem").Click();
            session.FindElementByAccessibilityId("synchronization").Click();
            var syncSwitch = session.FindElementByAccessibilityId("Synchronize");
            var toggleState = syncSwitch.GetAttribute("Toggle.ToggleState");
            if (toggleState == "0")
            {
                syncSwitch.Click();
                session.FindElementByAccessibilityId("Save").Click();
                ActionHelper.Wait(1);
            }

            session.FindElementByAccessibilityId("Profile").Click();
            ActionHelper.ChooseTenant("PSE Solutions GmbH");
            session.FindElementByAccessibilityId("SettingsItem").Click();
            session.FindElementByAccessibilityId("synchronization").Click();
            syncSwitch = session.FindElementByAccessibilityId("Synchronize");
            toggleState = syncSwitch.GetAttribute("Toggle.ToggleState");
            if (toggleState == "1")
            {
                syncSwitch.Click();
                session.FindElementByAccessibilityId("Save").Click();
                ActionHelper.Wait(1);
            }

            session.FindElementByAccessibilityId("Profile").Click();
            ActionHelper.ChooseTenant("Private");
            session.FindElementByAccessibilityId("SettingsItem").Click();
            session.FindElementByAccessibilityId("synchronization").Click();
            syncSwitch = session.FindElementByAccessibilityId("Synchronize");
            toggleState = syncSwitch.GetAttribute("Toggle.ToggleState");
            if (toggleState != "1")
                Assert.Fail("Sync option for first tenant did not persist.");

            session.FindElementByAccessibilityId("Profile").Click();
            ActionHelper.ChooseTenant("PSE Solutions GmbH");
            session.FindElementByAccessibilityId("SettingsItem").Click();
            session.FindElementByAccessibilityId("synchronization").Click();
            syncSwitch = session.FindElementByAccessibilityId("Synchronize");
            toggleState = syncSwitch.GetAttribute("Toggle.ToggleState");
            if (toggleState != "0")
                Assert.Fail("Sync option for second tenant did not persist.");

            Log.Information("Test S2_SynchSwitch succeeded\n");
        }
    }
}
