using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Interactions;
using ActionHelper = UWP_Nunit.ActionHelpers.ActionHelpers;

namespace UWP_Nunit.Tests.B
{
    internal class B2__DeleteAutotestingData : BaseTestClass
    {
        [Test, Order(100)]
        [Apartment(ApartmentState.STA)]
        public async Task B2_DeleteAutotestingData()
        {
            ActionHelper.Login();
            ActionHelper.ChangeEnvSwitch(false);
            ActionHelper.Logout();

            try
            {
                session.FindElementByAccessibilityId("NavigationViewProject").Click();
                ActionHelper.Wait(1);
                session.FindElementByAccessibilityId("PrimaryButton").Click();
                ActionHelper.Wait(3);
                session.FindElementByAccessibilityId("PrimaryButton").Click();
            }
            catch { }

            //delete protocols
            session.FindElementByAccessibilityId("NavigationViewProtocols").Click();
            session.FindElementByName("Suchen").Clear();
            session.FindElementByName("Suchen").SendKeys("AutoTesting Protokoll");
            SendKeys.SendWait("{ENTER}");
            DeleteItemsInMenuList("GridViewItem");

            //delete projects
            session.FindElementByAccessibilityId("NavigationViewProject").Click();
            session.FindElementByAccessibilityId("navigationView").Click();

            session.FindElementByAccessibilityId("TextBox").Click();
            session.FindElementByAccessibilityId("TextBox").Clear();
            session.FindElementByAccessibilityId("TextBox").SendKeys("AutoTesting");
            SendKeys.SendWait("{ENTER}");

            DeleteItemsInMenuList("ListViewItem");

            //delete templates
            session.FindElementByAccessibilityId("NavigationViewProtocolTemplates").Click();
            session.FindElementByAccessibilityId("navigationView").Click();

            session.FindElementByAccessibilityId("TextBox").Click();
            session.FindElementByAccessibilityId("TextBox").Clear();
            session.FindElementByAccessibilityId("TextBox").SendKeys("AutoTesting");
            SendKeys.SendWait("{ENTER}");
            DeleteItemsInMenuList("ListViewItem");

            //delete proof objects
            session.FindElementByAccessibilityId("NavigationViewDeficiencyTemplates").Click();
            session.FindElementByAccessibilityId("navigationView").Click();

            session.FindElementByAccessibilityId("TextBox").Click();
            session.FindElementByAccessibilityId("TextBox").Clear();
            session.FindElementByAccessibilityId("TextBox").SendKeys("AutoTesting");
            SendKeys.SendWait("{ENTER}");
            DeleteItemsInMenuList("ListViewItem");
        }
        private void DeleteItemsInMenuList(string className)
        {
            WindowsElement element = null;
            while (true)
            {

                try
                {
                    ActionHelper.WaitForElementClassName(className, 2);
                    element = session.FindElementsByClassName(className).FirstOrDefault();
                }
                catch
                {
                    break;
                }

                Actions actions = new Actions(session);
                WindowsElement elementLocator = element;
                actions.ContextClick(elementLocator).Perform();
                try
                {
                    session.FindElementByName("Löschen").Click();
                    session.FindElementByAccessibilityId("PrimaryButton").Click();
                }
                catch { }
                ActionHelper.Wait(2);
            }
        }

    }
}
