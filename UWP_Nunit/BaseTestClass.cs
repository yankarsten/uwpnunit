using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Remote;
using OpenQA.Selenium.Support.UI;
using Serilog;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Management.Automation;
using System.Runtime.CompilerServices;
using ActionHelper = UWP_Nunit.ActionHelpers.ActionHelpers;

namespace UWP_Nunit
{
    public class BaseTestClass
    {
        private const string WindowsUWP = "PSESolutions.DokPro_sw895w74ayc5w!App";
        private const string WindowsBusinessUWP = "PSESolutions.10856DEF15849_sw895w74ayc5w!App";
        private static string currentDokProAppId = null;
        private const string WindowsApplicationDriverUrl = "http://127.0.0.1:4723";
        private const string OutlookId = @"C:\Program Files\Microsoft Office\root\Office16\OUTLOOK.EXE";
        protected WindowsDriver<WindowsElement> session => AppManager.App;

        public string TxtFilePath;
        public string ImgFilesDir;

        readonly bool initialConfig = bool.Parse(ConfigManager.Configuration["InitialSyncConfig"]);
        public readonly bool DokProBusiness = bool.Parse(ConfigManager.Configuration["DokProBusiness"]);
        readonly bool playgroundTest = bool.Parse(ConfigManager.Configuration["Playground"]);
        readonly string winAppDriverPath = ConfigManager.Configuration["WinAppDriverPath"];

        //protected static WindowsDriver session;

        [OneTimeSetUp]
        public void Setup()
        {
            Log.Logger = new LoggerConfiguration()
                .WriteTo.File($"Logs/UITests-{DateTime.Now:yyyyMMdd_HHmmss}.log")
                .CreateLogger();

            var culture = new CultureInfo("de-CH");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            RunProcess(winAppDriverPath);
            CleanTestFilesFolder();
            DeleteDokProLicense();
            SwitchKeyboardLayout("en-US");

            AppManager.StartApp();

            var waitText = new DefaultWait<WindowsDriver<WindowsElement>>(session)
            {
                Timeout = TimeSpan.FromSeconds(20),
                PollingInterval = TimeSpan.FromMilliseconds(500)
            };
            while (true)
            {
                var textElement = waitText.Until(driver => driver.FindElementsByClassName("TextBlock"));
                if (textElement.Count > 0)
                    break;
            }

            if (!playgroundTest)
            {
                Thread.Sleep(2000);
                Log.Information("Starting Setup...");

                ActionHelper.ClosePopups();
                ActionHelper.SetAppDefaultLanguage();
                if (initialConfig)
                    ActionHelper.DokProSyncInitialization();

                ActionHelper.CreatePremiumCheatProjectIfMissing();
                Log.Information("Setup finished");
            }

        }
        [OneTimeTearDown]
        public void TearDown()
        {
            //SwitchKeyboardLayout("de-CH");
            session.Quit();
        }
        #region Setup Helper Methods
        private static void CleanTestFilesFolder()
        {
            string directoryPath = ConfigManager.Configuration["TestFilesPath"];
            if (!Directory.Exists(directoryPath))
                Directory.CreateDirectory(directoryPath);

            var targetDir = new DirectoryInfo(directoryPath);

            foreach (var dir in targetDir.GetDirectories("Protokoll*"))
                dir.Delete(true);
        }
        public static void DeleteDokProLicense()
        {
            string roamingStateDir = GetRoamingStateDir();

            DirectoryInfo directory = new DirectoryInfo(roamingStateDir);
            foreach (FileInfo file in directory.GetFiles())
            {
                file.Delete();
            }
        }
        private static string GetRoamingStateDir()
        {
            string packagesPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Packages"
            );

            string dokProAppDir = Directory
                .EnumerateDirectories(packagesPath, "PSESolutions.DokPro*")
                .FirstOrDefault();

            string roamingStateDir = Path.Combine(dokProAppDir, "RoamingState");
            return roamingStateDir;
        }
        public static void SwitchKeyboardLayout(string lang)
        {
            var script = $@"
        $Lang = '{lang}'
        if (-not (Get-WinUserLanguageList | Where-Object LanguageTag -eq $Lang)) {{
            $LangList = Get-WinUserLanguageList
            $LangList.Add($Lang)
            Set-WinUserLanguageList $LangList -Force
        }}
        $LangList = Get-WinUserLanguageList
        $SelectedLang = $LangList | Where-Object LanguageTag -eq $Lang
        $LangList.Remove($SelectedLang)
        $LangList.Insert(0, $SelectedLang)
        Set-WinUserLanguageList $LangList -Force
    ";

            Process.Start(new ProcessStartInfo
            {
                FileName = "powershell.exe", // Windows PowerShell 5.1
                Arguments = $"-NoProfile -ExecutionPolicy Bypass -Command \"{script}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            });
        }
        private static void RunProcess(string filePath)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = filePath,
                UseShellExecute = true,
            };
            Process process = Process.Start(startInfo);
        }
        public void CreateSampleImgAttachments()
        {
            Log.Information("Creating sample image files...");
            try
            {
                string directoryPath = @"C:\DokProUWPTestFiles\ImgFiles";
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                Random rand = new Random();
                for (int i = 0; i < 4; i++)
                {
                    string fileName = $"testimage_{i + 1}.jpg";
                    string filePath = Path.Combine(directoryPath, fileName);

                    using (Bitmap bmp = new Bitmap(100, 100))
                    {
                        using (Graphics gfx = Graphics.FromImage(bmp))
                        {
                            Color color1 = Color.FromArgb(rand.Next(256), rand.Next(256), rand.Next(256));
                            Color color2 = Color.FromArgb(rand.Next(256), rand.Next(256), rand.Next(256));
                            using (LinearGradientBrush brush = new LinearGradientBrush(
                                new Rectangle(0, 0, bmp.Width, bmp.Height),
                                color1,
                                color2,
                                LinearGradientMode.Horizontal))
                            {
                                gfx.FillRectangle(brush, 0, 0, bmp.Width, bmp.Height);
                            }
                        }
                        bmp.Save(filePath, ImageFormat.Jpeg);
                    }

                    Log.Information($"\tSample image file created at {filePath}.");
                    ImgFilesDir = directoryPath;
                }
            }
            catch (Exception ex)
            {
                Log.Warning("\tFailed to create sample image files.");
                Assert.Fail($"Failed to create sample image files. Exception: {ex}");
            }
        }
        public void CreateSampleTxtAttachment()
        {
            string directoryPath = ConfigManager.Configuration["TestFilesPath"];
            string txtFilePath = Path.Combine(directoryPath, "testattachment.txt");
            File.WriteAllText(txtFilePath, "attachment test");
            TxtFilePath = txtFilePath;
        }
        public void CloseOutlook()
        {
            Log.Information("\tClosing Outlook...");
            try
            {
                foreach (var process in Process.GetProcessesByName("OUTLOOK"))
                {
                    process.CloseMainWindow();
                    process.WaitForExit(10000);
                    if (!process.HasExited)
                        process.Kill();
                }
            }
            catch { }
            Log.Information("\tOutlook closed...");
            Log.Information("");
        }
        #endregion Setup Helper Methods

    }
}