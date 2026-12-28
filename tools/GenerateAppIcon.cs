// Original GDI+ generator for QuickVolume's application file icon.
// Design: dark slate rounded tile + large white speaker with bold sound waves
// + mint-green battery badge. Build/run with build-icon.bat.
// No artwork is copied from any reference theme.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

internal static class GenerateAppIcon
{
    private static readonly int[] Sizes = { 16, 24, 32, 48, 64, 128, 256 };

    private static void Main(string[] args)
    {
        string output = args.Length > 0
            ? args[0]
            : Path.Combine("src", "QuickVolume", "Assets", "app.ico");

        output = Path.GetFullPath(output);
        Directory.CreateDirectory(Path.GetDirectoryName(output));
        WriteIco(output, Sizes);
        Console.WriteLine("Created " + output);

        // Optional: pass a .png path as the second argument to render a preview sheet.
        if (args.Length > 1)
        {
            string preview = Path.GetFullPath(args[1]);
            Directory.CreateDirectory(Path.GetDirectoryName(preview));
            WritePreview(preview);
            Console.WriteLine("Created " + preview);
        }
    }

    private static void WriteIco(string path, int[] sizes)
    {
        using (MemoryStream images = new MemoryStream())
        using (MemoryStream header = new MemoryStream())
        {
            WriteUInt16(header, 0); // reserved
            WriteUInt16(header, 1); // type: 1 = icon
            WriteUInt16(header, (ushort)sizes.Length);

            int offset = 6 + 16 * sizes.Length;
            foreach (int size in sizes)
            {
                byte[] dib = CreateDibEntry(size);
                header.WriteByte((byte)(size == 256 ? 0 : size)); // width
                header.WriteByte((byte)(size == 256 ? 0 : size)); // height
                header.WriteByte(0); // color count
                header.WriteByte(0); // reserved
                WriteUInt16(header, 1); // color planes
                WriteUInt16(header, 32); // bits per pixel
                WriteUInt32(header, (uint)dib.Length);
                WriteUInt32(header, (uint)offset);
                images.Write(dib, 0, dib.Length);
                offset += dib.Length;
            }

            using (FileStream file = File.Create(path))
            {
                byte[] h = header.ToArray();
                byte[] d = images.ToArray();
                file.Write(h, 0, h.Length);
                file.Write(d, 0, d.Length);
            }
        }
    }

    // Classic uncompressed 32-bit DIB entry (BITMAPINFOHEADER + BGRA pixels + 1-bit AND mask).
    // Works with Visual Studio, Inno Setup, and all Windows versions.
    private static byte[] CreateDibEntry(int size)
    {
        using (Bitmap bitmap = Render(size))
        using (MemoryStream stream = new MemoryStream())
        {
            int xorBytes = size * size * 4;
            int maskRow = ((size + 31) / 32) * 4;
            int andBytes = maskRow * size;

            WriteUInt32(stream, 40); // biSize
            WriteUInt32(stream, (uint)size); // biWidth
            WriteUInt32(stream, (uint)(size * 2)); // biHeight: XOR + AND
            WriteUInt16(stream, 1); // biPlanes
            WriteUInt16(stream, 32); // biBitCount
            WriteUInt32(stream, 0); // biCompression = BI_RGB
            WriteUInt32(stream, (uint)(xorBytes + andBytes)); // biSizeImage
            WriteUInt32(stream, 0); // biXPelsPerMeter
            WriteUInt32(stream, 0); // biYPelsPerMeter
            WriteUInt32(stream, 0); // biClrUsed
            WriteUInt32(stream, 0); // biClrImportant

            BitmapData data = bitmap.LockBits(new Rectangle(0, 0, size, size),
                ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                byte[] row = new byte[size * 4];
                IntPtr scan = data.Scan0;
                for (int y = size - 1; y >= 0; y--) // bottom-up DIB rows
                {
                    System.Runtime.InteropServices.Marshal.Copy(
                        IntPtr.Add(scan, y * data.Stride), row, 0, row.Length);
                    stream.Write(row, 0, row.Length);
                }
            }
            finally
            {
                bitmap.UnlockBits(data);
            }

            // AND mask: 1 = transparent pixel (used by classic icon rendering).
            byte[] mask = new byte[andBytes];
            BitmapData argb = bitmap.LockBits(new Rectangle(0, 0, size, size),
                ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                byte[] row = new byte[size * 4];
                for (int y = 0; y < size; y++)
                {
                    System.Runtime.InteropServices.Marshal.Copy(
                        IntPtr.Add(argb.Scan0, y * argb.Stride), row, 0, row.Length);
                    for (int x = 0; x < size; x++)
                    {
                        if (row[x * 4 + 3] < 64)
                            mask[y * maskRow + (x / 8)] |= (byte)(0x80 >> (x % 8));
                    }
                }
            }
            finally
            {
                bitmap.UnlockBits(argb);
            }
            stream.Write(mask, 0, mask.Length);
            return stream.ToArray();
        }
    }

    private static Bitmap Render(int size)
    {
        // Draw at high resolution, then downsample for crisp small icons.
        const int design = 256;
        using (Bitmap master = new Bitmap(design, design, PixelFormat.Format32bppArgb))
        {
            using (Graphics g = Graphics.FromImage(master))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                DrawQuickVolumeIcon(g);
            }

            Bitmap result = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            if (size == design)
            {
                using (Graphics g = Graphics.FromImage(result))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    DrawQuickVolumeIcon(g);
                }
                return result;
            }

            using (Graphics g = Graphics.FromImage(result))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.Clear(Color.Transparent);
                g.DrawImage(master, 0, 0, size, size);
            }
            return result;
        }
    }

    // Dark slate tile, large white speaker + three bold sound waves (white -> mint),
    // and a mint-filled battery badge in the bottom-right corner.
    private static void DrawQuickVolumeIcon(Graphics g)
    {
        g.Clear(Color.Transparent);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        Color mint = Color.FromArgb(45, 212, 191);

        // Dark slate rounded tile with subtle top-edge highlight (option 1 palette).
        using (GraphicsPath tile = RoundedRect(10, 10, 236, 236, 48))
        using (LinearGradientBrush fill = new LinearGradientBrush(
            new PointF(0, 10), new PointF(0, 246),
            Color.FromArgb(48, 55, 68), Color.FromArgb(26, 31, 40)))
        {
            g.FillPath(fill, tile);
            using (GraphicsPath inset = RoundedRect(13, 13, 230, 230, 45))
            using (Pen edge = new Pen(Color.FromArgb(50, 255, 255, 255), 3f))
                g.DrawPath(edge, inset);
        }

        // Large white speaker on the left.
        using (GraphicsPath body = Speaker(30, 52, 84, 116))
        using (SolidBrush white = new SolidBrush(Color.White))
            g.FillPath(white, body);
        using (SolidBrush white = new SolidBrush(Color.White))
            RoundedRectFill(g, 23, 92, 12, 36, 3, white);

        // Three bold radiating waves, like option 3, in white -> mint.
        float cx = 78f, cy = 110f;
        float[] radii = { 38f, 62f, 86f };
        Color[] waveColors =
        {
            Color.White,
            mint,
            Color.FromArgb(175, 45, 212, 191)
        };
        for (int i = 0; i < radii.Length; i++)
        {
            float r = radii[i];
            using (Pen pen = new Pen(waveColors[i], 13f - i))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawArc(pen, cx - r, cy - r, r * 2, r * 2, -48, 96);
            }
        }

        // Battery badge in the bottom-right corner.
        float bx = 142f, by = 176f, bw = 76f, bh = 38f;
        float outline = 5f;
        using (SolidBrush white = new SolidBrush(Color.White))
        using (SolidBrush cap = new SolidBrush(Color.White))
        using (SolidBrush charge = new SolidBrush(mint))
        {
            RoundedRectStroke(g, bx, by, bw, bh, 8f, white, outline);
            RoundedRectFill(g, bx + bw + outline + 1f, by + bh * 0.30f,
                8f, bh * 0.40f, 3f, cap);
            RoundedRectFill(g, bx + outline + 4f, by + outline + 4f,
                (bw - (outline + 4f) * 2) * 0.72f, bh - (outline + 4f) * 2, 4f, charge);
        }
    }

    private static void WritePreview(string path)
    {
        using (Bitmap sheet = new Bitmap(620, 330, PixelFormat.Format32bppArgb))
        using (Graphics g = Graphics.FromImage(sheet))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.FromArgb(246, 248, 251));

            // Light and dark tile backgrounds behind the big 256px icon.
            using (SolidBrush light = new SolidBrush(Color.White))
            using (SolidBrush dark = new SolidBrush(Color.FromArgb(30, 34, 42)))
            {
                g.FillRectangle(light, 16, 16, 290, 290);
                g.FillRectangle(dark, 314, 16, 290, 290);
            }
            using (Bitmap big = Render(256))
            {
                g.DrawImage(big, 33, 33, 256, 256);
                g.DrawImage(big, 331, 33, 256, 256);
            }

            // Small sizes on a typical Explorer/toolbar row.
            int[] small = { 16, 24, 32, 48, 64 };
            int x = 20;
            foreach (int s in small)
            {
                using (Bitmap bmp = Render(s))
                {
                    g.DrawImage(bmp, x, 300 - s / 2, s, s);
                }
                x += s + 26;
            }
            using (Font font = new Font("Segoe UI", 8f))
            using (SolidBrush text = new SolidBrush(Color.FromArgb(90, 96, 106)))
                g.DrawString("16   24   32   48   64 px", font, text, 250, 298);

            sheet.Save(path, ImageFormat.Png);
        }
    }

    private static void RoundedRectFill(Graphics g, float x, float y, float w, float h,
                                        float r, Brush brush)
    {
        using (GraphicsPath p = RoundedRect(x, y, w, h, Math.Min(r, Math.Min(w, h) / 2f)))
            g.FillPath(brush, p);
    }

    private static void RoundedRectStroke(Graphics g, float x, float y, float w, float h,
                                          float r, Brush brush, float thickness)
    {
        using (GraphicsPath p = RoundedRect(x + thickness / 2, y + thickness / 2,
            w - thickness, h - thickness, Math.Min(r, Math.Min(w, h) / 2f)))
        using (Pen pen = new Pen(brush, thickness))
            g.DrawPath(pen, p);
    }

    private static GraphicsPath Speaker(float x, float y, float w, float h)
    {
        GraphicsPath p = new GraphicsPath();
        p.AddPolygon(new[]
        {
            new PointF(x, y + h * 0.34f),
            new PointF(x + w * 0.20f, y + h * 0.34f),
            new PointF(x + w * 0.52f, y + h * 0.06f),
            new PointF(x + w * 0.52f, y + h * 0.94f),
            new PointF(x + w * 0.20f, y + h * 0.66f),
            new PointF(x, y + h * 0.66f)
        });
        p.CloseFigure();
        return p;
    }

    private static GraphicsPath RoundedRect(float x, float y, float w, float h, float r)
    {
        GraphicsPath p = new GraphicsPath();
        p.AddArc(x, y, r * 2, r * 2, 180, 90);
        p.AddArc(x + w - r * 2, y, r * 2, r * 2, 270, 90);
        p.AddArc(x + w - r * 2, y + h - r * 2, r * 2, r * 2, 0, 90);
        p.AddArc(x, y + h - r * 2, r * 2, r * 2, 90, 90);
        p.CloseFigure();
        return p;
    }

    private static void WriteUInt16(Stream s, ushort v)
    {
        s.WriteByte((byte)(v & 0xFF));
        s.WriteByte((byte)(v >> 8));
    }

    private static void WriteUInt32(Stream s, uint v)
    {
        s.WriteByte((byte)(v & 0xFF));
        s.WriteByte((byte)((v >> 8) & 0xFF));
        s.WriteByte((byte)((v >> 16) & 0xFF));
        s.WriteByte((byte)((v >> 24) & 0xFF));
    }
}
