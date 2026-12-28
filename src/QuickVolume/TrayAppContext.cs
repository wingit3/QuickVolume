using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;
using QuickVolume.Audio;

namespace QuickVolume
{
    internal sealed class TrayAppContext : ApplicationContext
    {
        private readonly NotifyIcon _tray;
        private readonly ContextMenuStrip _menu;
        private readonly MenuHeaderItem _menuHeader;
        private readonly System.Windows.Forms.Timer _refreshTimer;
        private readonly System.Windows.Forms.Timer _wheelTimer;
        private int _pendingWheelSteps;
        private Icon _appIcon;
        private VolumePopup _popup;
        private SettingsForm _settings;
        private string _lastIconName;
        private int _lastIconVolume = -1;
        private bool _lastIconMuted;
        private string _lastTrayMode;
        private string _lastBatteryIcon;
        private string _lastCombinedIcon;
        private int? _lastBattery;
        private string _activeTrayMode = "Volume";
        private int? _activeBattery;
        private string _batteryDeviceName;
        private int? _lastKnownBattery;
        private DateTime _lastBatterySeen = DateTime.MinValue;
        private AudioDeviceInfo.DeviceState _device = new AudioDeviceInfo.DeviceState();
        private bool _allowExit;

        public TrayAppContext()
        {
            _appIcon = IconGenerator.CreateAppIcon();
            _tray = new NotifyIcon();
            _tray.Icon = _appIcon;
            _tray.Visible = true;
            _tray.Text = "QuickVolume";
            _tray.MouseUp += TrayOnMouseUp;
            _tray.MouseDoubleClick += TrayOnDoubleClick;

            _menu = BuildMenu(out _menuHeader);
            _tray.ContextMenuStrip = _menu;
            _menu.Opening += delegate { RefreshDeviceInfo(); UpdateTrayText(); };

            _refreshTimer = new System.Windows.Forms.Timer();
            _refreshTimer.Interval = 1000;
            _refreshTimer.Tick += delegate { UpdateTrayText(); };
            _refreshTimer.Start();

            // Apply global wheel steps on the UI thread instead of inside the
            // low-level hook callback (which has a very short timeout).
            _wheelTimer = new System.Windows.Forms.Timer();
            _wheelTimer.Interval = 25;
            _wheelTimer.Tick += delegate { FlushWheelSteps(); };
            _wheelTimer.Start();

            MouseWheelHook.Start();
            MouseWheelHook.WheelScrolled += OnGlobalWheel;
            MouseWheelHook.MouseButtonDown += OnGlobalMouseDown;

            UpdateTrayText();
        }

        private ContextMenuStrip BuildMenu(out MenuHeaderItem header)
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.ShowImageMargin = false;
            menu.AutoClose = true;

            header = new MenuHeaderItem();
            menu.Items.Add(header);
            menu.Items.Add(new ToolStripSeparator());

            menu.Items.Add(new ToolStripMenuItem("Open Volume Mixer", null, delegate { TryOpenMixer(); }));
            menu.Items.Add(new ToolStripMenuItem("Sound", null, delegate { TryOpenSound(); }));
            menu.Items.Add(new ToolStripMenuItem("Volume Control Options", null, delegate { TryOpenVolumeOptions(); }));
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem("Balance: Left (100%)", null, delegate { SetBalanceQuick(-1f); }));
            menu.Items.Add(new ToolStripMenuItem("Balance: Center", null, delegate { SetBalanceQuick(0f); }));
            menu.Items.Add(new ToolStripMenuItem("Balance: Right (100%)", null, delegate { SetBalanceQuick(1f); }));
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem("Settings...", null, delegate { ShowSettings(); }));
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem("About QuickVolume", null, delegate { ShowAbout(); }));
            menu.Items.Add(new ToolStripMenuItem("Exit (QuickVolume v" + GetVersion() + ")", null, delegate { ExitApp(); }));

            DarkTheme.ApplyToMenu(menu);
            return menu;
        }

        private void OnGlobalMouseDown(object sender, GlobalMouseEventArgs e)
        {
            // Make sure the tray menu closes when the user clicks on anything else in Windows.
            if (_menu != null && _menu.Visible && !_menu.Bounds.Contains(e.Point))
                _menu.Close();
        }

        private void OnGlobalWheel(object sender, MouseWheelEventArgs e)
        {
            bool overPopup = _popup != null && !_popup.IsDisposed && _popup.Visible;
            if (!overPopup && !IsCursorOverNotifyArea()) return;

            // Queue only a tiny counter in the hook callback; the UI timer does
            // the COM work. One wheel notch = one 2% step, capped per tick.
            _pendingWheelSteps += e.Delta > 0 ? 1 : -1;
            if (_pendingWheelSteps > 10) _pendingWheelSteps = 10;
            if (_pendingWheelSteps < -10) _pendingWheelSteps = -10;
        }

        private void FlushWheelSteps()
        {
            int steps = _pendingWheelSteps;
            if (steps == 0) return;
            _pendingWheelSteps = 0;
            try
            {
                AudioEndpoint.StepVolume(steps * 0.02f);
                if (_popup != null && !_popup.IsDisposed && _popup.Visible) _popup.SyncFromAudio();
                UpdateTrayText();
            }
            catch
            {
                // Audio endpoint can be temporarily unavailable.
            }
        }

        private static bool IsCursorOverNotifyArea()
        {
            IntPtr taskbar = NativeMethods.FindWindow("Shell_TrayWnd", null);
            if (taskbar == IntPtr.Zero) return false;
            NativeMethods.RECT rect;
            if (!NativeMethods.GetWindowRect(taskbar, out rect)) return false;
            Point p = Cursor.Position;
            return p.X >= rect.Left && p.X <= rect.Right && p.Y >= rect.Top && p.Y <= rect.Bottom;
        }

        private void TrayOnDoubleClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                TryOpenMixer();
            }
        }

        private void TrayOnMouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ShowPopup();
            }
            else if (e.Button == MouseButtons.Right)
            {
                // NotifyIcon shows _tray.ContextMenuStrip automatically;
                // the Opening handler refreshes the device and battery readout.
            }
            else if (e.Button == MouseButtons.Middle)
            {
                AudioEndpoint.ToggleMute();
                UpdateTrayText();
                if (_popup != null && !_popup.IsDisposed && _popup.Visible) _popup.SyncFromAudio();
            }
        }

        private void RefreshDeviceInfo()
        {
            try { _device = AudioDeviceInfo.GetCurrent(true) ?? new AudioDeviceInfo.DeviceState(); }
            catch { _device = new AudioDeviceInfo.DeviceState(); }
            if (_menuHeader != null) _menuHeader.SetInfo(_device.Name, _device.BatteryPercent);
        }

        private void ShowPopup()
        {
            if (_popup == null || _popup.IsDisposed)
            {
                _popup = new VolumePopup();
                _popup.OpenMixerRequested += delegate { TryOpenMixer(); };
            }

            _popup.SyncFromAudio();
            _popup.SetBatteryInfo(_activeBattery);
            _popup.ShowNearCursor();
        }

        private static string GetVersion()
        {
            Version v = Assembly.GetExecutingAssembly().GetName().Version;
            return v == null ? "2.0.0" : v.ToString(3);
        }

        private void ShowSettings()
        {
            if (_settings == null || _settings.IsDisposed)
            {
                _settings = new SettingsForm(AppSettings.Skin, AppSettings.TrayIcon,
                    AppSettings.TrayIconMode, AppSettings.BatteryIcon, AppSettings.CombinedIcon,
                    AppSettings.DarkTheme, ApplySkin, ApplyTrayIcon, ApplyTrayIconMode,
                    ApplyBatteryIcon, ApplyCombinedIcon, ApplyDarkTheme);
                _settings.UpdateBatteryStatus(_activeBattery.HasValue);
                _settings.FormClosed += delegate { _settings = null; };
                _settings.Show();
            }
            else
            {
                _settings.SyncFromSettings(AppSettings.Skin, AppSettings.TrayIcon,
                    AppSettings.TrayIconMode, AppSettings.BatteryIcon, AppSettings.CombinedIcon,
                    AppSettings.DarkTheme);
                _settings.UpdateBatteryStatus(_activeBattery.HasValue);
                if (_settings.WindowState == FormWindowState.Minimized)
                    _settings.WindowState = FormWindowState.Normal;
                _settings.Activate();
            }
        }

        private void ApplyTrayIcon(string name)
        {
            AppSettings.TrayIcon = name;
            _lastIconName = null; // force refresh
            UpdateTrayText();
        }

        private void ApplyTrayIconMode(string mode)
        {
            AppSettings.TrayIconMode = mode;
            _lastTrayMode = null; // force refresh
            try { AudioDeviceInfo.GetCurrent(true); }
            catch { /* keep last known device state */ }
            UpdateTrayText();
        }

        private void ApplyBatteryIcon(string name)
        {
            AppSettings.BatteryIcon = name;
            _lastBatteryIcon = null; // force refresh
            UpdateTrayText();
        }

        private void ApplyCombinedIcon(string name)
        {
            AppSettings.CombinedIcon = name;
            _lastCombinedIcon = null; // force refresh
            UpdateTrayText();
        }

        private void ApplyDarkTheme(bool dark)
        {
            AppSettings.DarkTheme = dark;
            DarkTheme.ApplyToMenu(_menu);
            if (_settings != null && !_settings.IsDisposed) DarkTheme.ApplyToForm(_settings);
        }

        private void SetTrayIcon(Icon next)
        {
            _tray.Icon = next;
            if (_appIcon != null && !object.ReferenceEquals(_appIcon, next)) _appIcon.Dispose();
            _appIcon = next;
        }

        private void UpdateTrayIcon(int volume, bool mute)
        {
            string mode = _activeTrayMode;
            if (mode == "Battery")
            {
                string style = AppSettings.BatteryIcon;
                int? battery = _activeBattery;
                if (mode == _lastTrayMode && style == _lastBatteryIcon && battery == _lastBattery)
                    return;

                SetTrayIcon(IconGenerator.CreateBatteryIcon(style, battery));
                _lastTrayMode = mode;
                _lastBatteryIcon = style;
                _lastBattery = battery;
                return;
            }

            if (mode == "Both")
            {
                string style = AppSettings.CombinedIcon;
                int? battery = _activeBattery;
                if (mode == _lastTrayMode && style == _lastCombinedIcon && battery == _lastBattery &&
                    volume == _lastIconVolume && mute == _lastIconMuted)
                    return;

                SetTrayIcon(IconGenerator.CreateCombinedIcon(style, volume, mute, battery));
                _lastTrayMode = mode;
                _lastCombinedIcon = style;
                _lastBattery = battery;
                _lastIconVolume = volume;
                _lastIconMuted = mute;
                return;
            }

            string name = AppSettings.TrayIcon;
            if (mode == _lastTrayMode && name == _lastIconName &&
                volume == _lastIconVolume && mute == _lastIconMuted)
                return;

            SetTrayIcon(IconGenerator.CreateTrayIcon(name, volume, mute));
            _lastTrayMode = mode;
            _lastIconName = name;
            _lastIconVolume = volume;
            _lastIconMuted = mute;
        }

        private void ApplySkin(VolumeSkin skin)
        {
            AppSettings.Skin = skin.Name;
            if (_popup != null && !_popup.IsDisposed) _popup.ApplySkin(skin);
        }

        private void SetBalanceQuick(float balance)
        {
            try
            {
                AudioEndpoint.SetBalance(balance);
                UpdateTrayText();
                if (_popup != null && !_popup.IsDisposed && _popup.Visible) _popup.SyncFromAudio();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not set balance:\n" + ex.Message, "QuickVolume",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowAbout()
        {
            MessageBox.Show(
                "QuickVolume " + GetVersion() + "\n\n" +
                "A simple tray volume control with left/right speaker balance and active device battery readout.\n\n" +
                "Tips:\n" +
                "- Left-click the tray icon: open volume/balance panel\n" +
                "- Middle-click the tray icon: mute/unmute\n" +
                "- Double-click the tray icon: open Windows Volume Mixer\n" +
                "- Mouse wheel over the taskbar: change volume\n" +
                "- Right-click: active device + battery readout, Volume Mixer, Sound,\n" +
                "  Volume Control Options, quick L/C/R balance, Settings and exit",
                "About QuickVolume",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void TryOpenMixer()
        {
            LaunchWindowsTool("sndvol.exe", null, "Volume Mixer");
        }

        private void TryOpenVolumeOptions()
        {
            // sndvol.exe -p opens Windows' "Volume Control Options" dialog.
            LaunchWindowsTool("sndvol.exe", "-p", "Volume Control Options");
        }

        private void TryOpenSound()
        {
            // mmsys.cpl opens the classic Windows "Sound" control panel.
            LaunchWindowsTool("mmsys.cpl", null, "Sound");
        }

        private static void LaunchWindowsTool(string file, string arguments, string caption)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = file,
                    Arguments = arguments,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open " + caption + ":\n" + ex.Message, "QuickVolume",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateTrayText()
        {
            try
            {
                int vol = (int)Math.Round(AudioEndpoint.GetMasterVolume() * 100);
                bool mute = AudioEndpoint.GetMute();
                float bal = AudioEndpoint.GetBalance();
                string balText;
                if (bal <= -0.05f) balText = "L " + ((int)Math.Round(Math.Abs(bal) * 100)).ToString() + "%";
                else if (bal >= 0.05f) balText = "R " + ((int)Math.Round(bal * 100)).ToString() + "%";
                else balText = "Center";

                _device = AudioDeviceInfo.GetCurrent() ?? new AudioDeviceInfo.DeviceState();
                _activeBattery = ResolveBattery();

                // The chosen mode is stored in QuickVolume.ini and never overwritten.
                // When the headset is disconnected we only display the volume icon;
                // as soon as a battery device is active again, the chosen mode returns.
                string preferredMode = AppSettings.TrayIconMode;
                _activeTrayMode = preferredMode != "Volume" && _activeBattery.HasValue
                    ? preferredMode : "Volume";

                if (_settings != null && !_settings.IsDisposed)
                    _settings.UpdateBatteryStatus(_activeBattery.HasValue);
                if (_popup != null && !_popup.IsDisposed && _popup.Visible)
                    _popup.SetBatteryInfo(_activeBattery);

                // Two-line hover tooltip (Windows limits NotifyIcon.Text to 63 chars).
                string line1 = mute ? "QuickVolume - Muted (" + vol + "%)"
                                    : "QuickVolume - " + vol + "% - " + balText;
                string line2 = string.IsNullOrEmpty(_device.Name) ? "No active output device" : _device.Name;
                if (_activeBattery.HasValue)
                    line2 += " - " + _activeBattery.Value + "%";

                int maxSecond = 63 - line1.Length - 1; // -1 for the newline
                if (maxSecond > 0 && line2.Length > maxSecond)
                    line2 = line2.Substring(0, maxSecond);

                string text = line1 + "\n" + line2;
                if (text.Length > 63) text = text.Substring(0, 63);
                _tray.Text = text;

                UpdateTrayIcon(vol, mute);
            }
            catch
            {
                // Audio endpoint can be temporarily unavailable.
            }
        }

        /// <summary>
        /// Returns the battery level to draw, or null when no battery device is
        /// active. A brief 15-second grace period for the same named device avoids
        /// icon flicker if Windows momentarily omits the battery property.
        /// </summary>
        private int? ResolveBattery()
        {
            if (_device.BatteryPercent.HasValue)
            {
                _batteryDeviceName = _device.Name;
                _lastKnownBattery = _device.BatteryPercent;
                _lastBatterySeen = DateTime.UtcNow;
                return _device.BatteryPercent;
            }

            if (_batteryDeviceName != null && _lastKnownBattery.HasValue &&
                string.Equals(_device.Name, _batteryDeviceName, StringComparison.OrdinalIgnoreCase) &&
                DateTime.UtcNow - _lastBatterySeen < TimeSpan.FromSeconds(15))
                return _lastKnownBattery;

            _batteryDeviceName = null;
            _lastKnownBattery = null;
            return null;
        }

        private void ExitApp()
        {
            if (_allowExit) return;
            _allowExit = true;
            _refreshTimer.Stop();
            _wheelTimer.Stop();
            MouseWheelHook.Stop();
            _tray.Visible = false;
            _tray.Dispose();
            _appIcon.Dispose();
            if (_popup != null && !_popup.IsDisposed) _popup.Close();
            if (_settings != null && !_settings.IsDisposed) _settings.Close();
            Application.Exit();
        }

        protected override void ExitThreadCore()
        {
            if (!_allowExit) ExitApp();
            base.ExitThreadCore();
        }
    }

    internal static class StartupManager
    {
        private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string ValueName = "QuickVolume";

        public static bool IsEnabled()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKey, false))
                {
                    string val = key == null ? null : key.GetValue(ValueName) as string;
                    return !string.IsNullOrEmpty(val);
                }
            }
            catch { return false; }
        }

        public static void SetEnabled(bool enabled)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKey, true))
                {
                    if (key == null) return;
                    if (enabled)
                    {
                        string exe = Application.ExecutablePath;
                        key.SetValue(ValueName, "\"" + exe + "\"");
                    }
                    else
                    {
                        key.DeleteValue(ValueName, false);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update startup setting:\n" + ex.Message, "QuickVolume",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    internal static class NativeMethods
    {
        [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true, CharSet = System.Runtime.InteropServices.CharSet.Auto)]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        public struct RECT { public int Left; public int Top; public int Right; public int Bottom; }
    }
}
