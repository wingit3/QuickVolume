using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuickVolume
{
    internal sealed class SettingsForm : Form
    {
        private readonly Action<VolumeSkin> _applySkin;
        private readonly Action<string> _applyTrayIcon;
        private readonly Action<string> _applyMode;
        private readonly Action<string> _applyBatteryIcon;
        private readonly Action<string> _applyCombinedIcon;
        private readonly Action<bool> _applyDarkTheme;
        private readonly ComboBox _skinCombo;
        private readonly ComboBox _trayIconCombo;
        private readonly ComboBox _batteryIconCombo;
        private readonly ComboBox _combinedIconCombo;
        private readonly Label _iconLabel;
        private readonly Label _batteryLabel;
        private readonly Label _combinedLabel;
        private readonly Label _hint;
        private readonly CheckBox _volumeCheck;
        private readonly CheckBox _batteryCheck;
        private readonly CheckBox _bothCheck;
        private readonly CheckBox _startupCheck;
        private readonly CheckBox _darkCheck;
        private bool _syncing;
        private bool _batteryAvailable;

        public SettingsForm(string currentSkin, string currentTrayIcon, string currentMode,
                            string currentBatteryIcon, string currentCombinedIcon, bool darkTheme,
                            Action<VolumeSkin> applySkin, Action<string> applyTrayIcon,
                            Action<string> applyMode, Action<string> applyBatteryIcon,
                            Action<string> applyCombinedIcon, Action<bool> applyDarkTheme)
        {
            _applySkin = applySkin;
            _applyTrayIcon = applyTrayIcon;
            _applyMode = applyMode;
            _applyBatteryIcon = applyBatteryIcon;
            _applyCombinedIcon = applyCombinedIcon;
            _applyDarkTheme = applyDarkTheme;

            Text = "QuickVolume Settings";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(420, 324);

            Label skinLabel = MakeLabel("Skin:", 14, 20);
            _skinCombo = MakeCombo(190, 16, 218);
            foreach (VolumeSkin skin in SkinCatalog.All) _skinCombo.Items.Add(skin.Name);
            _skinCombo.SelectedIndexChanged += SkinComboChanged;

            _volumeCheck = MakeIconCheck(14, 53);
            _volumeCheck.CheckedChanged += VolumeCheckChanged;
            _iconLabel = MakeLabel("Volume tray icon:", 36, 56);
            _trayIconCombo = MakeCombo(190, 52, 218);
            foreach (TrayIconInfo info in TrayIconCatalog.All) _trayIconCombo.Items.Add(info.Name);
            _trayIconCombo.SelectedIndexChanged += TrayIconComboChanged;

            _batteryCheck = MakeIconCheck(14, 92);
            _batteryCheck.CheckedChanged += BatteryCheckChanged;
            _batteryLabel = MakeLabel("Battery icon:", 36, 95);
            _batteryIconCombo = MakeCombo(190, 91, 218);
            foreach (string name in BatteryIconCatalog.Names) _batteryIconCombo.Items.Add(name);
            _batteryIconCombo.SelectedIndexChanged += BatteryIconComboChanged;

            _bothCheck = MakeIconCheck(14, 131);
            _bothCheck.CheckedChanged += BothCheckChanged;
            _combinedLabel = MakeLabel("Combined icon:", 36, 134);
            _combinedIconCombo = MakeCombo(190, 130, 218);
            foreach (string name in CombinedIconCatalog.Names) _combinedIconCombo.Items.Add(name);
            _combinedIconCombo.SelectedIndexChanged += CombinedIconComboChanged;

            _startupCheck = new CheckBox();
            _startupCheck.AutoSize = true;
            _startupCheck.Text = "Run at startup";
            _startupCheck.Location = new Point(14, 173);
            _startupCheck.CheckedChanged += StartupCheckChanged;

            _darkCheck = new CheckBox();
            _darkCheck.AutoSize = true;
            _darkCheck.Text = "Dark theme (Windows 11 style menu)";
            _darkCheck.Location = new Point(14, 203);
            _darkCheck.CheckedChanged += DarkCheckChanged;

            _hint = MakeLabel(DefaultHint, 14, 233);
            _hint.Tag = "Hint";

            Button close = new Button();
            close.Text = "Close";
            close.DialogResult = DialogResult.Cancel;
            close.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            close.Size = new Size(80, 28);
            close.Location = new Point(ClientSize.Width - close.Width - 12, ClientSize.Height - close.Height - 12);
            close.Click += delegate { Close(); };

            Controls.Add(skinLabel);
            Controls.Add(_skinCombo);
            Controls.Add(_volumeCheck);
            Controls.Add(_iconLabel);
            Controls.Add(_trayIconCombo);
            Controls.Add(_batteryCheck);
            Controls.Add(_batteryLabel);
            Controls.Add(_batteryIconCombo);
            Controls.Add(_bothCheck);
            Controls.Add(_combinedLabel);
            Controls.Add(_combinedIconCombo);
            Controls.Add(_startupCheck);
            Controls.Add(_darkCheck);
            Controls.Add(_hint);
            Controls.Add(close);

            AcceptButton = close;
            CancelButton = close;

            SyncFromSettings(currentSkin, currentTrayIcon, currentMode,
                currentBatteryIcon, currentCombinedIcon, darkTheme);
        }

        private const string DefaultHint = "Changes apply immediately (tick a box to switch).";

        public void SyncFromSettings(string skin, string trayIcon, string mode,
                                     string batteryIcon, string combinedIcon, bool darkTheme)
        {
            _syncing = true;
            try
            {
                SelectCombo(_skinCombo, skin);
                SelectCombo(_trayIconCombo, trayIcon);
                SelectCombo(_batteryIconCombo, batteryIcon);
                SelectCombo(_combinedIconCombo, combinedIcon);
                _startupCheck.Checked = StartupManager.IsEnabled();
                _darkCheck.Checked = darkTheme;
                SetModeChecks(NormalizeMode(mode));
            }
            finally
            {
                _syncing = false;
            }

            DarkTheme.ApplyToForm(this);
            UpdateModeHints(NormalizeMode(mode));
        }

        /// <summary>Shows whether the preferred headset mode can currently be displayed.</summary>
        public void UpdateBatteryStatus(bool batteryAvailable)
        {
            _batteryAvailable = batteryAvailable;
            if (_hint == null || _hint.IsDisposed) return;
            string mode = CurrentMode();
            string text = DefaultHint;
            if (mode == "Battery" && !batteryAvailable)
                text = "Battery icon returns automatically when your headset connects.";
            else if (mode == "Both" && !batteryAvailable)
                text = "Battery half returns automatically when your headset connects.";
            if (_hint.Text != text) _hint.Text = text;
        }

        private static string NormalizeMode(string mode)
        {
            if (string.Equals(mode, "Battery", StringComparison.OrdinalIgnoreCase)) return "Battery";
            if (string.Equals(mode, "Both", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(mode, "Both at once", StringComparison.OrdinalIgnoreCase)) return "Both";
            return "Volume";
        }

        private string CurrentMode()
        {
            if (_volumeCheck.Checked) return "Volume";
            if (_batteryCheck.Checked) return "Battery";
            if (_bothCheck.Checked) return "Both";
            return "Volume";
        }

        private void SetModeChecks(string mode)
        {
            _syncing = true;
            try
            {
                _volumeCheck.Checked = mode == "Volume";
                _batteryCheck.Checked = mode == "Battery";
                _bothCheck.Checked = mode == "Both";
            }
            finally
            {
                _syncing = false;
            }
        }

        /// <summary>
        /// Clearly marks the icon lists that are not currently in use, while keeping
        /// both lists readable in dark theme (disabled Win32 combo text is too dim).
        /// </summary>
        private void UpdateModeHints(string mode)
        {
            _iconLabel.Text = mode == "Volume" ? "Volume tray icon:" : "Volume tray icon (inactive):";
            _batteryLabel.Text = mode == "Battery" ? "Battery icon:" : "Battery icon (inactive):";
            _combinedLabel.Text = mode == "Both" ? "Combined icon:" : "Combined icon (inactive):";

            bool dark = DarkTheme.Enabled;
            Color activeBack = dark ? Color.FromArgb(58, 58, 58) : SystemColors.Window;
            Color inactiveBack = dark ? Color.FromArgb(40, 40, 40) : SystemColors.Control;
            Color activeFore = dark ? DarkTheme.Text : SystemColors.WindowText;
            Color inactiveFore = dark ? DarkTheme.InactiveText : Color.FromArgb(115, 115, 115);
            Color inactiveLabel = dark ? DarkTheme.InactiveText : Color.FromArgb(115, 115, 115);
            Color activeLabel = dark ? DarkTheme.Text : SystemColors.ControlText;

            ApplyComboState(_trayIconCombo, mode == "Volume", activeBack, inactiveBack, activeFore, inactiveFore);
            ApplyComboState(_batteryIconCombo, mode == "Battery", activeBack, inactiveBack, activeFore, inactiveFore);
            ApplyComboState(_combinedIconCombo, mode == "Both", activeBack, inactiveBack, activeFore, inactiveFore);

            _iconLabel.ForeColor = mode == "Volume" ? activeLabel : inactiveLabel;
            _batteryLabel.ForeColor = mode == "Battery" ? activeLabel : inactiveLabel;
            _combinedLabel.ForeColor = mode == "Both" ? activeLabel : inactiveLabel;
            UpdateBatteryStatus(_batteryAvailable);
        }

        private static void ApplyComboState(ComboBox combo, bool active,
            Color activeBack, Color inactiveBack, Color activeFore, Color inactiveFore)
        {
            combo.BackColor = active ? activeBack : inactiveBack;
            combo.ForeColor = active ? activeFore : inactiveFore;
            combo.Invalidate();
        }

        private static Label MakeLabel(string text, int x, int y)
        {
            Label label = new Label();
            label.AutoSize = true;
            label.Text = text;
            label.Location = new Point(x, y);
            return label;
        }

        private static ComboBox MakeCombo(int x, int y, int width)
        {
            ComboBox combo = new ComboBox();
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Location = new Point(x, y);
            combo.Width = width;
            return combo;
        }

        private static CheckBox MakeIconCheck(int x, int y)
        {
            CheckBox check = new CheckBox();
            check.AutoSize = false;
            check.Size = new Size(16, 16);
            check.Location = new Point(x, y);
            return check;
        }

        private static void SelectCombo(ComboBox combo, string name)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (string.Equals((string)combo.Items[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
            if (combo.Items.Count > 0) combo.SelectedIndex = 0;
        }

        private void SkinComboChanged(object sender, EventArgs e)
        {
            if (_syncing) return;
            string name = _skinCombo.SelectedItem as string;
            if (!string.IsNullOrEmpty(name) && _applySkin != null) _applySkin(SkinCatalog.Get(name));
        }

        private void VolumeCheckChanged(object sender, EventArgs e)
        {
            if (_syncing) return;
            SetMode("Volume");
        }

        private void BatteryCheckChanged(object sender, EventArgs e)
        {
            if (_syncing) return;
            SetMode("Battery");
        }

        private void BothCheckChanged(object sender, EventArgs e)
        {
            if (_syncing) return;
            SetMode("Both");
        }

        private void TrayIconComboChanged(object sender, EventArgs e)
        {
            if (_syncing) return;
            string name = _trayIconCombo.SelectedItem as string;
            if (string.IsNullOrEmpty(name)) return;
            if (CurrentMode() != "Volume") SetMode("Volume");
            if (_applyTrayIcon != null) _applyTrayIcon(name);
        }

        private void BatteryIconComboChanged(object sender, EventArgs e)
        {
            if (_syncing) return;
            string name = _batteryIconCombo.SelectedItem as string;
            if (string.IsNullOrEmpty(name)) return;
            if (CurrentMode() != "Battery") SetMode("Battery");
            if (_applyBatteryIcon != null) _applyBatteryIcon(name);
        }

        private void CombinedIconComboChanged(object sender, EventArgs e)
        {
            if (_syncing) return;
            string name = _combinedIconCombo.SelectedItem as string;
            if (string.IsNullOrEmpty(name)) return;
            if (CurrentMode() != "Both") SetMode("Both");
            if (_applyCombinedIcon != null) _applyCombinedIcon(name);
        }

        private void SetMode(string mode)
        {
            SetModeChecks(mode);
            UpdateModeHints(mode);
            if (_applyMode != null) _applyMode(mode);
        }

        private void StartupCheckChanged(object sender, EventArgs e)
        {
            if (_syncing) return;
            StartupManager.SetEnabled(_startupCheck.Checked);
        }

        private void DarkCheckChanged(object sender, EventArgs e)
        {
            if (_syncing) return;
            DarkTheme.ApplyToForm(this);
            UpdateModeHints(CurrentMode());
            if (_applyDarkTheme != null) _applyDarkTheme(_darkCheck.Checked);
        }
    }
}
