using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace QuickVolume
{
    internal enum BatteryIconKind
    {
        RingNumber,
        HeadphoneRing
    }

    /// <summary>
    /// Original GDI+ tray icons for battery level: a progress ring with either
    /// the percentage number or a headphone glyph in the middle. Low-battery
    /// colours follow the familiar Windows convention (amber, then red).
    /// </summary>
    internal sealed class BatteryIconInfo
    {
        public readonly string Name;
        public readonly Color RingColor;
        public readonly Color TextColor;
        public readonly Color TrackColor;
        public readonly BatteryIconKind Kind;
        public readonly float StrokeScale;

        public BatteryIconInfo(string name, Color ringColor, Color textColor, Color trackColor,
                               BatteryIconKind kind, float strokeScale = 1f)
        {
            Name = name;
            RingColor = ringColor;
            TextColor = textColor;
            TrackColor = trackColor;
            Kind = kind;
            StrokeScale = strokeScale;
        }
    }

    internal static class BatteryIconCatalog
    {
        public const string DefaultName = "Battery Ring Mint";

        public static readonly BatteryIconInfo[] All =
        {
            // Ring styles with the battery percentage number in the middle.
            new BatteryIconInfo("Battery Ring Mint",
                Color.FromArgb(45, 212, 191), Color.FromArgb(45, 212, 191), Color.FromArgb(175, 205, 205),
                BatteryIconKind.RingNumber),
            new BatteryIconInfo("Battery Ring Bold Mint",
                Color.FromArgb(45, 212, 191), Color.FromArgb(45, 212, 191), Color.FromArgb(175, 205, 205),
                BatteryIconKind.RingNumber, 1.45f),
            new BatteryIconInfo("Battery Ring Blue",
                Color.FromArgb(55, 165, 255), Color.FromArgb(55, 165, 255), Color.FromArgb(185, 210, 232),
                BatteryIconKind.RingNumber),
            new BatteryIconInfo("Battery Ring Cyan",
                Color.FromArgb(0, 210, 235), Color.FromArgb(0, 190, 215), Color.FromArgb(185, 225, 232),
                BatteryIconKind.RingNumber),
            new BatteryIconInfo("Battery Ring White",
                Color.White, Color.White, Color.FromArgb(120, 130, 140),
                BatteryIconKind.RingNumber),
            new BatteryIconInfo("Battery Ring Black",
                Color.FromArgb(25, 25, 25), Color.FromArgb(25, 25, 25), Color.FromArgb(195, 200, 205),
                BatteryIconKind.RingNumber),
            new BatteryIconInfo("Battery Ring Green",
                Color.FromArgb(110, 225, 130), Color.FromArgb(110, 225, 130), Color.FromArgb(195, 228, 200),
                BatteryIconKind.RingNumber),
            new BatteryIconInfo("Battery Ring Amber",
                Color.FromArgb(255, 185, 65), Color.FromArgb(255, 185, 65), Color.FromArgb(232, 215, 185),
                BatteryIconKind.RingNumber),
            new BatteryIconInfo("Battery Ring Purple",
                Color.FromArgb(175, 130, 255), Color.FromArgb(175, 130, 255), Color.FromArgb(215, 205, 235),
                BatteryIconKind.RingNumber),

            // Ring styles with a headphone glyph in the middle.
            new BatteryIconInfo("Battery Headphone White",
                Color.White, Color.White, Color.FromArgb(120, 130, 140),
                BatteryIconKind.HeadphoneRing),
            new BatteryIconInfo("Battery Headphone Black",
                Color.FromArgb(25, 25, 25), Color.FromArgb(25, 25, 25), Color.FromArgb(195, 200, 205),
                BatteryIconKind.HeadphoneRing),
            new BatteryIconInfo("Battery Headphone Blue",
                Color.FromArgb(55, 165, 255), Color.FromArgb(55, 165, 255), Color.FromArgb(185, 210, 232),
                BatteryIconKind.HeadphoneRing),
            new BatteryIconInfo("Battery Headphone Cyan",
                Color.FromArgb(0, 210, 235), Color.FromArgb(0, 190, 215), Color.FromArgb(185, 225, 232),
                BatteryIconKind.HeadphoneRing)
        };

        public static BatteryIconInfo Get(string name)
        {
            foreach (BatteryIconInfo info in All)
            {
                if (string.Equals(info.Name, name, StringComparison.OrdinalIgnoreCase)) return info;
            }
            return All[0];
        }

        public static IEnumerable<string> Names
        {
            get
            {
                foreach (BatteryIconInfo info in All) yield return info.Name;
            }
        }
    }

    internal static class BatteryIcons
    {
        public static Icon Create(string styleName, int? batteryPercent)
        {
            BatteryIconInfo info = BatteryIconCatalog.Get(styleName);
            using (Bitmap bmp = new Bitmap(32, 32, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                    g.Clear(Color.Transparent);
                    DrawRing(g, info, batteryPercent);
                }

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    using (Icon tmp = Icon.FromHandle(hIcon))
                        return (Icon)tmp.Clone();
                }
                finally
                {
                    IconGenerator.Native.DestroyIcon(hIcon);
                }
            }
        }

        private static void DrawRing(Graphics g, BatteryIconInfo info, int? percent)
        {
            float stroke = 3.4f * info.StrokeScale;
            RectangleF box = new RectangleF(1.5f, 1.5f, 29f, 29f);
            float inset = stroke / 2f;
            RectangleF ring = new RectangleF(box.X + inset, box.Y + inset,
                box.Width - stroke, box.Height - stroke);

            // Faint full track behind the progress arc.
            using (Pen track = new Pen(info.TrackColor, stroke))
                g.DrawEllipse(track, ring);

            if (!percent.HasValue)
            {
                if (info.Kind == BatteryIconKind.HeadphoneRing)
                    DrawHeadphones(g, info.TextColor);
                else
                    DrawCenteredText(g, "?", info.TextColor, 14f);
                return;
            }

            int value = Math.Max(0, Math.Min(100, percent.Value));
            Color levelColor = value <= 20
                ? Color.FromArgb(240, 75, 75)
                : (value <= 30 ? Color.FromArgb(245, 166, 35) : info.RingColor);
            Color insideColor = value <= 20
                ? Color.FromArgb(240, 75, 75)
                : (value <= 30 ? Color.FromArgb(245, 166, 35) : info.TextColor);

            using (Pen arc = new Pen(levelColor, stroke))
            {
                arc.StartCap = LineCap.Round;
                arc.EndCap = LineCap.Round;
                float sweep = 360f * value / 100f;
                if (sweep < 1f) sweep = 1f;
                g.DrawArc(arc, ring, -90f, sweep);
            }

            if (info.Kind == BatteryIconKind.HeadphoneRing)
                DrawHeadphones(g, insideColor);
            else
                DrawCenteredText(g, value.ToString(), insideColor,
                    value >= 100 ? 10f : (value >= 10 ? 13f : 14f));
        }

        /// <summary>Original headphone glyph: headband arc plus two rounded earcups.</summary>
        private static void DrawHeadphones(Graphics g, Color color)
        {
            using (Pen pen = new Pen(color, 2.4f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawArc(pen, new RectangleF(9f, 9f, 14f, 14f), 180f, 180f);
            }
            using (Brush brush = new SolidBrush(color))
            {
                g.FillRectangle(brush, new RectangleF(7.5f, 15f, 4.5f, 8f));
                g.FillRectangle(brush, new RectangleF(20f, 15f, 4.5f, 8f));
            }
        }

        private static void DrawCenteredText(Graphics g, string text, Color color, float size)
        {
            using (Font font = new Font("Segoe UI", size, FontStyle.Bold, GraphicsUnit.Pixel))
            using (SolidBrush brush = new SolidBrush(color))
            using (StringFormat fmt = new StringFormat())
            {
                fmt.Alignment = StringAlignment.Center;
                fmt.LineAlignment = StringAlignment.Center;
                RectangleF textBox = new RectangleF(3f, 4f, 26f, 25f);
                g.DrawString(text, font, brush, textBox, fmt);
            }
        }
    }
}
