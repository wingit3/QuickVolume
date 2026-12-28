using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QuickVolume.Audio;

namespace QuickVolume
{
    internal sealed class VolumePopup : Form
    {
        private enum Zone { None, Volume, Balance, Left, Center, Right, Mute, Mixer }

        private bool _syncing;
        private bool _draggingVolume;
        private bool _draggingBalance;
        private Zone _hoverZone = Zone.None;
        private int _volume = 100;
        private int _balance;
        private bool _muted;
        private int? _batteryPercent;
        private VolumeSkin _skin;

        // Classic layout: 50px taller so the battery readout and centred
        // speaker sign fit above the volume slider with the same spacing as
        // the Long skins.
        private const int ClassicWidth = 87;
        private const int ClassicHeight = 266;
        private const int ClassicTopOffset = 50;
        private const int ClassicVolumeTickLeft = 26;
        private const int ClassicVolumeTickRight = 57;
        private const int ClassicVolumeTickTop = 22 + ClassicTopOffset;    // 100%
        private const int ClassicVolumeTickBottom = 99 + ClassicTopOffset; // 0%
        private const int ClassicVolumeThumbSize = 12;
        private const int ClassicBalanceLeft = 19;
        private const int ClassicBalanceCenter = 43;
        private const int ClassicBalanceRight = 67;
        private const int ClassicBalanceThumbWidth = 12;
        private const int ClassicBalanceThumbHeight = 21;

        // Tall speaker layout (inspired by reference images).
        private const int TallWidth = 92;
        private const int TallHeight = 320;
        private const int TallVolumeTickLeft = 26;
        private const int TallVolumeTickRight = 62;
        private const int TallVolumeTickTop = 72;     // 100%
        private const int TallVolumeTickBottom = 206; // 0%
        private const int TallVolumeThumbWidth = 20;
        private const int TallVolumeThumbHeight = 10;
        private const int TallBalanceLeft = 20;
        private const int TallBalanceCenter = 46;
        private const int TallBalanceRight = 72;
        private const int TallBalanceThumbWidth = 12;
        private const int TallBalanceThumbHeight = 18;

        public event EventHandler OpenMixerRequested;

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                // A plain FormBorderStyle.None window is clamped by Windows to the system's
                // minimum top-level width (136 px here), leaving an empty strip on the right.
                // A true WS_POPUP tool window keeps the exact client size.
                cp.Style &= ~0x00040000; // WS_THICKFRAME
                cp.Style &= ~0x00C00000; // WS_CAPTION
                cp.Style |= unchecked((int)0x80000000); // WS_POPUP
                cp.ExStyle |= 0x00000080; // WS_EX_TOOLWINDOW
                cp.ExStyle &= ~0x00000100; // WS_EX_CLIENTEDGE
                return cp;
            }
        }

        public VolumePopup()
        {
            Text = "QuickVolume";
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            _skin = SkinCatalog.Get(AppSettings.Skin);
            ApplyLayoutSize();
            DoubleBuffered = true;

            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);

            MouseDown += PopupMouseDown;
            MouseMove += PopupMouseMove;
            MouseUp += PopupMouseUp;
            MouseDoubleClick += delegate
            {
                EventHandler handler = OpenMixerRequested;
                if (handler != null) handler(this, EventArgs.Empty);
            };
            Deactivate += delegate { Hide(); };
        }

        public void ApplySkin(VolumeSkin skin)
        {
            _skin = skin ?? SkinCatalog.All[0];
            ApplyLayoutSize();
            Invalidate();
        }

        /// <summary>Shows the active output device's battery level at the top of every skin.</summary>
        public void SetBatteryInfo(int? batteryPercent)
        {
            if (_batteryPercent == batteryPercent) return;
            _batteryPercent = batteryPercent;
            Invalidate();
        }

        private void ApplyLayoutSize()
        {
            ClientSize = IsTall ? new Size(TallWidth, TallHeight) : new Size(ClassicWidth, ClassicHeight);
            BackColor = _skin.Panel;
        }

        private bool IsTall { get { return _skin.Layout == SkinLayout.TallSpeaker; } }

        public void SyncFromAudio()
        {
            if (_syncing) return;
            _syncing = true;
            try
            {
                _volume = Clamp((int)Math.Round(AudioEndpoint.GetMasterVolume() * 100), 0, 100);
                _balance = Clamp((int)Math.Round(AudioEndpoint.GetBalance() * 100), -100, 100);
                _muted = AudioEndpoint.GetMute();
            }
            catch { }
            finally
            {
                _syncing = false;
                Invalidate();
            }
        }

        private void ApplyVolume()
        {
            if (_syncing) return;
            try
            {
                AudioEndpoint.SetMasterVolume(_volume / 100f);
                AudioEndpoint.SetBalance(_balance / 100f);
            }
            catch { }
            Invalidate();
        }

        private void ApplyBalance(int value)
        {
            _balance = Clamp(value, -100, 100);
            if (_syncing) return;
            try { AudioEndpoint.SetBalance(_balance / 100f); }
            catch { }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            using (GraphicsPath panelPath = RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 5))
            using (Pen border = new Pen(_skin.Border, 2f))
            {
                g.DrawPath(border, panelPath);
            }

            DrawBatteryHeader(g);
            DrawSpeakerIcon(g);

            DrawVolumeSlider(g);
            DrawBalanceSlider(g);
            DrawBalanceLabels(g);
            DrawMute(g);
            DrawMixer(g);
        }

        /// <summary>
        /// Small battery glyph + percentage at the top of the popup. Hidden when
        /// Windows does not report a battery, so skins stay unchanged on wired PCs.
        /// </summary>
        private void DrawBatteryHeader(Graphics g)
        {
            if (!_batteryPercent.HasValue) return;
            int value = Clamp(_batteryPercent.Value, 0, 100);
            Color color = value <= 20
                ? Color.FromArgb(240, 75, 75)
                : (value <= 30 ? Color.FromArgb(230, 160, 35) : _skin.Text);

            using (Font font = new Font("Tahoma", 8.5f, FontStyle.Bold))
            using (SolidBrush brush = new SolidBrush(color))
            using (Pen outline = new Pen(color, 1.2f))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Near;
                sf.LineAlignment = StringAlignment.Center;

                string text = value + "%";
                float glyphW = 14f;
                float textW = g.MeasureString(text, font).Width;
                float left = (Width - (glyphW + 3f + textW)) / 2f;
                float top = IsTall ? 3f : 2f;

                g.DrawRectangle(outline, left, top + 2f, 10f, 7f);
                g.FillRectangle(brush, left + 10f, top + 4f, 2f, 3f);
                float fillW = 8f * value / 100f;
                if (fillW > 0.4f) g.FillRectangle(brush, left + 1f, top + 3f, fillW, 5f);
                g.DrawString(text, font, brush, new RectangleF(left + glyphW + 3f, top, textW + 4f, 12f), sf);
            }
        }

        private void DrawSpeakerIcon(Graphics g)
        {
            // Centred near the top of every skin, between the battery readout
            // and the volume slider (Classic skins reserve 50px at the top).
            float cx = Width / 2f;
            float cy = 34f;
            float s = 1f;
            Color c = _muted ? Color.FromArgb(150, _skin.Text) : _skin.Text;

            using (SolidBrush body = new SolidBrush(c))
            using (Pen pen = new Pen(c, 2f))
            {
                PointF[] cone = {
                    new PointF(cx - 10 * s, cy - 4 * s),
                    new PointF(cx - 3 * s, cy - 4 * s),
                    new PointF(cx + 5 * s, cy - 11 * s),
                    new PointF(cx + 5 * s, cy + 11 * s),
                    new PointF(cx - 3 * s, cy + 4 * s),
                    new PointF(cx - 10 * s, cy + 4 * s)
                };
                g.FillPolygon(body, cone);

                if (_muted)
                {
                    g.DrawLine(pen, cx + 10 * s, cy - 6 * s, cx + 20 * s, cy + 6 * s);
                    g.DrawLine(pen, cx + 20 * s, cy - 6 * s, cx + 10 * s, cy + 6 * s);
                }
                else
                {
                    using (GraphicsPath w1 = new GraphicsPath())
                    using (GraphicsPath w2 = new GraphicsPath())
                    {
                        w1.AddArc(cx + 4 * s, cy - 7 * s, 10 * s, 14 * s, -45, 90);
                        w2.AddArc(cx + 9 * s, cy - 12 * s, 16 * s, 24 * s, -45, 90);
                        g.DrawPath(pen, w1);
                        g.DrawPath(pen, w2);
                    }
                }
            }
        }

        private void DrawVolumeSlider(Graphics g)
        {
            Rectangle track = VolumeTrackRect;
            using (SolidBrush brush = new SolidBrush(_skin.Track))
            using (Pen highlight = new Pen(_skin.TrackHighlight))
            {
                g.FillRectangle(brush, track);
                g.DrawLine(highlight, track.X, track.Top, track.X, track.Bottom - 1);
            }

            // Filled portion (gives the blue-bar feel seen in the reference images).
            int thumbY = VolumeToY(_volume);
            Rectangle fill = new Rectangle(track.X, thumbY, track.Width, track.Bottom - thumbY);
            if (fill.Height > 0)
            {
                using (LinearGradientBrush fillBrush = new LinearGradientBrush(
                    track, _skin.ThumbTop, _skin.ThumbBottom, LinearGradientMode.Vertical))
                {
                    g.FillRectangle(fillBrush, fill);
                }
            }

            using (Pen tick = new Pen(_skin.Tick))
            {
                for (int i = 0; i <= 10; i++)
                {
                    int y = VolumeTickY(i * 10);
                    g.DrawLine(tick, VolumeTickLeft, y, VolumeTickLeft + 3, y);
                    g.DrawLine(tick, VolumeTickRight, y, VolumeTickRight + 3, y);
                }
            }

            Rectangle thumb = IsTall
                ? new Rectangle(track.Left - 6, thumbY - TallVolumeThumbHeight / 2, TallVolumeThumbWidth, TallVolumeThumbHeight)
                : new Rectangle(42 - ClassicVolumeThumbSize / 2, thumbY - ClassicVolumeThumbSize / 2, ClassicVolumeThumbSize, ClassicVolumeThumbSize);
            DrawThumb(g, thumb);
        }

        private void DrawBalanceSlider(Graphics g)
        {
            Rectangle track = BalanceTrackRect;
            using (SolidBrush brush = new SolidBrush(_skin.Track))
            using (Pen highlight = new Pen(_skin.TrackHighlight))
            {
                g.FillRectangle(brush, track);
                g.DrawLine(highlight, track.X, track.Y, track.Right - 1, track.Y);
            }

            using (Pen tick = new Pen(_skin.Tick))
            {
                int[] marks = { BalanceTickLeft, (BalanceTickLeft + BalanceTickCenter) / 2, BalanceTickCenter, (BalanceTickCenter + BalanceTickRight) / 2, BalanceTickRight };
                int top = track.Top - (IsTall ? 10 : 14);
                int top2 = track.Top - (IsTall ? 7 : 11);
                int bot = track.Bottom + (IsTall ? 7 : 10);
                int bot2 = track.Bottom + (IsTall ? 10 : 13);
                foreach (int x in marks)
                {
                    g.DrawLine(tick, x, top, x, top2);
                    g.DrawLine(tick, x, bot, x, bot2);
                }
            }

            int centerX = BalanceToX(_balance);
            int thumbW = IsTall ? TallBalanceThumbWidth : ClassicBalanceThumbWidth;
            int thumbH = IsTall ? TallBalanceThumbHeight : ClassicBalanceThumbHeight;
            Rectangle thumb = new Rectangle(centerX - thumbW / 2, track.Top - (thumbH - track.Height) / 2, thumbW, thumbH);
            DrawThumb(g, thumb);
        }

        private void DrawThumb(Graphics g, Rectangle r)
        {
            using (GraphicsPath path = RoundedRect(r, 1))
            using (LinearGradientBrush brush = new LinearGradientBrush(
                r,
                _skin.ThumbTop,
                _skin.ThumbBottom,
                LinearGradientMode.Vertical))
            using (Pen border = new Pen(_skin.ThumbBorder))
            {
                g.FillPath(brush, path);
                g.DrawPath(border, path);
            }

            using (Pen shine = new Pen(_skin.ThumbShine))
            {
                g.DrawLine(shine, r.X + 1, r.Y + 1, r.Right - 2, r.Y + 1);
            }
        }

        private void DrawBalanceLabels(Graphics g)
        {
            string[] labels = { "L", "C", "R" };
            Zone[] zones = { Zone.Left, Zone.Center, Zone.Right };
            int[] centers = { BalanceTickLeft, BalanceTickCenter, BalanceTickRight };
            int selected = BalanceToButton();
            int top = BalanceLabelTop;

            using (Font font = new Font("Tahoma", 10f))
            {
                for (int i = 0; i < labels.Length; i++)
                {
                    bool isSelected = i == selected;
                    bool isHover = zones[i] == _hoverZone;

                    Color color = isSelected
                        ? _skin.SelectedLabel
                        : isHover ? _skin.HoverLabel : _skin.Text;

                    Rectangle textRect = new Rectangle(centers[i] - 11, top, 22, 15);
                    using (SolidBrush textBrush = new SolidBrush(color))
                    using (StringFormat sf = new StringFormat())
                    {
                        sf.Alignment = StringAlignment.Center;
                        sf.LineAlignment = StringAlignment.Center;
                        g.DrawString(labels[i], font, textBrush, textRect, sf);
                    }
                }
            }
        }

        private void DrawMute(Graphics g)
        {
            Rectangle box = CheckBoxRect;
            bool hover = _hoverZone == Zone.Mute;

            using (SolidBrush fill = new SolidBrush(_skin.CheckBox))
            using (Pen border = new Pen(_skin.CheckBoxBorder))
            {
                g.FillRectangle(fill, box);
                g.DrawRectangle(border, box.X, box.Y, box.Width - 1, box.Height - 1);
            }

            if (_muted)
            {
                using (Pen check = new Pen(_skin.CheckMark, 2f))
                {
                    g.DrawLines(check, new[]
                    {
                        new Point(box.X + 3, box.Y + 6),
                        new Point(box.X + 6, box.Y + 9),
                        new Point(box.X + 11, box.Y + 3)
                    });
                }
            }

            using (Font font = new Font("Tahoma", 9f))
            using (SolidBrush text = new SolidBrush(_skin.Text))
            using (StringFormat sf = new StringFormat())
            {
                Rectangle label = new Rectangle(box.Right + 5, box.Top - 1, 42, 15);
                sf.Alignment = StringAlignment.Near;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString("Mute", font, text, label, sf);
            }
        }

        private void DrawMixer(Graphics g)
        {
            Rectangle r = MixerRect;
            bool hover = _hoverZone == Zone.Mixer;

            if (hover)
            {
                using (SolidBrush bg = new SolidBrush(_skin.MixerHover))
                {
                    g.FillRectangle(bg, r);
                }
            }

            using (Font font = new Font("Arial", 9f, FontStyle.Underline))
            using (SolidBrush text = new SolidBrush(hover ? _skin.MixerHoverText : _skin.MixerLink))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString("Mixer", font, text, r, sf);
            }
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private Rectangle VolumeTrackRect
        {
            get
            {
                return IsTall
                    ? new Rectangle(42, TallVolumeTickTop - 6, 8, TallVolumeTickBottom - TallVolumeTickTop + 12)
                    : new Rectangle(40, 16 + ClassicTopOffset, 4, 90);
            }
        }

        private int VolumeTickLeft { get { return IsTall ? TallVolumeTickLeft : ClassicVolumeTickLeft; } }
        private int VolumeTickRight { get { return IsTall ? TallVolumeTickRight : ClassicVolumeTickRight; } }
        private int VolumeTickTopY { get { return IsTall ? TallVolumeTickTop : ClassicVolumeTickTop; } }
        private int VolumeTickBottomY { get { return IsTall ? TallVolumeTickBottom : ClassicVolumeTickBottom; } }

        private int BalanceTickLeft { get { return IsTall ? TallBalanceLeft : ClassicBalanceLeft; } }
        private int BalanceTickCenter { get { return IsTall ? TallBalanceCenter : ClassicBalanceCenter; } }
        private int BalanceTickRight { get { return IsTall ? TallBalanceRight : ClassicBalanceRight; } }

        private Rectangle BalanceTrackRect
        {
            get
            {
                return IsTall
                    ? new Rectangle(16, 230, 60, 4)
                    : new Rectangle(15, 131 + ClassicTopOffset, 57, 4);
            }
        }

        private int BalanceLabelTop { get { return IsTall ? 248 : 153 + ClassicTopOffset; } }

        private Rectangle CheckBoxRect
        {
            get { return IsTall ? new Rectangle(20, 274, 14, 13) : new Rectangle(18, 178 + ClassicTopOffset, 14, 13); }
        }

        private Rectangle MixerRect
        {
            get { return IsTall ? new Rectangle(16, 296, 60, 17) : new Rectangle(14, 198 + ClassicTopOffset, 59, 17); }
        }

        private int VolumeTickY(int volume)
        {
            return VolumeTickBottomY - (int)Math.Round((VolumeTickBottomY - VolumeTickTopY) * (Clamp(volume, 0, 100) / 100f));
        }

        private int VolumeToY(int volume)
        {
            return VolumeTickY(volume);
        }

        private int YToVolume(int y)
        {
            return Clamp((int)Math.Round((VolumeTickBottomY - y) * 100f / (VolumeTickBottomY - VolumeTickTopY)), 0, 100);
        }

        private int BalanceToX(int balance)
        {
            return BalanceTickCenter + (int)Math.Round((BalanceTickRight - BalanceTickCenter) * (Clamp(balance, -100, 100) / 100f));
        }

        private int XToBalance(int x)
        {
            int value = (int)Math.Round((x - BalanceTickCenter) * 100f / (BalanceTickRight - BalanceTickCenter));
            if (value > -6 && value < 6) value = 0;
            else if (value <= -95) value = -100;
            else if (value >= 95) value = 100;
            return Clamp(value, -100, 100);
        }

        private int BalanceToButton()
        {
            if (_balance <= -5) return 0;
            if (_balance >= 5) return 2;
            return 1;
        }

        private static int Clamp(int v, int min, int max)
        {
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }

        private Zone ZoneAt(Point p)
        {
            int labelTop = BalanceLabelTop;
            if (new Rectangle(BalanceTickLeft - 9, labelTop, 18, 16).Contains(p)) return Zone.Left;
            if (new Rectangle(BalanceTickCenter - 9, labelTop, 18, 16).Contains(p)) return Zone.Center;
            if (new Rectangle(BalanceTickRight - 9, labelTop, 18, 16).Contains(p)) return Zone.Right;

            Rectangle muteHit = new Rectangle(CheckBoxRect.Left - 4, CheckBoxRect.Top - 3, 68, 20);
            if (muteHit.Contains(p)) return Zone.Mute;
            if (MixerRect.Contains(p)) return Zone.Mixer;

            Rectangle vol = VolumeTrackRect;
            Rectangle volHit = new Rectangle(vol.Left - 18, vol.Top - 8, vol.Width + 40, vol.Height + 16);
            if (volHit.Contains(p)) return Zone.Volume;

            Rectangle bal = BalanceTrackRect;
            Rectangle balHit = new Rectangle(bal.Left - 6, bal.Top - 16, bal.Width + 12, 44);
            if (balHit.Contains(p)) return Zone.Balance;

            return Zone.None;
        }

        private void PopupMouseDown(object sender, MouseEventArgs e)
        {
            Zone zone = ZoneAt(e.Location);

            if (zone == Zone.Left) { ApplyBalance(-100); return; }
            if (zone == Zone.Center) { ApplyBalance(0); return; }
            if (zone == Zone.Right) { ApplyBalance(100); return; }

            if (zone == Zone.Mute)
            {
                try { AudioEndpoint.ToggleMute(); } catch { }
                SyncFromAudio();
                return;
            }

            if (zone == Zone.Mixer)
            {
                EventHandler handler = OpenMixerRequested;
                if (handler != null) handler(this, EventArgs.Empty);
                return;
            }

            if (zone == Zone.Volume)
            {
                _draggingVolume = true;
                _volume = YToVolume(e.Y);
                ApplyVolume();
                Capture = true;
                Invalidate();
                return;
            }

            if (zone == Zone.Balance)
            {
                _draggingBalance = true;
                ApplyBalance(XToBalance(e.X));
                Capture = true;
                Invalidate();
            }
        }

        private void PopupMouseMove(object sender, MouseEventArgs e)
        {
            Zone oldZone = _hoverZone;
            _hoverZone = ZoneAt(e.Location);

            if (oldZone != _hoverZone)
            {
                Cursor = (_hoverZone == Zone.Left || _hoverZone == Zone.Center ||
                          _hoverZone == Zone.Right || _hoverZone == Zone.Mute ||
                          _hoverZone == Zone.Mixer)
                    ? Cursors.Hand
                    : Cursors.Default;
                Invalidate();
            }

            if (_draggingVolume)
            {
                _volume = YToVolume(e.Y);
                ApplyVolume();
            }
            else if (_draggingBalance)
            {
                ApplyBalance(XToBalance(e.X));
            }
        }

        private void PopupMouseUp(object sender, MouseEventArgs e)
        {
            if (_draggingVolume || _draggingBalance)
            {
                _draggingVolume = false;
                _draggingBalance = false;
                Capture = false;
                Invalidate();
            }
        }

        public void ShowNearCursor()
        {
            Rectangle screen = Screen.FromPoint(Cursor.Position).WorkingArea;
            int x = Cursor.Position.X - Width / 2;
            int y = screen.Bottom - Height - 8;

            if (x + Width > screen.Right) x = screen.Right - Width - 4;
            if (x < screen.Left) x = screen.Left + 4;
            if (y < screen.Top) y = screen.Top + 4;

            Location = new Point(x, y);
            Show();
            Activate();
        }
    }
}
