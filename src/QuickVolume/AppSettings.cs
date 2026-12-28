using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace QuickVolume
{
    /// <summary>
    /// Simple portable key=value settings file (QuickVolume.ini).
    /// By default it sits beside QuickVolume.exe; if that folder is read-only,
    /// or the installer selected AppData mode, it lives in %AppData%\QuickVolume.
    /// To add a new setting later, add a property like the Skin property below.
    /// </summary>
    internal static class AppSettings
    {
        private const string FileName = "QuickVolume.ini";

        private static readonly Dictionary<string, string> Values =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        private static string _filePath;
        private static bool _exeFolderSettings = true;

        public static string Skin
        {
            get { return Get("Skin", SkinCatalog.DefaultName); }
            set { Set("Skin", value); Save(); }
        }

        public static string TrayIcon
        {
            get { return Get("TrayIcon", TrayIconCatalog.DefaultName); }
            set { Set("TrayIcon", value); Save(); }
        }

        public static bool DarkTheme
        {
            get { return string.Equals(Get("DarkTheme", "False"), "True", StringComparison.OrdinalIgnoreCase); }
            set { Set("DarkTheme", value ? "True" : "False"); Save(); }
        }

        /// <summary>
        /// The user's persistent choice: "Volume", "Battery", or "Both".
        /// Disconnecting a headset never changes this value; disconnect only
        /// temporarily displays the volume icon until the headset returns.
        /// </summary>
        public static string TrayIconMode
        {
            get
            {
                string mode = Get("TrayIconMode", "Volume");
                if (string.Equals(mode, "Battery", StringComparison.OrdinalIgnoreCase)) return "Battery";
                if (string.Equals(mode, "Both", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(mode, "Both at once", StringComparison.OrdinalIgnoreCase)) return "Both";
                return "Volume";
            }
            set { Set("TrayIconMode", value); Save(); }
        }

        public static string BatteryIcon
        {
            get { return Get("BatteryIcon", BatteryIconCatalog.DefaultName); }
            set { Set("BatteryIcon", value); Save(); }
        }

        public static string CombinedIcon
        {
            get { return Get("CombinedIcon", CombinedIconCatalog.DefaultName); }
            set { Set("CombinedIcon", value); Save(); }
        }

        public static void Load()
        {
            Values.Clear();

            string appDirPath = Path.Combine(GetAppDirectory(), FileName);
            string appDataPath = Path.Combine(GetAppDataDirectory(), FileName);

            // The installer can write "SettingsLocation=AppData" into the
            // QuickVolume.ini beside the EXE to select the standard Windows
            // AppData folder. Otherwise settings stay beside the EXE (portable
            // style), falling back to AppData if that folder is read-only.
            bool appDataMode = string.Equals(ReadValue(appDirPath, "SettingsLocation"),
                "AppData", StringComparison.OrdinalIgnoreCase);
            _exeFolderSettings = !appDataMode;
            _filePath = appDataMode || !IsWritable(appDirPath) ? appDataPath : appDirPath;

            if (!File.Exists(_filePath))
            {
                // Create a default settings file on first run so it is easy to find and edit.
                Set("Skin", SkinCatalog.DefaultName);
                Set("TrayIcon", TrayIconCatalog.DefaultName);
                Set("DarkTheme", "False");
                Set("TrayIconMode", "Volume");
                Set("BatteryIcon", BatteryIconCatalog.DefaultName);
                Set("CombinedIcon", CombinedIconCatalog.DefaultName);
                Save();
                return;
            }

            ReadValues(_filePath);
        }

        public static string Get(string key, string fallback)
        {
            string value;
            return Values.TryGetValue(key, out value) && !string.IsNullOrEmpty(value) ? value : fallback;
        }

        public static void Set(string key, string value)
        {
            Values[key] = value;
        }

        public static void Save()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("; QuickVolume settings");
            sb.AppendLine("; Add more settings below, one per line as Key=Value");
            foreach (KeyValuePair<string, string> pair in Values)
            {
                sb.AppendLine(pair.Key + "=" + pair.Value);
            }

            // Never overwrite the installer's SettingsLocation pointer file.
            string[] candidates = _exeFolderSettings
                ? new[] { _filePath, Path.Combine(GetAppDataDirectory(), FileName) }
                : new[] { _filePath };
            foreach (string path in candidates)
            {
                if (string.IsNullOrEmpty(path)) continue;
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
                    _filePath = path;
                    return;
                }
                catch
                {
                    // Try the next location.
                }
            }
        }

        private static string ReadValue(string path, string key)
        {
            try
            {
                if (!File.Exists(path)) return null;
                foreach (string raw in File.ReadAllLines(path, Encoding.UTF8))
                {
                    string line = raw.Trim();
                    int eq = line.IndexOf('=');
                    if (eq > 0 && string.Equals(line.Substring(0, eq).Trim(), key, StringComparison.OrdinalIgnoreCase))
                        return line.Substring(eq + 1).Trim();
                }
            }
            catch
            {
                // Ignore unreadable pointer file.
            }
            return null;
        }

        private static void ReadValues(string path)
        {
            try
            {
                foreach (string raw in File.ReadAllLines(path, Encoding.UTF8))
                {
                    string line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith(";") || line.StartsWith("#") || line.StartsWith("[")) continue;
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    Values[line.Substring(0, eq).Trim()] = line.Substring(eq + 1).Trim();
                }
            }
            catch
            {
                // Corrupt or unreadable settings file: fall back to defaults.
            }
        }

        private static bool IsWritable(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Write, FileShare.ReadWrite))
                        return true;
                }

                string dir = Path.GetDirectoryName(path);
                string probe = Path.Combine(dir, ".QuickVolume-write-test-" + Guid.NewGuid().ToString("N"));
                File.WriteAllText(probe, string.Empty);
                File.Delete(probe);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static string GetAppDirectory()
        {
            return Path.GetDirectoryName(Application.ExecutablePath);
        }

        private static string GetAppDataDirectory()
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "QuickVolume");
        }
    }
}
