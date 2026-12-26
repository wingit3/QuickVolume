using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;
using QuickVolume.Audio;

namespace QuickVolume
{
    internal sealed class TrayAppContext : ApplicationContext
    {
        private readonly NotifyIcon _tray;
        private readonly System.Windows.Forms.Timer _refreshTimer;
        private Icon _appIcon;
        private VolumePopup _popup;
        private SettingsForm _settings;
        private string _lastIconName;
        private int _lastIconVolume = -1;
        private bool _lastIconMuted;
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

            _refreshTimer = new System.Windows.Forms.Timer();
            _refreshTimer.Interval = 800;
            _refreshTimer.Tick += delegate { UpdateTrayText(); };
            _refreshTimer.Start();

            MouseWheelHook.Start();
            MouseWheelHook.WheelScrolled += OnGlobalWheel;

            UpdateTrayText();
        }

        private void OnGlobalWheel(object sender, MouseWheelEventArgs e)
        {
            if (_popup != null && !_popup.IsDisposed && _popup.Visible)
            {
                AudioEndpoint.StepVolume(e.Delta > 0 ? 0.02f : -0.02f);
                _popup.SyncFromAudio();
                UpdateTrayText();
                return;
            }

            if (IsCursorOverNotifyArea())
            {
                AudioEndpoint.StepVolume(e.Delta > 0 ? 0.02f : -0.02f);
                UpdateTrayText();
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
                ShowContextMenu();
            }
            else if (e.Button == MouseButtons.Middle)
            {
                AudioEndpoint.ToggleMute();
                UpdateTrayText();
                if (_popup != null && !_popup.IsDisposed && _popup.Visible) _popup.SyncFromAudio();
            }
        }

        private void ShowPopup()
        {
            if (_popup == null || _popup.IsDisposed)
            {
                _popup = new VolumePopup();
                _popup.OpenMixerRequested += delegate { TryOpenMixer(); };
            }

            _popup.SyncFromAudio();
            _popup.ShowNearCursor();
        }

        private void ShowContextMenu()
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.ShowImageMargin = false;

            ToolStripMenuItem mixer = new ToolStripMenuItem("Open Volume Mixer", null, delegate { TryOpenMixer(); });
            ToolStripMenuItem sound = new ToolStripMenuItem("Sound", null, delegate { TryOpenSound(); });
            ToolStripMenuItem volumeOptions = new ToolStripMenuItem("Volume Control Options", null, delegate { TryOpenVolumeOptions(); });

            ToolStripMenuItem left = new ToolStripMenuItem("Balance: Left (100%)", null, delegate { SetBalanceQuick(-1f); });
            ToolStripMenuItem center = new ToolStripMenuItem("Balance: Center", null, delegate { SetBalanceQuick(0f); });
            ToolStripMenuItem right = new ToolStripMenuItem("Balance: Right (100%)", null, delegate { SetBalanceQuick(1f); });

            ToolStripMenuItem startup = new ToolStripMenuItem("Run at startup");
            startup.Checked = StartupManager.IsEnabled();
            startup.Click += delegate
            {
                bool newValue = !StartupManager.IsEnabled();
                StartupManager.SetEnabled(newValue);
                startup.Checked = newValue;
            };

            ToolStripMenuItem settings = new ToolStripMenuItem("Settings...", null, delegate { ShowSettings(); });
            ToolStripMenuItem about = new ToolStripMenuItem("About QuickVolume", null, delegate { ShowAbout(); });
            ToolStripMenuItem exit = new ToolStripMenuItem("Exit", null, delegate { ExitApp(); });

            menu.Items.Add(mixer);
            menu.Items.Add(sound);
            menu.Items.Add(volumeOptions);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(left);
            menu.Items.Add(center);
            menu.Items.Add(right);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(settings);
            menu.Items.Add(startup);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(about);
            menu.Items.Add(exit);

            // Show the menu at cursor. Using the tray icon's built-in context menu is trickier with custom show,
            // but showing a ContextMenuStrip manually works fine for a simple tray app.
            menu.Show(Cursor.Position);
        }

        private void ShowSettings()
        {
            if (_settings == null || _settings.IsDisposed)
            {
                _settings = new SettingsForm(AppSettings.Skin, AppSettings.TrayIcon, ApplySkin, ApplyTrayIcon);
                _settings.FormClosed += delegate { _settings = null; };
                _settings.Show();
            }
            else
            {
                _settings.SelectSkin(AppSettings.Skin);
                _settings.SelectTrayIcon(AppSettings.TrayIcon);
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

        private void UpdateTrayIcon(int volume, bool mute)
        {
            string name = AppSettings.TrayIcon;
            if (name == _lastIconName && volume == _lastIconVolume && mute == _lastIconMuted)
                return;

            Icon next = IconGenerator.CreateTrayIcon(name, volume, mute);
            _tray.Icon = next;
            if (_appIcon != null && !object.ReferenceEquals(_appIcon, next)) _appIcon.Dispose();
            _appIcon = next;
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
                "QuickVolume 1.0\n\nA simple tray volume control with left/right speaker balance.\n\n" +
                "Tips:\n" +
                "- Left-click the tray icon: open volume/balance panel\n" +
                "- Middle-click the tray icon: mute/unmute\n" +
                "- Double-click the tray icon: open Windows Volume Mixer\n" +
                "- Mouse wheel over the taskbar: change volume\n" +
                "- Right-click: Volume Mixer, Sound, Volume Control Options,\n" +
                "  quick Left/Center/Right balance, Settings (Skins), startup and exit",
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

                string text = mute
                    ? "QuickVolume - Muted (" + vol.ToString() + "%)"
                    : "QuickVolume - " + vol.ToString() + "% - " + balText;

                if (text.Length > 63) text = text.Substring(0, 63);
                _tray.Text = text;
                UpdateTrayIcon(vol, mute);
            }
            catch
            {
                // Audio endpoint can be temporarily unavailable.
            }
        }

        private void ExitApp()
        {
            if (_allowExit) return;
            _allowExit = true;
            _refreshTimer.Stop();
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
