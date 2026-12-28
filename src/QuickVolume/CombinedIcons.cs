using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace QuickVolume
{
    internal enum CombinedIconKind
    {
        TriangleTopBar,
        TriangleTopBarLeftToRight,
        TriangleLeftBar,
        SplitBars,
        BatteryRingSpeaker,
        WedgeBatteryCapsule,
        CornerDialLeftBattery
    }

    /// <summary>
    /// One original GDI+ tray icon that shows master volume and battery level
    /// at the same time. The two readings always use separate shapes and
    /// colours so they can be told apart at 16-32px.
    /// </summary>
    internal sealed class CombinedIconInfo
    {
        public readonly string Name;
        public readonly CombinedIconKind Kind;
        public readonly Color VolumeColor;
        public readonly Color BatteryColor;
        public readonly Color TrackColor;
        public readonly Color? DialBack;
        public readonly Color? DialFillEnd;
        public readonly Color? DialNumber;

        public CombinedIconInfo(string name, CombinedIconKind kind,
            Color volumeColor, Color batteryColor, Color trackColor,
            Color? dialBack = null, Color? dialFillEnd = null, Color? dialNumber = null)
        {
            Name = name;
            Kind = kind;
            VolumeColor = volumeColor;
            BatteryColor = batteryColor;
            TrackColor = trackColor;
            DialBack = dialBack;
            DialFillEnd = dialFillEnd;
            DialNumber = dialNumber;
        }
    }

    internal static class CombinedIconCatalog
    {
        public const string DefaultName = "White Mint Corner Dial + Left Battery";

        public static readonly CombinedIconInfo[] All =
        {
            // Corner Dial + Left Battery palettes (each keeps a dark outline and
            // bright fill so it reads on both light and dark taskbars).
            new CombinedIconInfo("White Mint Corner Dial + Left Battery", CombinedIconKind.CornerDialLeftBattery,
                Color.White, Color.FromArgb(45, 212, 191), Color.FromArgb(140, 150, 160),
                Color.FromArgb(45, 55, 65), Color.FromArgb(226, 234, 242), Color.White),
            new CombinedIconInfo("Black Corner Dial + Left Battery", CombinedIconKind.CornerDialLeftBattery,
                Color.FromArgb(55, 55, 55), Color.FromArgb(0, 150, 195), Color.FromArgb(180, 190, 195),
                Color.FromArgb(150, 150, 150), Color.FromArgb(0, 0, 0), Color.White),
            new CombinedIconInfo("Blue Corner Dial + Left Battery", CombinedIconKind.CornerDialLeftBattery,
                Color.FromArgb(10, 119, 225), Color.FromArgb(45, 212, 191), Color.FromArgb(140, 150, 160),
                Color.FromArgb(5, 65, 137), Color.FromArgb(0, 105, 210), Color.White),
            new CombinedIconInfo("Mint Corner Dial + Left Battery", CombinedIconKind.CornerDialLeftBattery,
                Color.FromArgb(45, 212, 191), Color.FromArgb(70, 165, 255), Color.FromArgb(140, 150, 160),
                Color.FromArgb(12, 105, 96), Color.FromArgb(0, 155, 140), Color.White),
            new CombinedIconInfo("Red Corner Dial + Left Battery", CombinedIconKind.CornerDialLeftBattery,
                Color.FromArgb(255, 65, 55), Color.FromArgb(45, 212, 191), Color.FromArgb(140, 150, 160),
                Color.FromArgb(125, 12, 12), Color.FromArgb(205, 0, 0), Color.White),
            new CombinedIconInfo("Green Corner Dial + Left Battery", CombinedIconKind.CornerDialLeftBattery,
                Color.FromArgb(45, 225, 75), Color.FromArgb(70, 165, 255), Color.FromArgb(140, 150, 160),
                Color.FromArgb(10, 100, 32), Color.FromArgb(0, 165, 42), Color.White),

            // Triangle at the bottom for volume, horizontal line/bar at the top for battery.
            new CombinedIconInfo("Volume Triangle + Top Bar (White)", CombinedIconKind.TriangleTopBar,
                Color.White, Color.FromArgb(45, 212, 191), Color.FromArgb(140, 150, 160)),
            new CombinedIconInfo("Volume Triangle + Top Bar (Black)", CombinedIconKind.TriangleTopBar,
                Color.FromArgb(25, 25, 25), Color.FromArgb(0, 150, 195), Color.FromArgb(210, 215, 220)),
            new CombinedIconInfo("Volume Triangle + Top Bar (Mint)", CombinedIconKind.TriangleTopBar,
                Color.FromArgb(45, 212, 191), Color.FromArgb(70, 165, 255), Color.FromArgb(120, 145, 150)),

            // Same triangle + top battery bar, but volume fills left to right.
            new CombinedIconInfo("Volume Triangle L-R + Top Bar (White)", CombinedIconKind.TriangleTopBarLeftToRight,
                Color.White, Color.FromArgb(45, 212, 191), Color.FromArgb(140, 150, 160)),
            new CombinedIconInfo("Volume Triangle L-R + Top Bar (Black)", CombinedIconKind.TriangleTopBarLeftToRight,
                Color.FromArgb(25, 25, 25), Color.FromArgb(0, 150, 195), Color.FromArgb(210, 215, 220)),
            new CombinedIconInfo("Volume Triangle L-R + Top Bar (Mint)", CombinedIconKind.TriangleTopBarLeftToRight,
                Color.FromArgb(45, 212, 191), Color.FromArgb(70, 165, 255), Color.FromArgb(120, 145, 150)),

            // Triangle at the bottom for volume, vertical line/bar at the left for battery.
            new CombinedIconInfo("Volume Triangle + Left Bar (White)", CombinedIconKind.TriangleLeftBar,
                Color.White, Color.FromArgb(45, 212, 191), Color.FromArgb(140, 150, 160)),
            new CombinedIconInfo("Volume Triangle + Left Bar (Black)", CombinedIconKind.TriangleLeftBar,
                Color.FromArgb(25, 25, 25), Color.FromArgb(0, 150, 195), Color.FromArgb(210, 215, 220)),
            new CombinedIconInfo("Volume Triangle + Left Bar (Mint)", CombinedIconKind.TriangleLeftBar,
                Color.FromArgb(45, 212, 191), Color.FromArgb(70, 165, 255), Color.FromArgb(120, 145, 150)),

            // Two separate stacked bars: battery on top (with battery nub), volume below.
            new CombinedIconInfo("Volume Bar + Battery Bar (White)", CombinedIconKind.SplitBars,
                Color.White, Color.FromArgb(45, 212, 191), Color.FromArgb(140, 150, 160)),
            new CombinedIconInfo("Volume Bar + Battery Bar (Black)", CombinedIconKind.SplitBars,
                Color.FromArgb(25, 25, 25), Color.FromArgb(0, 150, 195), Color.FromArgb(210, 215, 220)),

            // Outer battery progress ring around a speaker whose waves show volume.
            new CombinedIconInfo("Battery Ring + Speaker (White)", CombinedIconKind.BatteryRingSpeaker,
                Color.White, Color.FromArgb(45, 212, 191), Color.FromArgb(140, 150, 160)),
            new CombinedIconInfo("Battery Ring + Speaker (Black)", CombinedIconKind.BatteryRingSpeaker,
                Color.FromArgb(25, 25, 25), Color.FromArgb(0, 150, 195), Color.FromArgb(210, 215, 220)),

            // Large volume triangle with a small battery capsule in the top-right corner.
            new CombinedIconInfo("Volume Wedge + Battery Capsule (White)", CombinedIconKind.WedgeBatteryCapsule,
                Color.White, Color.FromArgb(45, 212, 191), Color.FromArgb(140, 150, 160)),
            new CombinedIconInfo("Volume Wedge + Battery Capsule (Black)", CombinedIconKind.WedgeBatteryCapsule,
                Color.FromArgb(25, 25, 25), Color.FromArgb(0, 150, 195), Color.FromArgb(210, 215, 220))
        };

        public static CombinedIconInfo Get(string name)
        {
            foreach (CombinedIconInfo info in All)
            {
                if (string.Equals(info.Name, name, StringComparison.OrdinalIgnoreCase)) return info;
            }
            return All[0];
        }

        public static IEnumerable<string> Names
        {
            get
            {
                foreach (CombinedIconInfo info in All) yield return info.Name;
            }
        }
    }

    internal static class CombinedIcons
    {
        public static Icon Create(string styleName, int volume, bool muted, int? batteryPercent)
        {
            CombinedIconInfo info = CombinedIconCatalog.Get(styleName);
            using (Bitmap bmp = new Bitmap(32, 32, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(Color.Transparent);

                    Color batteryColor = BatteryLevelColor(info.BatteryColor, batteryPercent);
                    Color volumeColor = muted ? Color.FromArgb(240, 80, 80) : info.VolumeColor;
                    int vol = muted ? 0 : Math.Max(0, Math.Min(100, volume));

                    switch (info.Kind)
                    {
                        case CombinedIconKind.TriangleTopBar:
                            DrawHorizontalBattery(g, new RectangleF(2.5f, 2f, 26.5f, 5.5f),
                                batteryPercent, batteryColor, info.TrackColor);
                            DrawRightAngleWedge(g, new RectangleF(2f, 10f, 28f, 20f),
                                vol, muted, volumeColor, info.TrackColor, false);
                            break;

                        case CombinedIconKind.TriangleTopBarLeftToRight:
                            DrawHorizontalBattery(g, new RectangleF(2.5f, 2f, 26.5f, 5.5f),
                                batteryPercent, batteryColor, info.TrackColor);
                            DrawRightAngleWedge(g, new RectangleF(2f, 10f, 28f, 20f),
                                vol, muted, volumeColor, info.TrackColor, true);
                            break;

                        case CombinedIconKind.TriangleLeftBar:
                            DrawVerticalBattery(g, new RectangleF(2f, 2.5f, 5.5f, 27.5f),
                                batteryPercent, batteryColor, info.TrackColor);
                            DrawRightAngleWedge(g, new RectangleF(10f, 10f, 20f, 20f),
                                vol, muted, volumeColor, info.TrackColor, false);
                            break;

                        case CombinedIconKind.SplitBars:
                            DrawHorizontalBattery(g, new RectangleF(2.5f, 4f, 25f, 7f),
                                batteryPercent, batteryColor, info.TrackColor);
                            DrawVolumeBar(g, new RectangleF(2.5f, 17f, 27f, 10f),
                                vol, muted, volumeColor, info.TrackColor);
                            break;

                        case CombinedIconKind.BatteryRingSpeaker:
                            DrawBatteryRing(g, batteryPercent, batteryColor, info.TrackColor);
                            DrawSpeakerWaves(g, vol, muted, volumeColor);
                            break;

                        case CombinedIconKind.WedgeBatteryCapsule:
                            DrawRightAngleWedge(g, new RectangleF(2f, 11f, 24f, 19f),
                                vol, muted, volumeColor, info.TrackColor, false);
                            DrawHorizontalBattery(g, new RectangleF(17.5f, 2.5f, 12f, 6.5f),
                                batteryPercent, batteryColor, info.TrackColor);
                            break;

                        case CombinedIconKind.CornerDialLeftBattery:
                            DrawCornerDialLeftBattery(g, batteryPercent, batteryColor, info.TrackColor,
                                vol, muted, info.DialBack ?? info.TrackColor,
                                info.VolumeColor, info.DialFillEnd ?? info.VolumeColor,
                                info.DialNumber ?? Color.White);
                            break;
                    }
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

        private static Color BatteryLevelColor(Color normal, int? batteryPercent)
        {
            if (!batteryPercent.HasValue) return Color.FromArgb(160, 160, 160);
            int value = Math.Max(0, Math.Min(100, batteryPercent.Value));
            if (value <= 20) return Color.FromArgb(240, 75, 75);
            if (value <= 30) return Color.FromArgb(245, 166, 35);
            return normal;
        }

        /// <summary>
        /// Right-angle triangle in the bottom-right corner (same family as the
        /// Blue Corner Dial / Stripe Triangle / Bold Digit Wedge volume icons),
        /// filled either from the bottom up or from the left to the volume level.
        /// </summary>
        private static void DrawRightAngleWedge(Graphics g, RectangleF box, int volume,
            bool muted, Color fill, Color track, bool leftToRight = false)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddLine(box.Left, box.Bottom, box.Right, box.Top);
                path.AddLine(box.Right, box.Top, box.Right, box.Bottom);
                path.CloseFigure();

                using (SolidBrush trackBrush = new SolidBrush(Color.FromArgb(110, track)))
                    g.FillPath(trackBrush, path);

                GraphicsState savedState = g.Save();
                using (Region clip = new Region(path))
                {
                    g.Clip = clip;
                    if (volume > 0)
                    {
                        using (SolidBrush brush = new SolidBrush(fill))
                        {
                            if (leftToRight)
                            {
                                float width = box.Width * volume / 100f;
                                g.FillRectangle(brush, box.X, box.Y, width, box.Height);
                            }
                            else
                            {
                                float height = box.Height * volume / 100f;
                                g.FillRectangle(brush, box.X, box.Bottom - height, box.Width, height);
                            }
                        }
                    }
                }
                g.Restore(savedState);

                using (Pen outline = new Pen(fill, 1.6f))
                    g.DrawPath(outline, path);
            }

            if (muted) DrawMuteSlash(g, box, fill);
        }

        private static void DrawVolumeBar(Graphics g, RectangleF box, int volume,
            bool muted, Color fill, Color track)
        {
            using (Pen border = new Pen(fill, 1.4f))
                g.DrawRectangle(border, box.X, box.Y, box.Width - 1f, box.Height - 1f);

            if (volume > 0)
            {
                float width = (box.Width - 3f) * volume / 100f;
                using (SolidBrush brush = new SolidBrush(fill))
                    g.FillRectangle(brush, box.X + 1.5f, box.Y + 1.5f, width, box.Height - 3f);
            }
            if (muted) DrawMuteSlash(g, box, fill);
        }

        private static void DrawHorizontalBattery(Graphics g, RectangleF box,
            int? batteryPercent, Color fill, Color track)
        {
            using (Pen outline = new Pen(fill, 1.4f))
                g.DrawRectangle(outline, box.X, box.Y, box.Width - 4f, box.Height - 1f);
            using (SolidBrush nub = new SolidBrush(fill))
                g.FillRectangle(nub, box.Right - 2.5f, box.Y + box.Height / 4f, 2.5f, box.Height / 2f);

            if (batteryPercent.HasValue)
            {
                int value = Math.Max(0, Math.Min(100, batteryPercent.Value));
                float innerWidth = box.Width - 7f;
                float width = innerWidth * value / 100f;
                if (width > 0.5f)
                {
                    using (SolidBrush brush = new SolidBrush(fill))
                        g.FillRectangle(brush, box.X + 1.5f, box.Y + 1.5f, width, box.Height - 3f);
                }
            }
            else
            {
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(150, track)))
                    g.FillRectangle(brush, box.X + 1.5f, box.Y + 1.5f, (box.Width - 7f) / 2f, box.Height - 3f);
            }
        }

        private static void DrawVerticalBattery(Graphics g, RectangleF box,
            int? batteryPercent, Color fill, Color track)
        {
            float bodyHeight = box.Height - 4f;
            using (Pen outline = new Pen(fill, 1.4f))
                g.DrawRectangle(outline, box.X, box.Y + 4f, box.Width - 1f, bodyHeight - 3f);
            using (SolidBrush nub = new SolidBrush(fill))
                g.FillRectangle(nub, box.X + box.Width / 4f, box.Y, box.Width / 2f, 3f);

            if (batteryPercent.HasValue)
            {
                int value = Math.Max(0, Math.Min(100, batteryPercent.Value));
                float innerHeight = bodyHeight - 4f;
                float height = innerHeight * value / 100f;
                if (height > 0.5f)
                {
                    using (SolidBrush brush = new SolidBrush(fill))
                        g.FillRectangle(brush, box.X + 1.5f, box.Y + 4f + bodyHeight - 2f - height,
                            box.Width - 3f, height);
                }
            }
            else
            {
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(150, track)))
                    g.FillRectangle(brush, box.X + 1.5f, box.Y + 4f + (bodyHeight - 4f) / 2f,
                        box.Width - 3f, (bodyHeight - 4f) / 2f);
            }
        }

        /// <summary>Outer progress ring for battery level.</summary>
        private static void DrawBatteryRing(Graphics g, int? batteryPercent, Color fill, Color track)
        {
            float stroke = 3.4f;
            RectangleF ring = new RectangleF(2f, 2f, 28f, 28f);
            using (Pen trackPen = new Pen(Color.FromArgb(120, track), stroke))
                g.DrawEllipse(trackPen, ring);

            float sweep = 360f;
            if (batteryPercent.HasValue)
            {
                int value = Math.Max(0, Math.Min(100, batteryPercent.Value));
                sweep = value == 0 ? 1f : 360f * value / 100f;
            }
            else sweep = 180f;

            using (Pen arc = new Pen(fill, stroke))
            {
                arc.StartCap = LineCap.Round;
                arc.EndCap = LineCap.Round;
                g.DrawArc(arc, ring, -90f, sweep);
            }
        }

        /// <summary>Speaker cone plus 0-3 sound waves for volume inside the battery ring.</summary>
        private static void DrawSpeakerWaves(Graphics g, int volume, bool muted, Color fill)
        {
            using (SolidBrush brush = new SolidBrush(fill))
            {
                g.FillPolygon(brush, new PointF[]
                {
                    new PointF(8.5f, 13f), new PointF(12.5f, 13f),
                    new PointF(17f, 9f), new PointF(17f, 23f),
                    new PointF(12.5f, 19f), new PointF(8.5f, 19f)
                });
            }

            if (muted)
            {
                DrawMuteSlash(g, new RectangleF(7f, 8f, 18f, 16f), fill);
                return;
            }

            int waves = volume >= 75 ? 3 : (volume >= 40 ? 2 : (volume > 0 ? 1 : 0));
            using (Pen pen = new Pen(fill, 1.8f))
            {
                for (int i = 0; i < waves; i++)
                {
                    float x = 17.8f + i * 1.9f;
                    float w = 3.8f + i * 1.6f;
                    float y = 12.5f - i * 1.5f;
                    float h = 7f + i * 3f;
                    g.DrawArc(pen, new RectangleF(x, y, w, h), -55f, 110f);
                }
            }
        }

        /// <summary>
        /// Vertical battery bar on the left plus a slightly squeezed Corner Dial
        /// showing the volume number and blue/white gradient triangle.
        /// </summary>
        private static void DrawCornerDialLeftBattery(Graphics g, int? batteryPercent,
            Color batteryColor, Color trackColor, int vol, bool muted,
            Color dialBack, Color dialStart, Color dialEnd, Color dialNumber)
        {
            DrawVerticalBattery(g, new RectangleF(1.5f, 2f, 5.5f, 28f),
                batteryPercent, batteryColor, trackColor);
            IconGenerator.DrawCornerDialInto(g, new RectangleF(8.5f, 2f, 22f, 28f),
                vol, muted, dialBack, dialStart, dialEnd, dialNumber, false);
            // Number stays full-size (same as the standalone Corner Dial),
            // shifted right to clear the battery bar.
            IconGenerator.DrawCornerDialNumber(g, vol, new RectangleF(4f, -2f, 32f, 21f),
                dialNumber, dialBack);
        }

        private static void DrawMuteSlash(Graphics g, RectangleF box, Color color)
        {
            using (Pen pen = new Pen(color, 2.4f))
                g.DrawLine(pen, box.Left - 1f, box.Top - 1f, box.Right + 1f, box.Bottom + 1f);
        }
    }
}
