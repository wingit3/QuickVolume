using System;
using System.Drawing;

namespace QuickVolume
{
    internal enum SkinLayout
    {
        Classic = 0,
        TallSpeaker = 1
    }

    /// <summary>
    /// Visual settings for the popup panel. Add one entry to SkinCatalog.All to add a skin.
    /// </summary>
    internal sealed class VolumeSkin
    {
        public string Name;
        public SkinLayout Layout;
        public Color Panel;
        public Color Border;
        public Color Track;
        public Color TrackHighlight;
        public Color Tick;
        public Color ThumbTop;
        public Color ThumbBottom;
        public Color ThumbBorder;
        public Color ThumbShine;
        public Color Text;
        public Color SelectedLabel;
        public Color HoverLabel;
        public Color CheckBox;
        public Color CheckBoxBorder;
        public Color CheckMark;
        public Color MixerLink;
        public Color MixerHover;
        public Color MixerHoverText;

        public static VolumeSkin Create(
            string name,
            string panel, string border, string track, string highlight, string tick,
            string thumbTop, string thumbBottom, string thumbBorder, string thumbShine,
            string text, string selectedLabel, string hoverLabel,
            string checkBox, string checkBoxBorder, string checkMark,
            string mixerLink, string mixerHover, string mixerHoverText)
        {
            return Create(name, SkinLayout.Classic,
                panel, border, track, highlight, tick,
                thumbTop, thumbBottom, thumbBorder, thumbShine,
                text, selectedLabel, hoverLabel,
                checkBox, checkBoxBorder, checkMark,
                mixerLink, mixerHover, mixerHoverText);
        }

        public static VolumeSkin Create(
            string name, SkinLayout layout,
            string panel, string border, string track, string highlight, string tick,
            string thumbTop, string thumbBottom, string thumbBorder, string thumbShine,
            string text, string selectedLabel, string hoverLabel,
            string checkBox, string checkBoxBorder, string checkMark,
            string mixerLink, string mixerHover, string mixerHoverText)
        {
            return new VolumeSkin
            {
                Name = name,
                Layout = layout,
                Panel = ColorFromHex(panel),
                Border = ColorFromHex(border),
                Track = ColorFromHex(track),
                TrackHighlight = ColorFromHex(highlight),
                Tick = ColorFromHex(tick),
                ThumbTop = ColorFromHex(thumbTop),
                ThumbBottom = ColorFromHex(thumbBottom),
                ThumbBorder = ColorFromHex(thumbBorder),
                ThumbShine = ColorFromHex(thumbShine),
                Text = ColorFromHex(text),
                SelectedLabel = ColorFromHex(selectedLabel),
                HoverLabel = ColorFromHex(hoverLabel),
                CheckBox = ColorFromHex(checkBox),
                CheckBoxBorder = ColorFromHex(checkBoxBorder),
                CheckMark = ColorFromHex(checkMark),
                MixerLink = ColorFromHex(mixerLink),
                MixerHover = ColorFromHex(mixerHover),
                MixerHoverText = ColorFromHex(mixerHoverText)
            };
        }

        private static Color ColorFromHex(string value)
        {
            // Supports "#RRGGBB" or "#AARRGGBB".
            string hex = value.TrimStart('#');
            int argb = Convert.ToInt32(hex, 16);
            if (hex.Length == 6) argb |= unchecked((int)0xFF000000);
            return Color.FromArgb(argb);
        }
    }

    internal static class SkinCatalog
    {
        public const string DefaultName = "Long Light";

        // Add more skins here; they appear automatically in Settings -> Skin.
        public static readonly VolumeSkin[] All =
        {
            VolumeSkin.Create(
                "Classic",
                "#FFF0F0F0", "#FFC8C8C8", "#FFD6D6D6", "#FFE7EAEA", "#FFC4C4C4",
                "#FF2DB2FF", "#FF007AD9", "#FF0060B0", "#8CFFFFFF",
                "#FF333333", "#FF0060B0", "#FF0050A0",
                "#FFFFFFFF", "#FF333333", "#FF007AD9",
                "#FF0000FF", "#FFE1F0FF", "#FF0054E3"),

            VolumeSkin.Create(
                "Dark",
                "#FF2B2B2B", "#FF1A1A1A", "#FF444444", "#FF555555", "#FF6E6E6E",
                "#FF3AA0FF", "#FF0078D7", "#FF005A9E", "#78FFFFFF",
                "#FFE6E6E6", "#FF66B8FF", "#FF9AD2FF",
                "#FF1E1E1E", "#FF999999", "#FF3AA0FF",
                "#FF66B8FF", "#FF3A3A3A", "#FFB3DDFF"),

            VolumeSkin.Create(
                "Blue",
                "#FFE8F3FC", "#FF8CB7DC", "#FFC9DFF0", "#FFF4FAFF", "#FF9BBFD9",
                "#FF66C2FF", "#FF0A67C2", "#FF07539C", "#A8FFFFFF",
                "#FF1F3A52", "#FF07539C", "#FF004C93",
                "#FFFFFFFF", "#FF3C5B78", "#FF0A67C2",
                "#FF0054B4", "#FFD2E9FF", "#FF003D82"),

            // Cyan-coloured version of Classic (compact layout).
            VolumeSkin.Create(
                "Cyan",
                "#FFEEFAFC", "#FFA9D8E0", "#FFD2E8EC", "#FFE7F8FA", "#FFABD4DC",
                "#FF2DE8F5", "#FF00AFC4", "#FF008C9E", "#8CFFFFFF",
                "#FF22383D", "#FF008C9E", "#FF007788",
                "#FFFFFFFF", "#FF22383D", "#FF00AFC4",
                "#FF00A8C0", "#FFDFF7FA", "#FF007C90"),

            VolumeSkin.Create(
                "High Contrast",
                "#FF000000", "#FFFFFFFF", "#FF333333", "#FF555555", "#FFFFFFFF",
                "#FFFFE600", "#FFFFC000", "#FFFFFFFF", "#A0FFFFFF",
                "#FFFFFFFF", "#FFFFE600", "#FFFFFF00",
                "#FF000000", "#FFFFFFFF", "#FFFFE600",
                "#FF00FFFF", "#FF222222", "#FF00FFFF"),

            // Tall speaker layout: white panel, light blue edge, blue fill.
            VolumeSkin.Create(
                "Long Light", SkinLayout.TallSpeaker,
                "#FFFCFEFF", "#FFB7D7EA", "#FFE7EEF5", "#FFF8FCFF", "#FFC9D8E6",
                "#FF4BB3F5", "#FF1183DD", "#FF0A6ABD", "#A8FFFFFF",
                "#FF3A4E60", "#FF0A6ABD", "#FF0E74C8",
                "#FFFFFFFF", "#FF6A8498", "#FF1183DD",
                "#FF0A6ABD", "#FFE6F2FF", "#FF084F8F"),

            // Tall speaker layout with the neutral dark palette of "Dark".
            VolumeSkin.Create(
                "Long Dark", SkinLayout.TallSpeaker,
                "#FF2B2B2B", "#FF1A1A1A", "#FF444444", "#FF555555", "#FF6E6E6E",
                "#FF3AA0FF", "#FF0078D7", "#FF005A9E", "#78FFFFFF",
                "#FFE6E6E6", "#FF66B8FF", "#FF9AD2FF",
                "#FF1E1E1E", "#FF999999", "#FF3AA0FF",
                "#FF66B8FF", "#FF3A3A3A", "#FFB3DDFF"),

            // Tall speaker layout: deep navy panel with a bright blue frame.
            VolumeSkin.Create(
                "Long Blue", SkinLayout.TallSpeaker,
                "#FF14243A", "#FF3B9DF5", "#FF0C1828", "#FF233C58", "#FF4D7096",
                "#FF6EC6FF", "#FF1684E8", "#FF0E5FA8", "#80D8F4FF",
                "#FFE8F4FF", "#FF70C8FF", "#FFB3E2FF",
                "#FF0C1828", "#FF7FA8CC", "#FF4DB8FF",
                "#FF66C2FF", "#FF1D3D60", "#FFD9F2FF"),

            // Cyan-coloured version of Long Dark (tall speaker layout).
            VolumeSkin.Create(
                "Long Cyan", SkinLayout.TallSpeaker,
                "#FF1E2E30", "#FF102022", "#FF2E4548", "#FF3A585C", "#FF5F8488",
                "#FF3AE8F5", "#FF00B5C8", "#FF008E9E", "#78FFFFFF",
                "#FFE2F7FA", "#FF66DCEB", "#FF9AEFF7",
                "#FF162628", "#FF8CBBC0", "#FF3AE8F5",
                "#FF66DCEB", "#FF2B4447", "#FFB3F1F7")
        };

        public static VolumeSkin Get(string name)
        {
            foreach (VolumeSkin skin in All)
            {
                if (string.Equals(skin.Name, name, StringComparison.OrdinalIgnoreCase))
                    return skin;
            }
            return All[0];
        }
    }
}
