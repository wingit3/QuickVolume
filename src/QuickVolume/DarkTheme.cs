using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuickVolume
{
    /// <summary>
    /// Windows 11 style dark palette for the tray menu and Settings window.
    /// Light mode keeps the standard Windows system rendering.
    /// </summary>
    internal static class DarkTheme
    {
        private static readonly ToolStripProfessionalRenderer SystemRenderer =
            new ToolStripProfessionalRenderer();

        public static readonly Color Surface = Color.FromArgb(43, 43, 43);     // #2B2B2B
        public static readonly Color FormSurface = Color.FromArgb(32, 32, 32); // #202020
        public static readonly Color Hover = Color.FromArgb(58, 58, 58);       // #3A3A3A
        public static readonly Color Pressed = Color.FromArgb(69, 69, 69);     // #454545
        public static readonly Color Border = Color.FromArgb(63, 63, 63);      // #3F3F3F
        public static readonly Color Text = Color.FromArgb(243, 243, 243);     // #F3F3F3
        public static readonly Color MutedText = Color.FromArgb(150, 150, 150);// #969696
        public static readonly Color InactiveText = Color.FromArgb(150, 150, 150); // clearly dim, still readable
        public static readonly Color ControlBack = Color.FromArgb(48, 48, 48); // #303030

        public static bool Enabled
        {
            get { return AppSettings.DarkTheme; }
        }

        public static void ApplyToMenu(ContextMenuStrip menu)
        {
            if (Enabled)
            {
                menu.Renderer = new DarkMenuRenderer();
                menu.BackColor = Surface;
                menu.ForeColor = Text;
                ApplyColors(menu.Items);
            }
            else
            {
                menu.Renderer = SystemRenderer;
                menu.BackColor = SystemColors.Control;
                menu.ForeColor = SystemColors.ControlText;
                ApplySystemColors(menu.Items);
            }
        }

        private static void ApplyColors(ToolStripItemCollection items)
        {
            foreach (ToolStripItem item in items)
            {
                item.ForeColor = item.Enabled ? Text : MutedText;
                ToolStripMenuItem sub = item as ToolStripMenuItem;
                if (sub != null && sub.DropDownItems.Count > 0)
                    ApplyColors(sub.DropDownItems);
                MenuHeaderItem header = item as MenuHeaderItem;
                if (header != null) header.ApplyTheme(true);
            }
        }

        private static void ApplySystemColors(ToolStripItemCollection items)
        {
            foreach (ToolStripItem item in items)
            {
                item.ForeColor = SystemColors.ControlText;
                ToolStripMenuItem sub = item as ToolStripMenuItem;
                if (sub != null && sub.DropDownItems.Count > 0)
                    ApplySystemColors(sub.DropDownItems);
                MenuHeaderItem header = item as MenuHeaderItem;
                if (header != null) header.ApplyTheme(false);
            }
        }

        public static void ApplyToForm(Form form)
        {
            if (form == null || form.IsDisposed) return;
            bool dark = Enabled;
            form.BackColor = dark ? FormSurface : SystemColors.Control;
            form.ForeColor = dark ? Text : SystemColors.ControlText;
            ApplyToControls(form.Controls, dark);
            form.Invalidate();
        }

        private static void ApplyToControls(Control.ControlCollection controls, bool dark)
        {
            foreach (Control c in controls)
            {
                Color back = dark ? FormSurface : SystemColors.Control;
                Color fore = dark ? Text : SystemColors.ControlText;

                if (c is Label)
                {
                    c.BackColor = back;
                    Label label = (Label)c;
                    if (label.Tag as string == "Hint")
                        label.ForeColor = dark ? MutedText : SystemColors.GrayText;
                    else
                        label.ForeColor = fore;
                }
                else if (c is CheckBox)
                {
                    c.BackColor = back;
                    c.ForeColor = fore;
                    ((CheckBox)c).FlatStyle = dark ? FlatStyle.Flat : FlatStyle.Standard;
                    if (dark) ((CheckBox)c).FlatAppearance.BorderColor = Border;
                }
                else if (c is Button)
                {
                    Button button = (Button)c;
                    button.BackColor = dark ? ControlBack : SystemColors.Control;
                    button.ForeColor = fore;
                    button.FlatStyle = dark ? FlatStyle.Flat : FlatStyle.Standard;
                    if (dark) button.FlatAppearance.BorderColor = Border;
                }
                else if (c is ComboBox)
                {
                    StyleComboBox((ComboBox)c, dark);
                }

                if (c.Controls.Count > 0) ApplyToControls(c.Controls, dark);
            }
        }

        public static void StyleComboBox(ComboBox combo, bool dark)
        {
            combo.BackColor = dark ? ControlBack : SystemColors.Window;
            combo.ForeColor = dark ? Text : SystemColors.WindowText;
            combo.FlatStyle = dark ? FlatStyle.Flat : FlatStyle.Standard;
            combo.DrawMode = dark ? DrawMode.OwnerDrawFixed : DrawMode.Normal;
            if (dark)
            {
                combo.ItemHeight = 20;
                if (combo.Tag as string != "DarkComboStyled")
                {
                    combo.Tag = "DarkComboStyled";
                    combo.DrawItem += delegate(object sender, DrawItemEventArgs e)
                    {
                        if (e.Index < 0) return;
                        bool selected = (e.State & DrawItemState.Selected) != 0;
                        using (Brush br = new SolidBrush(selected ? Hover : combo.BackColor))
                            e.Graphics.FillRectangle(br, e.Bounds);
                        TextRenderer.DrawText(e.Graphics, combo.Items[e.Index].ToString(),
                            combo.Font, e.Bounds, combo.ForeColor,
                            TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                    };
                }
            }
        }

        private sealed class DarkColorTable : ProfessionalColorTable
        {
            public override Color ToolStripDropDownBackground { get { return Surface; } }
            public override Color MenuBorder { get { return Border; } }
            public override Color MenuItemBorder { get { return Border; } }
            public override Color MenuItemSelected { get { return Hover; } }
            public override Color MenuItemPressedGradientBegin { get { return Pressed; } }
            public override Color MenuItemPressedGradientMiddle { get { return Pressed; } }
            public override Color MenuItemPressedGradientEnd { get { return Pressed; } }
            public override Color MenuItemSelectedGradientBegin { get { return Hover; } }
            public override Color MenuItemSelectedGradientEnd { get { return Hover; } }
            public override Color ImageMarginGradientBegin { get { return Surface; } }
            public override Color ImageMarginGradientMiddle { get { return Surface; } }
            public override Color ImageMarginGradientEnd { get { return Surface; } }
            public override Color ImageMarginRevealedGradientBegin { get { return Surface; } }
            public override Color ImageMarginRevealedGradientMiddle { get { return Surface; } }
            public override Color ImageMarginRevealedGradientEnd { get { return Surface; } }
            public override Color SeparatorDark { get { return Border; } }
            public override Color SeparatorLight { get { return Border; } }
        }

        private sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
        {
            public DarkMenuRenderer() : base(new DarkColorTable()) { }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                e.TextColor = e.Item.Enabled ? Text : MutedText;
                base.OnRenderItemText(e);
            }
        }
    }

    /// <summary>
    /// Non-clickable two-line header at the top of the right-click menu:
    /// active output device name and its battery level.
    /// </summary>
    internal sealed class MenuHeaderItem : ToolStripControlHost
    {
        private readonly Panel _panel;
        private readonly Label _deviceLabel;
        private readonly Label _batteryLabel;
        private readonly Label _rule;
        private int? _battery;

        public MenuHeaderItem() : base(new HeaderContent().Panel)
        {
            HeaderContent content = (HeaderContent)Control.Tag;
            _panel = content.Panel;
            _deviceLabel = content.Device;
            _batteryLabel = content.Battery;
            _rule = content.Rule;
            ApplyTheme(DarkTheme.Enabled);
        }

        private sealed class HeaderContent
        {
            public readonly Panel Panel;
            public readonly Label Device;
            public readonly Label Battery;
            public readonly Label Rule;

            public HeaderContent()
            {
                Panel = new Panel();
                Panel.Size = new Size(244, 46);
                Panel.Margin = new Padding(0, 0, 0, 4);

                Device = new Label();
                Device.Location = new Point(12, 6);
                Device.Size = new Size(220, 18);
                Device.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                Device.AutoEllipsis = true;
                Device.Text = "QuickVolume";

                Battery = new Label();
                Battery.Location = new Point(12, 24);
                Battery.Size = new Size(220, 16);
                Battery.Font = new Font("Segoe UI", 8.5f);
                Battery.Text = "Battery: not available";

                Rule = new Label();
                Rule.Location = new Point(0, 45);
                Rule.Size = new Size(244, 1);

                Panel.Controls.Add(Device);
                Panel.Controls.Add(Battery);
                Panel.Controls.Add(Rule);
                Panel.Tag = this;
            }
        }

        public void SetInfo(string deviceName, int? battery)
        {
            _battery = battery;
            _deviceLabel.Text = string.IsNullOrEmpty(deviceName) ? "QuickVolume" : deviceName;
            ApplyTheme(DarkTheme.Enabled);
        }

        public void ApplyTheme(bool dark)
        {
            _panel.BackColor = dark ? DarkTheme.Surface : SystemColors.Control;
            _deviceLabel.ForeColor = dark ? DarkTheme.Text : Color.FromArgb(35, 35, 35);
            _rule.BackColor = dark ? DarkTheme.Border : Color.FromArgb(225, 225, 225);
            if (_battery.HasValue)
            {
                int value = Math.Max(0, Math.Min(100, _battery.Value));
                _batteryLabel.Text = "Battery: " + value + "%";
                _batteryLabel.ForeColor = value <= 20
                    ? Color.FromArgb(240, 90, 90)
                    : (value <= 30 ? Color.FromArgb(235, 175, 55)
                        : (dark ? DarkTheme.Text : Color.FromArgb(70, 80, 95)));
            }
            else
            {
                _batteryLabel.Text = "Battery: not available";
                _batteryLabel.ForeColor = dark ? DarkTheme.MutedText : SystemColors.GrayText;
            }
        }
    }
}
