using IniParser;
using IniParser.Model;
using System.IO;
using System.Windows;

namespace pxdArchiverCE
{
    internal static class Settings
    {
        // PATHS
        internal static string PATH_APPDATA = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "pxdArchiverCE");
        internal static Guid SESSION_GUID = Guid.NewGuid();
        internal static string PATH_APPDATA_SESSION = Path.Combine(PATH_APPDATA, "Sessions", SESSION_GUID.ToString());
        internal static string PATH_APPDATA_SESSION_CONTENTS = Path.Combine(PATH_APPDATA_SESSION, "Contents");
        internal static string PATH_APPDATA_ICONS = Path.Combine(PATH_APPDATA, "Icons");
        internal static string PATH_APPDATA_SETTINGS = Path.Combine(PATH_APPDATA, "Settings.ini");


        // SETTINGS
        internal static int IniVersion = 3;
        internal static bool CopyParToTempLocation = false;
        internal static bool LegacyMode = false;
        internal static bool AlternativeFileSorting = false;
        internal static bool HandleNestedPar = false;
        internal static SizeDisplayUnit SizeDisplayUnit = SizeDisplayUnit.AUTO;
        internal static int WindowHeight = 800;
        internal static int WindowWidth = 1400;


        /// <summary>
        /// Initialize application data directories and settings.
        /// </summary>
        internal static void Init()
        {
            Directory.CreateDirectory(PATH_APPDATA);
            Directory.CreateDirectory(PATH_APPDATA_SESSION);
            Directory.CreateDirectory(PATH_APPDATA_SESSION_CONTENTS);
            Directory.CreateDirectory(PATH_APPDATA_ICONS);


            if (!File.Exists(PATH_APPDATA_SETTINGS))
            {
                CreateSettingsFile();
            }

            try
            {
                ReadSettings();
            }
            // Settings are invalid/broken. Regenerate file and try again.
            catch (Exception ex)
            {
                CreateSettingsFile();
                ReadSettings();
            }
        }


        /// <summary>
        /// Remove temporary files and folders.
        /// </summary>
        internal static void Cleanup()
        {
            Directory.Delete(PATH_APPDATA_SESSION, true);
        }


        /// <summary>
        /// Read the settings file.
        /// </summary>
        internal static void ReadSettings()
        {
            FileIniDataParser iniParser = new FileIniDataParser();
            IniData settings = iniParser.ReadFile(PATH_APPDATA_SETTINGS);

            int fileIniVersion = int.Parse(settings["GENERAL"]["IniVersion"]);
            CopyParToTempLocation = bool.Parse(settings["PARC"]["CopyParToTempLocation"]);
            LegacyMode = bool.Parse(settings["PARC"]["LegacyMode"]);
            HandleNestedPar = bool.Parse(settings["PARC"]["HandleNestedPar"]);
            SizeDisplayUnit = (SizeDisplayUnit)int.Parse(settings["GUI"]["SizeDisplayUnit"]);

            // Read options added on version 2
            if (fileIniVersion >= 2)
            {
                AlternativeFileSorting = bool.Parse(settings["PARC"]["AlternativeFileSorting"]);
            }
            // Read options added on version 3
            if (fileIniVersion >= 3)
            {
                WindowHeight = int.TryParse(settings["GUI"]["WindowHeight"], out int height) && height > 0 ? height : 800;
                WindowWidth = int.TryParse(settings["GUI"]["WindowWidth"], out int width) && width > 0 ? width : 1400;
            }

            // Update to latest template
            if (fileIniVersion < IniVersion)
            {
                CreateSettingsFile();
                SaveSettings();
            }
        }


        /// <summary>
        /// Update the settings file.
        /// </summary>
        internal static void SaveSettings()
        {
            try
            {
                FileIniDataParser iniParser = new FileIniDataParser();
                IniData settings = iniParser.ReadFile(PATH_APPDATA_SETTINGS);
                settings["PARC"]["CopyParToTempLocation"] = CopyParToTempLocation.ToString().ToLower();
                settings["PARC"]["LegacyMode"] = LegacyMode.ToString().ToLower();
                settings["PARC"]["AlternativeFileSorting"] = AlternativeFileSorting.ToString().ToLower();
                settings["PARC"]["HandleNestedPar"] = HandleNestedPar.ToString().ToLower();
                settings["GUI"]["SizeDisplayUnit"] = Convert.ToInt32(SizeDisplayUnit).ToString();
                settings["GUI"]["WindowHeight"] = Convert.ToInt32(WindowHeight).ToString();
                settings["GUI"]["WindowWidth"] = Convert.ToInt32(WindowWidth).ToString();
                iniParser.WriteFile(PATH_APPDATA_SETTINGS, settings);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not save settings.\n\nException:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        /// <summary>
        /// Create the settings file from the stored template.
        /// </summary>
        internal static void CreateSettingsFile()
        {
            try
            {
                if (File.Exists(PATH_APPDATA_SETTINGS)) File.Delete(PATH_APPDATA_SETTINGS);
                var stream = Util.GetEmbeddedFile("SettingsTemplate.ini");
                File.WriteAllBytes(PATH_APPDATA_SETTINGS, stream.ToArray());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not create settings file.\n\nException:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }



    /// <summary>
    /// Unit used to represent file sizes in the GUI.
    /// </summary>
    enum SizeDisplayUnit
    {
        AUTO,
        BYTES,
    }
}
