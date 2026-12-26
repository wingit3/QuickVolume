using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuickVolume
{
    internal sealed class SettingsForm : Form
    {
        private readonly Action<VolumeSkin> _applySkin;
        private readonly Action<string> _applyTrayIcon;
        private readonly ComboBox _skinCombo;
        private readonly ComboBox _trayIconCombo;
        private bool _syncing;

        public SettingsForm(string currentSkin, string currentTrayIcon,
                            Action<VolumeSkin> applySkin, Action<string> applyTrayIcon)
        {
            _applySkin = applySkin;
            _applyTrayIcon = applyTrayIcon;

            Text = "QuickVolume Settings";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(340, 164);

            Label skinLabel = new Label();
            skinLabel.AutoSize = true;
            skinLabel.Text = "Skin:";
            skinLabel.Location = new Point(14, 20);

            _skinCombo = new ComboBox();
            _skinCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            _skinCombo.Location = new Point(86, 16);
            _skinCombo.Width = 234;
            foreach (VolumeSkin skin in SkinCatalog.All)
            {
                _skinCombo.Items.Add(skin.Name);
            }
            _skinCombo.SelectedIndexChanged += SkinComboChanged;

            Label iconLabel = new Label();
            iconLabel.AutoSize = true;
            iconLabel.Text = "Tray icon:";
            iconLabel.Location = new Point(14, 56);

            _trayIconCombo = new ComboBox();
            _trayIconCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            _trayIconCombo.Location = new Point(86, 52);
            _trayIconCombo.Width = 234;
            foreach (TrayIconInfo info in TrayIconCatalog.All)
            {
                _trayIconCombo.Items.Add(info.Name);
            }
            _trayIconCombo.SelectedIndexChanged += TrayIconComboChanged;

            Label hint = new Label();
            hint.AutoSize = true;
            hint.ForeColor = SystemColors.GrayText;
            hint.Text = "Changes apply immediately.";
            hint.Location = new Point(86, 84);

            Button close = new Button();
            close.Text = "Close";
            close.DialogResult = DialogResult.Cancel;
            close.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            close.Size = new Size(80, 28);
            close.Location = new Point(ClientSize.Width - close.Width - 12, ClientSize.Height - close.Height - 12);
            close.Click += delegate { Close(); };

            Controls.Add(skinLabel);
            Controls.Add(_skinCombo);
            Controls.Add(iconLabel);
            Controls.Add(_trayIconCombo);
            Controls.Add(hint);
            Controls.Add(close);

            AcceptButton = close;
            CancelButton = close;

            SelectSkin(currentSkin);
            SelectTrayIcon(currentTrayIcon);
        }

        public void SelectSkin(string name)
        {
            _syncing = true;
            try
            {
                for (int i = 0; i < _skinCombo.Items.Count; i++)
                {
                    if (string.Equals((string)_skinCombo.Items[i], name, StringComparison.OrdinalIgnoreCase))
                    {
                        _skinCombo.SelectedIndex = i;
                        return;
                    }
                }

                if (_skinCombo.Items.Count > 0) _skinCombo.SelectedIndex = 0;
            }
            finally
            {
                _syncing = false;
            }
        }

        public void SelectTrayIcon(string name)
        {
            _syncing = true;
            try
            {
                for (int i = 0; i < _trayIconCombo.Items.Count; i++)
                {
                    if (string.Equals((string)_trayIconCombo.Items[i], name, StringComparison.OrdinalIgnoreCase))
                    {
                        _trayIconCombo.SelectedIndex = i;
                        return;
                    }
                }

                if (_trayIconCombo.Items.Count > 0) _trayIconCombo.SelectedIndex = 0;
            }
            finally
            {
                _syncing = false;
            }
        }

        private void SkinComboChanged(object sender, EventArgs e)
        {
            if (_syncing) return;

            string name = _skinCombo.SelectedItem as string;
            if (string.IsNullOrEmpty(name)) return;

            VolumeSkin skin = SkinCatalog.Get(name);
            Action<VolumeSkin> apply = _applySkin;
            if (apply != null) apply(skin);
        }

        private void TrayIconComboChanged(object sender, EventArgs e)
        {
            if (_syncing) return;

            string name = _trayIconCombo.SelectedItem as string;
            if (string.IsNullOrEmpty(name)) return;

            Action<string> apply = _applyTrayIcon;
            if (apply != null) apply(name);
        }
    }
}
