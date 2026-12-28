using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace QuickVolume
{
    internal static class IconGenerator
    {
        public static Icon CreateAppIcon()
        {
            return CreateTrayIcon(TrayIconCatalog.DefaultName, 100, false);
        }

        public static Icon CreateBatteryIcon(string styleName, int? batteryPercent)
        {
            return BatteryIcons.Create(styleName, batteryPercent);
        }

        public static Icon CreateCombinedIcon(string styleName, int volume, bool muted, int? batteryPercent)
        {
            return CombinedIcons.Create(styleName, volume, muted, batteryPercent);
        }

        public static Icon CreateTrayIcon(string iconName, int volume, bool muted)
        {
            return CreateTrayIcon(TrayIconCatalog.Get(iconName), volume, muted);
        }

        public static Icon CreateTrayIcon(TrayIconInfo info, int volume, bool muted)
        {
            using (Bitmap bmp = new Bitmap(32, 32, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(Color.Transparent);

                    switch (info.Style)
                    {
                        case TrayIconStyle.WhiteSpeaker:
                            DrawSpeaker(g, Color.White, Color.FromArgb(70, 70, 70), volume, muted);
                            break;
                        case TrayIconStyle.BlackSpeaker:
                            DrawSpeaker(g, Color.FromArgb(20, 20, 20), Color.FromArgb(225, 225, 225), volume, muted);
                            break;
                        case TrayIconStyle.BlueSpeaker:
                            DrawSpeaker(g, Color.FromArgb(70, 160, 255), Color.FromArgb(35, 110, 195), volume, muted);
                            break;
                        case TrayIconStyle.CyanSpeaker:
                            DrawSpeaker(g, Color.FromArgb(0, 235, 250), Color.FromArgb(0, 130, 155), volume, muted);
                            break;

                        case TrayIconStyle.HBarPercentWhite:
                            DrawHBarPercent(g, volume, muted,
                                Color.FromArgb(90, 90, 90), Color.FromArgb(80, 185, 255), Color.FromArgb(80, 185, 255),
                                Color.White, Color.FromArgb(35, 35, 35));
                            break;
                        case TrayIconStyle.HBarPercentBlack:
                            DrawHBarPercent(g, volume, muted,
                                Color.FromArgb(224, 231, 238), Color.FromArgb(20, 20, 20), Color.FromArgb(0, 0, 0),
                                Color.FromArgb(0, 0, 0), Color.White);
                            break;
                        case TrayIconStyle.HBarPercentBlue:
                            DrawHBarPercent(g, volume, muted,
                                Color.FromArgb(214, 214, 214), Color.FromArgb(0, 122, 217), Color.FromArgb(0, 96, 176),
                                Color.FromArgb(0, 96, 176), Color.FromArgb(0, 0, 0));
                            break;
                        case TrayIconStyle.HBarPercentCyan:
                            DrawHBarPercent(g, volume, muted,
                                Color.FromArgb(80, 90, 95), Color.FromArgb(0, 225, 245), Color.FromArgb(0, 225, 245),
                                Color.FromArgb(0, 225, 245), Color.FromArgb(0, 55, 68));
                            break;

                        case TrayIconStyle.WhiteNumber:
                            DrawPixelNumberIcon(g, volume, muted,
                                Color.White, Color.FromArgb(40, 40, 44), true);
                            break;
                        case TrayIconStyle.BlackNumber:
                            DrawPixelNumberIcon(g, volume, muted,
                                Color.FromArgb(10, 10, 10), Color.White, true);
                            break;
                        case TrayIconStyle.BlueNumber:
                            DrawPixelNumberIcon(g, volume, muted,
                                Color.FromArgb(0, 122, 217), Color.FromArgb(0, 0, 0), true);
                            break;
                        case TrayIconStyle.CyanNumber:
                            DrawPixelNumberIcon(g, volume, muted,
                                Color.FromArgb(0, 235, 250), Color.FromArgb(0, 60, 75), true);
                            break;

                        case TrayIconStyle.WhiteBoldWedge:
                            DrawBoldWedgeIcon(g, volume, muted, Color.White, Color.FromArgb(45, 45, 45),
                                Color.White, Color.FromArgb(159, 159, 159));
                            break;
                        case TrayIconStyle.BlackBoldWedge:
                            DrawBoldWedgeIcon(g, volume, muted, Color.FromArgb(10, 10, 10), Color.White,
                                Color.FromArgb(10, 10, 10), Color.FromArgb(235, 235, 235));
                            break;
                        case TrayIconStyle.BlueBoldWedge:
                            DrawBoldWedgeIcon(g, volume, muted, Color.FromArgb(0, 122, 217), Color.White,
                                Color.FromArgb(0, 105, 210), Color.FromArgb(235, 235, 235));
                            break;
                        case TrayIconStyle.CyanBoldWedge:
                            DrawBoldWedgeIcon(g, volume, muted, Color.FromArgb(0, 210, 235), Color.FromArgb(0, 60, 75),
                                Color.FromArgb(0, 225, 245), Color.FromArgb(235, 235, 235));
                            break;

                        case TrayIconStyle.WhitePixelWedge:
                            DrawPixelWedgeIcon(g, volume, muted,
                                Color.White, Color.FromArgb(40, 40, 44),
                                Color.White, Color.FromArgb(60, 60, 64), 22);
                            break;
                        case TrayIconStyle.BlackPixelWedge:
                            DrawPixelWedgeIcon(g, volume, muted,
                                Color.FromArgb(10, 10, 10), Color.White,
                                Color.FromArgb(10, 10, 10), Color.FromArgb(235, 235, 235), 22);
                            break;
                        case TrayIconStyle.BluePixelWedge:
                            DrawPixelWedgeIcon(g, volume, muted,
                                Color.FromArgb(0, 122, 217), Color.FromArgb(0, 0, 0),
                                Color.FromArgb(0, 105, 210), Color.FromArgb(235, 235, 235), 22);
                            break;
                        case TrayIconStyle.CyanPixelWedge:
                            DrawPixelWedgeIcon(g, volume, muted,
                                Color.FromArgb(0, 225, 245), Color.FromArgb(0, 55, 68),
                                Color.FromArgb(0, 225, 245), Color.FromArgb(235, 235, 235), 22);
                            break;

                        case TrayIconStyle.WhiteRing:
                            DrawRingIcon(g, volume, muted,
                                Color.FromArgb(120, 120, 120), Color.White, Color.FromArgb(255, 255, 255));
                            break;
                        case TrayIconStyle.BlackRing:
                            DrawRingIcon(g, volume, muted,
                                Color.FromArgb(220, 220, 220), Color.FromArgb(10, 10, 10), Color.FromArgb(10, 10, 10));
                            break;
                        case TrayIconStyle.BlueRing:
                            DrawRingIcon(g, volume, muted,
                                Color.FromArgb(14, 53, 98), Color.FromArgb(0, 105, 210), Color.FromArgb(120, 195, 255));
                            break;
                        case TrayIconStyle.CyanRing:
                            DrawRingIcon(g, volume, muted,
                                Color.FromArgb(0, 90, 105), Color.FromArgb(0, 225, 245), Color.FromArgb(180, 250, 255));
                            break;

                        case TrayIconStyle.WhiteRingNumber:
                            DrawRingNumberIcon(g, volume, muted,
                                Color.FromArgb(120, 120, 120), Color.White, Color.White,
                                Color.White, Color.FromArgb(40, 40, 44));
                            break;
                        case TrayIconStyle.BlackRingNumber:
                            DrawRingNumberIcon(g, volume, muted,
                                Color.FromArgb(220, 220, 220), Color.FromArgb(10, 10, 10), Color.FromArgb(10, 10, 10),
                                Color.FromArgb(10, 10, 10), Color.White);
                            break;
                        case TrayIconStyle.BlueRingNumber:
                            DrawRingNumberIcon(g, volume, muted,
                                Color.FromArgb(14, 53, 98), Color.FromArgb(0, 105, 210), Color.FromArgb(120, 195, 255),
                                Color.FromArgb(0, 122, 217), Color.FromArgb(0, 0, 0));
                            break;
                        case TrayIconStyle.CyanRingNumber:
                            DrawRingNumberIcon(g, volume, muted,
                                Color.FromArgb(0, 90, 105), Color.FromArgb(0, 225, 245), Color.FromArgb(180, 250, 255),
                                Color.FromArgb(0, 225, 245), Color.FromArgb(0, 0, 0));
                            break;

                        case TrayIconStyle.CyanBevelMeter:
                            DrawClassicIcon(g, volume, muted);
                            break;
                        case TrayIconStyle.BoldDigitWedge:
                            DrawDigitsContrast2Icon(g, volume, muted);
                            break;
                        case TrayIconStyle.BlueCornerDial:
                            DrawCornerDialIcon(g, volume, muted,
                                Color.FromArgb(5, 65, 137), Color.FromArgb(10, 119, 225),
                                Color.FromArgb(0, 105, 210), Color.White);
                            break;
                        case TrayIconStyle.WhiteCornerDial:
                            DrawCornerDialIcon(g, volume, muted,
                                Color.FromArgb(185, 196, 206), Color.FromArgb(255, 255, 255),
                                Color.FromArgb(226, 234, 242), Color.FromArgb(45, 55, 65));
                            break;
                        case TrayIconStyle.BlackCornerDial:
                            DrawCornerDialIcon(g, volume, muted,
                                Color.FromArgb(150, 150, 150), Color.FromArgb(55, 55, 55),
                                Color.FromArgb(0, 0, 0), Color.White);
                            break;
                        case TrayIconStyle.RedCornerDial:
                            DrawCornerDialIcon(g, volume, muted,
                                Color.FromArgb(125, 12, 12), Color.FromArgb(255, 65, 55),
                                Color.FromArgb(205, 0, 0), Color.White);
                            break;
                        case TrayIconStyle.GreenCornerDial:
                            DrawCornerDialIcon(g, volume, muted,
                                Color.FromArgb(10, 100, 32), Color.FromArgb(45, 225, 75),
                                Color.FromArgb(0, 165, 42), Color.White);
                            break;
                        case TrayIconStyle.CyanGrilleMeter:
                            DrawVolumeControl2Icon(g, volume, muted);
                            break;
                        case TrayIconStyle.LedGridMeter:
                            DrawZeroIcon(g, volume, muted);
                            break;
                        case TrayIconStyle.LedStairMeter:
                            DrawZero2Icon(g, volume, muted);
                            break;
                        case TrayIconStyle.WhiteArcGauge:
                            DrawGaugeIcon(g, volume, muted, false, false);
                            break;
                        case TrayIconStyle.BlueArcGauge:
                            DrawGaugeIcon(g, volume, muted, true, true);
                            break;
                        case TrayIconStyle.CyanWaveSpeaker:
                            DrawDIcon(g, volume, muted);
                            break;
                        case TrayIconStyle.CyanFillSpeaker:
                            DrawMetroTestIcon(g, volume, muted);
                            break;
                        case TrayIconStyle.AmberStripeTriangle:
                            DrawTrianglIcon(g, volume, muted, false,
                                Color.FromArgb(255, 255, 0), Color.FromArgb(255, 128, 0));
                            break;
                        case TrayIconStyle.RedStripeTriangle:
                            DrawTrianglIcon(g, volume, muted, false,
                                Color.FromArgb(255, 65, 65), Color.FromArgb(195, 0, 0));
                            break;
                        case TrayIconStyle.CyanStripeTriangle:
                            DrawTrianglIcon(g, volume, muted, false,
                                Color.FromArgb(0, 235, 250), Color.FromArgb(0, 145, 195));
                            break;
                        case TrayIconStyle.AmberGridTriangle:
                            DrawTrianglIcon(g, volume, muted, true,
                                Color.FromArgb(252, 255, 0), Color.FromArgb(255, 156, 0));
                            break;
                        case TrayIconStyle.RedGridTriangle:
                            DrawTrianglIcon(g, volume, muted, true,
                                Color.FromArgb(255, 75, 75), Color.FromArgb(210, 0, 0));
                            break;
                        case TrayIconStyle.CyanGridTriangle:
                            DrawTrianglIcon(g, volume, muted, true,
                                Color.FromArgb(40, 225, 245), Color.FromArgb(0, 130, 185));
                            break;
                    }
                }

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    using (Icon tmp = Icon.FromHandle(hIcon))
                    {
                        return (Icon)tmp.Clone();
                    }
                }
                finally
                {
                    Native.DestroyIcon(hIcon);
                }
            }
        }

        private static void DrawSpeaker(Graphics g, Color fill, Color outline, int volume, bool muted)
        {
            volume = Math.Max(0, Math.Min(100, volume));

            using (SolidBrush accent = new SolidBrush(fill))
            using (Pen pen = new Pen(outline, 1f))
            {
                Point[] cone = { new Point(11, 11), new Point(18, 5), new Point(18, 27), new Point(11, 21) };
                g.FillRectangle(accent, 5, 11, 6, 10);
                g.FillPolygon(accent, cone);
                g.DrawRectangle(pen, 5, 11, 6, 10);
                g.DrawPolygon(pen, cone);
            }

            if (muted)
            {
                using (Pen wave = new Pen(Color.FromArgb(220, 60, 60), 2f))
                {
                    g.DrawLine(wave, 21, 9, 30, 23);
                    g.DrawLine(wave, 30, 9, 21, 23);
                }
                return;
            }

            // Sound waves appear and grow with the volume level (0 = silent, 1-33 = 1 wave,
            // 34-66 = 2 waves, 67-100 = 3 waves), so the icon moves as volume changes.
            int waves = volume == 0 ? 0 : (volume <= 33 ? 1 : (volume <= 66 ? 2 : 3));
            float t = volume / 100f;
            if (waves > 0)
            {
                using (Pen wave = new Pen(fill, 2f))
                {
                    for (int i = 0; i < waves; i++)
                    {
                        float halfH = 4.5f + i * 2.5f + t * (0.5f + i * 0.5f);
                        float tipX = 21.5f + i * 4.75f;
                        float bulge = 1.8f + i * 0.4f;
                        float left = tipX - bulge;
                        float top = 16f - halfH;
                        float bottom = 16f + halfH;
                        g.DrawBezier(wave, left, top,
                            tipX, top + halfH * 0.4f,
                            tipX, bottom - halfH * 0.4f,
                            left, bottom);
                    }
                }
            }
        }

        internal static void DrawNumberInRect(Graphics g, string text, Rectangle rect, float size,
                                             Color fill, Color outline, float outlineWidth)
        {
            using (Font font = new Font("Arial", size, FontStyle.Bold, GraphicsUnit.Pixel))
            using (GraphicsPath path = new GraphicsPath())
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                path.AddString(text, font.FontFamily, (int)font.Style, font.Size, rect, sf);

                using (Pen pen = new Pen(outline, outlineWidth))
                using (SolidBrush brush = new SolidBrush(fill))
                {
                    g.DrawPath(pen, path);
                    g.FillPath(brush, path);
                }
            }
        }

        private static void DrawHBarPercent(Graphics g, int volume, bool muted,
                                            Color trackFill, Color barFill, Color thumbColor,
                                            Color numberFill, Color numberOutline)
        {
            volume = Math.Max(0, Math.Min(100, volume));

            // Horizontal volume bar along the top.
            Rectangle track = new Rectangle(3, 4, 26, 6);
            using (SolidBrush trackBrush = new SolidBrush(trackFill))
            {
                g.FillRectangle(trackBrush, track);
            }

            int barWidth = (int)Math.Round(track.Width * volume / 100f);
            if (barWidth > 0)
            {
                Rectangle fill = new Rectangle(track.X, track.Y, barWidth, track.Height);
                using (SolidBrush fillBrush = new SolidBrush(barFill))
                {
                    g.FillRectangle(fillBrush, fill);
                }
            }

            using (Pen thumb = new Pen(thumbColor, 2f))
            {
                int x = track.X + barWidth;
                g.DrawLine(thumb, x, track.Y - 1, x, track.Bottom + 1);
            }

            // Volume percent number underneath.
            string text = volume.ToString();
            float size = text.Length >= 3 ? 14f : 18f;
            DrawNumberInRect(g, text, new Rectangle(0, 11, 32, 20), size,
                numberFill, numberOutline, 2.2f);

            if (muted) DrawMuteSlash(g, 3, 29, 29, 3);
        }

        // Pixel digit fonts for the reference-inspired taskbar icon styles.
        private static readonly string[][] Digits5x9 =
        {
            new[] { "01110", "10001", "10001", "10001", "10001", "10001", "10001", "10001", "01110" }, // 0
            new[] { "00100", "01100", "00100", "00100", "00100", "00100", "00100", "00100", "01110" }, // 1
            new[] { "01110", "10001", "00001", "00001", "00010", "00100", "01000", "10000", "11111" }, // 2
            new[] { "11110", "00001", "00001", "00001", "01110", "00001", "00001", "00001", "11110" }, // 3
            new[] { "00010", "00110", "01010", "10010", "11111", "00010", "00010", "00010", "00010" }, // 4
            new[] { "11111", "10000", "10000", "11110", "00001", "00001", "00001", "10001", "01110" }, // 5
            new[] { "00110", "01000", "10000", "11110", "10001", "10001", "10001", "10001", "01110" }, // 6
            new[] { "11111", "00001", "00010", "00010", "00100", "00100", "01000", "01000", "01000" }, // 7
            new[] { "01110", "10001", "10001", "10001", "01110", "10001", "10001", "10001", "01110" }, // 8
            new[] { "01110", "10001", "10001", "10001", "01111", "00001", "00001", "00001", "01110" }  // 9
        };

        private static readonly string[][] Digits3x5 =
        {
            new[] { "111", "101", "101", "101", "111" }, // 0
            new[] { "010", "110", "010", "010", "111" }, // 1
            new[] { "111", "001", "111", "100", "111" }, // 2
            new[] { "111", "001", "111", "001", "111" }, // 3
            new[] { "101", "101", "111", "001", "001" }, // 4
            new[] { "111", "100", "111", "001", "111" }, // 5
            new[] { "111", "100", "111", "101", "111" }, // 6
            new[] { "111", "001", "001", "010", "010" }, // 7
            new[] { "111", "101", "111", "101", "111" }, // 8
            new[] { "111", "101", "111", "001", "111" }  // 9
        };

        private static void DrawPixelNumberAt(Graphics g, string text, int x, int y, int cell, bool compact, Color color)
        {
            string[][] glyphs = compact ? Digits3x5 : Digits5x9;
            int glyphW = compact ? 3 : 5;
            int gap = cell;

            SmoothingMode old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.None;
            try
            {
                using (SolidBrush brush = new SolidBrush(color))
                {
                    for (int i = 0; i < text.Length; i++)
                    {
                        int d = text[i] - '0';
                        if (d < 0 || d > 9) continue;

                        string[] rows = glyphs[d];
                        int gx = x + i * (glyphW * cell + gap);
                        for (int row = 0; row < rows.Length; row++)
                        {
                            for (int col = 0; col < rows[row].Length; col++)
                            {
                                if (rows[row][col] == '1')
                                {
                                    g.FillRectangle(brush, gx + col * cell, y + row * cell, cell, cell);
                                }
                            }
                        }
                    }
                }
            }
            finally
            {
                g.SmoothingMode = old;
            }
        }

        private static int PixelNumberWidth(string text, int cell, bool compact)
        {
            int glyphW = compact ? 3 : 5;
            return text.Length * glyphW * cell + (text.Length - 1) * cell;
        }

        private static void DrawPixelOutlinedNumberAt(Graphics g, string text, int x, int y,
                                                      int cell, bool compact, Color digit, Color outline)
        {
            if (outline.A == 0)
            {
                DrawPixelNumberAt(g, text, x, y, cell, compact, digit);
                return;
            }

            int offset = cell >= 2 ? 2 : 1;
            DrawPixelNumberAt(g, text, x - offset, y, cell, compact, outline);
            DrawPixelNumberAt(g, text, x + offset, y, cell, compact, outline);
            DrawPixelNumberAt(g, text, x, y - offset, cell, compact, outline);
            DrawPixelNumberAt(g, text, x, y + offset, cell, compact, outline);
            DrawPixelNumberAt(g, text, x - offset, y - offset, cell, compact, outline);
            DrawPixelNumberAt(g, text, x + offset, y - offset, cell, compact, outline);
            DrawPixelNumberAt(g, text, x - offset, y + offset, cell, compact, outline);
            DrawPixelNumberAt(g, text, x + offset, y + offset, cell, compact, outline);
            DrawPixelNumberAt(g, text, x, y, cell, compact, digit);
        }

        private static void DrawPixelNumberIcon(Graphics g, int volume, bool muted,
                                                Color digit, Color outline, bool addOutline)
        {
            string text = volume.ToString();
            bool compact = text.Length >= 3;
            int cell = 2;
            int w = PixelNumberWidth(text, cell, compact);
            int h = (compact ? 5 : 9) * cell;
            int x = (32 - w) / 2;
            int y = (32 - h) / 2;

            DrawPixelOutlinedNumberAt(g, text, x, y, cell, compact, digit,
                addOutline ? outline : Color.Transparent);

            if (muted) DrawMuteSlash(g, 2, 30, 30, 2);
        }

        private static void DrawWedge(Graphics g, int volume, Color fill, Color outline, int maxHeight, float outlineWidth)
        {
            volume = Math.Max(0, Math.Min(100, volume));
            // Scale the triangle by sqrt(volume) so its visible area grows linearly with volume.
            double scale = Math.Sqrt(volume / 100.0);
            int w = (int)Math.Round(32 * scale);
            int h = (int)Math.Round(maxHeight * scale);
            if (w <= 0 || h <= 0) return;

            Point[] triangle = { new Point(32, 32 - h), new Point(32, 32), new Point(32 - w, 32) };
            using (SolidBrush brush = new SolidBrush(fill))
            {
                g.FillPolygon(brush, triangle);
            }

            if (outlineWidth > 0)
            {
                using (Pen pen = new Pen(outline, outlineWidth))
                {
                    g.DrawPolygon(pen, triangle);
                }
            }
        }

        private static void DrawBoldWedgeIcon(Graphics g, int volume, bool muted,
                                              Color digit, Color digitOutline,
                                              Color wedgeFill, Color wedgeOutline)
        {
            string text = volume.ToString();
            float size = text.Length >= 3 ? 14f : 19f;
            DrawNumberInRect(g, text, new Rectangle(0, 0, 32, 20), size, digit, digitOutline, 1.6f);

            DrawWedge(g, volume, wedgeFill, wedgeOutline, 26, 1.5f);
            if (muted) DrawMuteSlash(g, 2, 30, 30, 2);
        }

        private static void DrawPixelWedgeIcon(Graphics g, int volume, bool muted,
                                               Color digit, Color digitOutline,
                                               Color wedgeFill, Color wedgeOutline, int wedgeHeight)
        {
            // Small number in the top-left; the wedge underneath grows with volume.
            DrawPixelOutlinedNumberAt(g, volume.ToString(), 2, 2, 2, true, digit, digitOutline);
            DrawWedge(g, volume, wedgeFill, wedgeOutline, wedgeHeight, 1.5f);

            if (muted) DrawMuteSlash(g, 2, 30, 30, 2);
        }

        private static void DrawRing(Graphics g, Rectangle ring,
                                     float trackWidth, float mainWidth, float shineWidth,
                                     Color trackColor, Color mainColor, Color shineColor,
                                     int volume, bool muted)
        {
            using (Pen track = new Pen(trackColor, trackWidth))
            {
                g.DrawEllipse(track, ring);
            }

            float sweep = 360f * Math.Max(0, Math.Min(100, volume)) / 100f;
            if (sweep > 0f)
            {
                using (Pen main = new Pen(mainColor, mainWidth))
                using (Pen shine = new Pen(shineColor, shineWidth))
                {
                    g.DrawArc(main, ring, -90f, sweep);
                    g.DrawArc(shine, ring, -90f, sweep);
                }
            }

            if (muted)
            {
                using (Pen slash = new Pen(Color.FromArgb(220, 50, 50), 3f))
                {
                    g.DrawLine(slash, 9, 23, 23, 9);
                }
            }
        }

        private static void DrawRingIcon(Graphics g, int volume, bool muted,
                                         Color trackColor, Color mainColor, Color shineColor)
        {
            DrawRing(g, new Rectangle(4, 4, 24, 24), 3f, 4.5f, 1.5f,
                trackColor, mainColor, shineColor, volume, muted);
        }

        private static void DrawRingNumberIcon(Graphics g, int volume, bool muted,
                                               Color trackColor, Color mainColor, Color shineColor,
                                               Color digit, Color digitOutline)
        {
            DrawRing(g, new Rectangle(2, 2, 28, 28), 2.5f, 3.5f, 1f,
                trackColor, mainColor, shineColor, volume, muted);

            string text = volume.ToString();
            bool compact = true;
            int cell = text.Length >= 3 ? 1 : 2;
            int w = PixelNumberWidth(text, cell, compact);
            int h = 5 * cell;
            int x = (32 - w) / 2;
            int y = (32 - h) / 2;
            DrawPixelOutlinedNumberAt(g, text, x, y, cell, compact, digit, digitOutline);
        }

        // Original GDI+ interpretations of the requested Volume2-style tray icons.

        private static Color Blend(Color a, Color b, float t)
        {
            t = Math.Max(0f, Math.Min(1f, t));
            return Color.FromArgb(
                (int)Math.Round(a.R + (b.R - a.R) * t),
                (int)Math.Round(a.G + (b.G - a.G) * t),
                (int)Math.Round(a.B + (b.B - a.B) * t));
        }

        private static void DrawClassicIcon(Graphics g, int volume, bool muted)
        {
            volume = Math.Max(0, Math.Min(100, volume));
            SmoothingMode old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.None;
            try
            {
                // Beveled dark square with cut corners.
                Point[] outer =
                {
                    new Point(3, 0), new Point(29, 0), new Point(32, 3), new Point(32, 29),
                    new Point(29, 32), new Point(3, 32), new Point(0, 29), new Point(0, 3)
                };
                using (SolidBrush black = new SolidBrush(Color.FromArgb(0, 0, 0)))
                using (SolidBrush light = new SolidBrush(Color.FromArgb(105, 105, 105)))
                using (SolidBrush dark = new SolidBrush(Color.FromArgb(43, 43, 43)))
                using (LinearGradientBrush face = new LinearGradientBrush(
                    new Point(4, 4), new Point(28, 28),
                    Color.FromArgb(80, 80, 80), Color.FromArgb(35, 35, 35)))
                {
                    g.FillPolygon(black, outer);
                    g.FillRectangle(light, 2, 2, 28, 2);
                    g.FillRectangle(light, 2, 2, 2, 28);
                    g.FillRectangle(dark, 2, 28, 28, 2);
                    g.FillRectangle(dark, 28, 2, 2, 28);
                    g.FillRectangle(face, 4, 4, 24, 24);
                }

                // Bright cyan fill rising from the bottom.
                int fillH = (int)Math.Round(24 * volume / 100f);
                if (fillH > 0)
                {
                    using (LinearGradientBrush cyan = new LinearGradientBrush(
                        new Point(16, 28 - fillH), new Point(16, 28),
                        Color.FromArgb(6, 255, 255), Color.FromArgb(0, 183, 220)))
                    {
                        g.FillRectangle(cyan, 4, 28 - fillH, 24, fillH);
                    }
                }

                if (muted)
                {
                    // Large red mute cross over the icon.
                    using (Pen outerCross = new Pen(Color.FromArgb(128, 0, 0), 7f))
                    using (Pen innerCross = new Pen(Color.FromArgb(255, 40, 40), 3f))
                    {
                        g.DrawLine(outerCross, 7, 7, 25, 25);
                        g.DrawLine(outerCross, 25, 7, 7, 25);
                        g.DrawLine(innerCross, 7, 7, 25, 25);
                        g.DrawLine(innerCross, 25, 7, 7, 25);
                    }
                }
            }
            finally
            {
                g.SmoothingMode = old;
            }
        }

        private static void DrawDigitsContrast2Icon(Graphics g, int volume, bool muted)
        {
            // Low wedge base with black outline and white highlight.
            Point[] wedge =
            {
                new Point(3, 30), new Point(26, 30), new Point(28, 28),
                new Point(28, 22), new Point(26, 21)
            };
            using (LinearGradientBrush baseBrush = new LinearGradientBrush(
                new Point(3, 22), new Point(26, 31),
                Color.FromArgb(255, 255, 255), Color.FromArgb(127, 127, 127)))
            using (Pen outline = new Pen(Color.FromArgb(0, 0, 0), 1.6f))
            {
                g.FillPolygon(baseBrush, wedge);
                g.DrawPolygon(outline, wedge);
            }

            // High-contrast bold digits: white fill, black outline (light red when muted).
            string text = volume.ToString();
            float size = text.Length >= 3 ? 15f : 22f;
            DrawNumberInRect(g, text, new Rectangle(0, 0, 32, 25), size,
                muted ? Color.FromArgb(255, 103, 103) : Color.White,
                Color.FromArgb(0, 0, 0), 2.6f);
        }

        private static void DrawCornerDialIcon(Graphics g, int volume, bool muted,
            Color backColor, Color fillStart, Color fillEnd, Color numberColor)
        {
            DrawCornerDialInto(g, new RectangleF(0, 0, 32, 32), volume, muted,
                backColor, fillStart, fillEnd, numberColor);
        }

        /// <summary>
        /// Draws the Corner Dial into any sub-rectangle of a 32x32 icon, so the
        /// combined styles can squeeze it beside a battery bar.
        /// </summary>
        internal static void DrawCornerDialInto(Graphics g, RectangleF box, int volume, bool muted,
            Color backColor, Color fillStart, Color fillEnd, Color numberColor, bool drawNumber = true)
        {
            volume = Math.Max(0, Math.Min(100, volume));
            GraphicsState saved = g.Save();
            try
            {
                g.TranslateTransform(box.X, box.Y);
                g.ScaleTransform(box.Width / 32f, box.Height / 32f);

                // Colored triangle in the bottom-right corner.
                Point[] triangle = { new Point(0, 32), new Point(32, 14), new Point(32, 32) };
                using (SolidBrush back = new SolidBrush(backColor))
                {
                    g.FillPolygon(back, triangle);
                }

                // Bright fill sweeping from left to right with volume.
                int fillW = (int)Math.Round(32 * volume / 100f);
                if (fillW > 0)
                {
                    using (GraphicsPath clip = new GraphicsPath())
                    {
                        clip.AddPolygon(triangle);
                        GraphicsState clipState = g.Save();
                        try
                        {
                            g.SetClip(clip);
                            using (LinearGradientBrush fill = new LinearGradientBrush(
                                new Point(0, 14), new Point(32, 32), fillStart, fillEnd))
                            {
                                g.FillRectangle(fill, 0, 0, fillW, 32);
                            }
                        }
                        finally
                        {
                            g.Restore(clipState);
                        }
                    }
                }

                if (drawNumber)
                    DrawCornerDialNumber(g, volume, new RectangleF(0, 0, 32, 21),
                        numberColor, backColor);

                if (muted)
                {
                    using (Pen mutePen = new Pen(Color.FromArgb(229, 61, 33), 3f))
                    {
                        g.DrawEllipse(mutePen, 2, 20, 10, 10);
                        g.DrawLine(mutePen, 4.5f, 27.5f, 9.5f, 22.5f);
                    }
                }
            }
            finally
            {
                g.Restore(saved);
            }
        }

        /// <summary>
        /// Draws the Corner Dial's volume number at its original full size,
        /// without the horizontal squeeze used for combined icons.
        /// </summary>
        internal static void DrawCornerDialNumber(Graphics g, int volume, RectangleF box,
            Color numberColor, Color outlineColor)
        {
            string text = Math.Max(0, Math.Min(100, volume)).ToString();
            float size = text.Length >= 3 ? 14f : 19f;
            DrawNumberInRect(g, text, Rectangle.Round(box), size,
                numberColor, outlineColor, 2f);
        }

        private static void DrawVolumeControl2Icon(Graphics g, int volume, bool muted)
        {
            volume = Math.Max(0, Math.Min(100, volume));
            SmoothingMode old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.None;
            try
            {
                // Cyan volume fill rising from the bottom, clipped to the square body.
                int rows = (int)Math.Round(16 * volume / 100f);
                if (rows > 0)
                {
                    using (SolidBrush cyan = new SolidBrush(Color.FromArgb(0, 235, 250)))
                    {
                        g.FillRectangle(cyan, 0, 32 - rows * 2, 30, rows * 2);
                    }
                }

                // Static black speaker grille and frame.
                using (SolidBrush black = new SolidBrush(Color.FromArgb(0, 0, 0)))
                {
                    g.FillRectangle(black, 30, 2, 2, 28);
                    for (int i = 0; i < 4; i++)
                    {
                        g.FillRectangle(black, 6 + i * 2, 2 + i * 4, 16 - i * 2, 2);
                    }
                    g.FillRectangle(black, 10, 18, 2, 10);
                    g.FillRectangle(black, 6, 18, 4, 2);
                    for (int y = 22; y <= 26; y += 4)
                    {
                        g.FillRectangle(black, 2, y, 2, 2);
                        g.FillRectangle(black, 6, y, 2, 2);
                    }
                    g.FillRectangle(black, 14, 18, 8, 2);
                    g.FillRectangle(black, 16, 22, 6, 2);
                    g.FillRectangle(black, 18, 26, 4, 2);
                }
            }
            finally
            {
                g.SmoothingMode = old;
            }

            if (muted) DrawMuteSlash(g, 2, 30, 30, 2);
        }

        private static void DrawLedBlocks(Graphics g, int volume, bool muted, int[,] order, int count)
        {
            volume = Math.Max(0, Math.Min(100, volume));
            int lit = muted ? 0 : (int)Math.Round(count * volume / 100f);

            Color[] main =
            {
                Color.FromArgb(2, 190, 202),
                Color.FromArgb(134, 204, 3),
                Color.FromArgb(219, 206, 2),
                Color.FromArgb(221, 2, 2)
            };
            Color[] light =
            {
                Color.FromArgb(148, 239, 241),
                Color.FromArgb(208, 242, 153),
                Color.FromArgb(247, 242, 150),
                Color.FromArgb(248, 154, 154)
            };

            SmoothingMode old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.None;
            try
            {
                using (SolidBrush offTop = new SolidBrush(Color.FromArgb(85, 85, 85)))
                using (SolidBrush offBottom = new SolidBrush(Color.FromArgb(69, 69, 69)))
                {
                    for (int i = 0; i < count; i++)
                    {
                        int x = order[i, 0];
                        int y = order[i, 1];
                        if (i >= lit)
                        {
                            g.FillRectangle(offTop, x, y, 6, 2);
                            g.FillRectangle(offBottom, x, y + 2, 6, 2);
                            continue;
                        }

                        float pos = count <= 1 ? 3f : (i / (float)(count - 1)) * 3f;
                        int stop = Math.Min(2, (int)pos);
                        float t = pos - stop;
                        using (SolidBrush top = new SolidBrush(Blend(light[stop], light[stop + 1], t)))
                        using (SolidBrush bottom = new SolidBrush(Blend(main[stop], main[stop + 1], t)))
                        {
                            g.FillRectangle(top, x, y, 6, 2);
                            g.FillRectangle(bottom, x, y + 2, 6, 2);
                        }
                    }
                }
            }
            finally
            {
                g.SmoothingMode = old;
            }
        }

        private static readonly int[,] ZeroBlockOrder = BuildZeroBlockOrder();
        private static readonly int[,] Zero2BlockOrder = BuildZero2BlockOrder();

        // 3 columns x 5 rows of 6x4 LED blocks, filled bottom-up, left to right.
        private static int[,] BuildZeroBlockOrder()
        {
            int[,] order = new int[15, 2];
            int n = 0;
            for (int row = 4; row >= 0; row--)
            {
                for (int col = 0; col < 3; col++)
                {
                    order[n, 0] = 4 + col * 8;
                    order[n, 1] = 2 + row * 6;
                    n++;
                }
            }
            return order;
        }

        // Right-aligned staircase of 14 LED blocks (4 + 4 + 3 + 2 + 1).
        private static int[,] BuildZero2BlockOrder()
        {
            int[,] order = new int[14, 2];
            int n = 0;
            for (int row = 4; row >= 0; row--)
            {
                int startCol = Math.Max(0, 3 - row);
                for (int col = startCol; col < 4; col++)
                {
                    order[n, 0] = 2 + col * 8;
                    order[n, 1] = 2 + row * 6;
                    n++;
                }
            }
            return order;
        }

        private static void DrawZeroIcon(Graphics g, int volume, bool muted)
        {
            DrawLedBlocks(g, volume, muted, ZeroBlockOrder, 15);
        }

        private static void DrawZero2Icon(Graphics g, int volume, bool muted)
        {
            DrawLedBlocks(g, volume, muted, Zero2BlockOrder, 14);
        }

        private static void AddFineGrain(Graphics g, int strength)
        {
            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    int h = (x * 131 + y * 59 + x * y * 23 + 17) & 255;
                    if (h % 5 != 0) continue;
                    int c = (h % 2 == 0) ? 255 : 0;
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(strength, c, c, c)))
                    {
                        g.FillRectangle(b, x, y, 1, 1);
                    }
                }
            }
        }

        private static GraphicsPath RingSegment(float cx, float cy, float innerR, float outerR, float startDeg, float sweepDeg)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(cx - outerR, cy - outerR, outerR * 2, outerR * 2, startDeg, sweepDeg);
            path.AddArc(cx - innerR, cy - innerR, innerR * 2, innerR * 2, startDeg + sweepDeg, -sweepDeg);
            path.CloseFigure();
            return path;
        }

        private static void DrawGaugeIcon(Graphics g, int volume, bool muted, bool slim, bool blue)
        {
            volume = Math.Max(0, Math.Min(100, volume));

            // Transparent original GDI+ interpretation of the G0..G10 / H0..H10
            // picture sequences: a smooth anti-aliased segmented gauge sweeping
            // clockwise in ten steps from about 1 o'clock to 11 o'clock.
            // G is a bright white band; H is a slimmer blue band.
            int litSteps = muted ? 0 : (int)Math.Round(volume / 10.0);
            if (litSteps <= 0)
            {
                if (muted) DrawMuteSlash(g, 4, 28, 28, 4);
                return;
            }

            const float startDeg = -65f;
            const float stepDeg = 30f;
            const float cx = 16f;
            const float cy = 16f;
            float outerR = slim ? 13.6f : 14.8f;
            float innerR = slim ? 8.0f : 6.6f;
            float segStart = 2.0f;
            float sweep = stepDeg - 4.0f;

            SmoothingMode old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            try
            {
                using (GraphicsPath allLit = new GraphicsPath())
                {
                    for (int k = 0; k < litSteps; k++)
                    {
                        float a0 = startDeg + k * stepDeg + segStart;
                        using (GraphicsPath seg = RingSegment(cx, cy, innerR, outerR, a0, sweep))
                        {
                            allLit.AddPath(seg, false);

                            Color main = blue
                                ? Color.FromArgb(255, 48, 155, 255)
                                : Color.FromArgb(255, 236, 236, 242);
                            using (SolidBrush b = new SolidBrush(main))
                                g.FillPath(b, seg);

                            using (Pen innerPen = new Pen(
                                blue ? Color.FromArgb(255, 26, 100, 185) : Color.FromArgb(255, 118, 118, 126),
                                slim ? 1.3f : 1.6f))
                            {
                                g.DrawArc(innerPen, cx - innerR, cy - innerR, innerR * 2, innerR * 2, a0, sweep);
                            }
                            using (Pen outerPen = new Pen(
                                blue ? Color.FromArgb(255, 35, 115, 205) : Color.FromArgb(255, 152, 152, 160), 1.2f))
                            {
                                g.DrawArc(outerPen, cx - outerR, cy - outerR, outerR * 2, outerR * 2, a0, sweep);
                            }
                            float midR = (innerR + outerR) * 0.5f;
                            using (Pen hi = new Pen(
                                blue ? Color.FromArgb(95, 175, 225, 255) : Color.FromArgb(90, 255, 255, 255), 1.0f))
                            {
                                g.DrawArc(hi, cx - midR, cy - midR, midR * 2, midR * 2, a0 + 1f, Math.Max(1f, sweep - 2f));
                            }
                        }
                    }

                    g.SetClip(allLit);
                    AddFineGrain(g, blue ? 12 : 18);
                    g.ResetClip();
                }
            }
            finally
            {
                g.SmoothingMode = old;
            }

            if (muted) DrawMuteSlash(g, 4, 28, 28, 4);
        }

        private static void FillRgbCell(Graphics g, int x, int y, int r, int gr, int b)
        {
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(255, r, gr, b)))
            {
                g.FillRectangle(brush, x * 2, y * 2, 2, 2);
            }
        }

        private static void DrawDIcon(Graphics g, int volume, bool muted)
        {
            volume = Math.Max(0, Math.Min(100, volume));

            // Transparent original GDI+ interpretation of the D1..D3 picture
            // sequence: a smooth blue-outlined speaker whose cone fills with
            // cyan from the bottom up for every volume percent, with two
            // anti-aliased sound-wave arcs that brighten with volume.
            SmoothingMode old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            try
            {
                using (GraphicsPath cone = new GraphicsPath())
                {
                    cone.AddPolygon(new[]
                    {
                        new PointF(2f, 10f), new PointF(18f, 2f),
                        new PointF(18f, 30f), new PointF(2f, 22f)
                    });
                    cone.CloseFigure();

                    using (SolidBrush bar = new SolidBrush(Color.FromArgb(255, 14, 118, 171)))
                        g.FillRectangle(bar, 0f, 10f, 2.4f, 12f);

                    if (!muted && volume > 0)
                    {
                        float top = (float)(30.0 - 28.0 * volume / 100.0);
                        using (GraphicsPath inner = new GraphicsPath())
                        {
                            inner.AddPolygon(new[]
                            {
                                new PointF(3.2f, 11.2f), new PointF(17.2f, 3.6f),
                                new PointF(17.2f, 28.4f), new PointF(3.2f, 20.8f)
                            });
                            inner.CloseFigure();
                            g.SetClip(inner);
                            using (LinearGradientBrush fill = new LinearGradientBrush(
                                new PointF(0f, top), new PointF(0f, 30f),
                                Color.FromArgb(255, 38, 186, 244),
                                Color.FromArgb(255, 24, 148, 214)))
                            {
                                g.FillRectangle(fill, 0f, top, 32f, 32f - top);
                            }
                            using (Pen surface = new Pen(Color.FromArgb(170, 120, 226, 255), 1.1f))
                                g.DrawLine(surface, 0f, top, 20f, top);
                            g.ResetClip();
                        }
                    }

                    using (Pen outline = new Pen(Color.FromArgb(255, 18, 108, 155), 2.0f))
                        g.DrawPath(outline, cone);
                }

                using (SolidBrush divider = new SolidBrush(Color.FromArgb(255, 16, 102, 148)))
                    g.FillRectangle(divider, 18.2f, 0f, 1.8f, 32f);
                using (Pen edge = new Pen(Color.FromArgb(255, 28, 130, 180), 0.7f))
                    g.DrawLine(edge, 18.4f, 0f, 18.4f, 32f);

                int wave = muted ? 85 : 85 + (int)Math.Round(170 * Math.Min(1.0, volume / 30.0));
                using (Pen arc1 = new Pen(Color.FromArgb(255, wave, wave, wave), 1.9f))
                {
                    arc1.StartCap = LineCap.Round;
                    arc1.EndCap = LineCap.Round;
                    g.DrawArc(arc1, 17f, 5f, 10f, 22f, -52f, 104f);
                }
                int wave2 = Math.Max(85, wave - 22);
                using (Pen arc2 = new Pen(Color.FromArgb(255, wave2, wave2, wave2), 1.7f))
                {
                    arc2.StartCap = LineCap.Round;
                    arc2.EndCap = LineCap.Round;
                    g.DrawArc(arc2, 24f, 10f, 8f, 12f, -55f, 110f);
                }

            }
            finally
            {
                g.SmoothingMode = old;
            }

            if (muted) DrawMuteSlash(g, 4, 28, 28, 4);
        }

        private static void DrawMetroTestIcon(Graphics g, int volume, bool muted)
        {
            volume = Math.Max(0, Math.Min(100, volume));

            // Transparent original GDI+ interpretation of the Metro [Test] theme:
            // a cyan speaker silhouette that fills continuously from bottom to top,
            // turning solid red when muted.
            using (GraphicsPath speaker = new GraphicsPath())
            {
                speaker.AddPolygon(new[]
                {
                    new PointF(4f, 10f), new PointF(8f, 10f), new PointF(22f, 2f),
                    new PointF(22f, 30f), new PointF(8f, 22f), new PointF(4f, 22f)
                });
                speaker.CloseFigure();

                SmoothingMode old = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                try
                {
                    if (muted)
                    {
                        using (SolidBrush b = new SolidBrush(Color.FromArgb(255, 199, 16, 16)))
                            g.FillPath(b, speaker);
                        using (Pen p = new Pen(Color.FromArgb(255, 169, 14, 14), 2.2f))
                            g.DrawPath(p, speaker);
                    }
                    else
                    {
                        if (volume > 0)
                        {
                            float top = (float)(30.0 - 28.0 * volume / 100.0);
                            g.SetClip(speaker);
                            using (SolidBrush fill = new SolidBrush(Color.FromArgb(255, 0, 225, 245)))
                            {
                                g.FillRectangle(fill, 0f, top, 32f, 32f - top);
                            }
                            g.ResetClip();
                        }
                        using (Pen p = new Pen(Color.FromArgb(255, 0, 145, 168), 2.2f))
                            g.DrawPath(p, speaker);
                    }
                }
                finally
                {
                    g.SmoothingMode = old;
                }
            }
        }

        private static void DrawTrianglIcon(Graphics g, int volume, bool muted, bool grid,
            Color bright, Color dark)
        {
            volume = Math.Max(0, Math.Min(100, volume));

            // Transparent original GDI+ interpretation of the Triangl and
            // Triangl [Update] themes: a 16x16 black-outlined right triangle
            // whose two-tone striped fill grows from the bottom left.
            SmoothingMode old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.None;
            try
            {
                int n = Math.Min(15, (int)Math.Floor(15.0 * volume / 100.0 + 0.75));
                for (int y = 0; y <= 15; y++)
                {
                    for (int x = 0; x <= 15; x++)
                    {
                        bool diagonal = x + y == 14;
                        bool border = diagonal || x == 15 || y == 15;
                        bool stripe = grid && x % 3 == 0;
                        if (border || (stripe && x + y >= 14))
                        {
                            FillRgbCell(g, x, y, 0, 0, 0);
                            continue;
                        }
                        if (x + y < 15 || x > 14 || y > 14) continue;
                        if (muted || x >= n || y < 16 - n) continue;

                        Color c = grid
                            ? (x % 3 == 1 ? dark : bright)
                            : (x % 2 == 0 ? bright : dark);
                        FillRgbCell(g, x, y, c.R, c.G, c.B);
                    }
                }

                if (muted) DrawTrianglMute(g, grid);
            }
            finally
            {
                g.SmoothingMode = old;
            }
        }

        private static void DrawTrianglMute(Graphics g, bool grid)
        {
            // Red boxed X over the lower-right corner of the triangle.
            int red = grid ? 222 : 255;
            for (int y = 7; y <= 15; y++)
            {
                for (int x = 7; x <= 15; x++)
                {
                    bool box = x == 7 || x == 15 || y == 7 || y == 15;
                    bool cross = x == y || x + y == 22;
                    if (box || cross)
                        FillRgbCell(g, x, y, red, 0, 0);
                }
            }

            if (grid)
            {
                // Small white X centered inside the red one.
                for (int y = 9; y <= 14; y++)
                {
                    for (int x = 9; x <= 14; x++)
                    {
                        if (x == y || x + y == 23)
                            FillRgbCell(g, x, y, 255, 255, 255);
                    }
                }
            }
        }

        private static void DrawMuteSlash(Graphics g, int x1, int y1, int x2, int y2)
        {
            using (Pen slash = new Pen(Color.FromArgb(220, 50, 50), 2.4f))
            {
                g.DrawLine(slash, x1, y1, x2, y2);
            }
        }

        internal static class Native
        {
            [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
            public static extern bool DestroyIcon(IntPtr hIcon);
        }
    }
}
