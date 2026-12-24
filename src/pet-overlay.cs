using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;

sealed class PetOverlay
{
    [DllImport("user32.dll")]
    static extern bool PrintWindow(IntPtr window, IntPtr dc, int flags);

    const int RenderFullContent = 2;
    const int Step = 6;
    IntPtr source;
    Size size;
    double nextSample;
    double expires;
    Rectangle local;
    int generation;
    volatile bool busy;
    volatile Sample completed;

    sealed class Sample
    {
        public int Generation;
        public Rectangle Bounds;
        public double Time;
    }

    public static bool Matches(Rectangle box, int style)
    {
        const int topmostLayered = 0x80008;
        return (style & topmostLayered) == topmostLayered
            && box.Width >= 48
            && box.Height >= 48
            && (long)box.Width * box.Height <= 16000000;
    }

    public Rectangle Locate(IntPtr window, Rectangle box, double time)
    {
        if (source != window || size != box.Size)
        {
            generation++;
            source = window;
            size = box.Size;
            local = Rectangle.Empty;
            nextSample = 0;
        }
        if (!busy)
        {
            Sample result = completed;
            completed = null;
            if (result != null && result.Generation == generation)
            {
                local = result.Bounds;
                expires = result.Time + 1;
            }
            if (time >= nextSample)
            {
                nextSample = time + .35;
                busy = true;
                var sample = new Sample { Generation = generation, Time = time };
                ThreadPool.QueueUserWorkItem(
                    delegate
                    {
                        try
                        {
                            sample.Bounds = Read(window, box.Size);
                        }
                        catch (ExternalException) { }
                        catch (ArgumentException) { }
                        catch (OutOfMemoryException) { }
                        finally
                        {
                            completed = sample;
                            busy = false;
                        }
                    }
                );
            }
        }
        if (local.IsEmpty || time >= expires)
            return Rectangle.Empty;
        var target = local;
        target.Offset(box.Location);
        return target;
    }

    static Rectangle Read(IntPtr window, Size size)
    {
        using (var frame = new Bitmap(size.Width, size.Height))
        {
            using (var graphics = Graphics.FromImage(frame))
            {
                var dc = graphics.GetHdc();
                try
                {
                    if (!PrintWindow(window, dc, RenderFullContent))
                        return Rectangle.Empty;
                }
                finally
                {
                    graphics.ReleaseHdc(dc);
                }
            }
            return Detect(frame);
        }
    }

    public static Rectangle Detect(Bitmap frame)
    {
        var bounds = new Rectangle(Point.Empty, frame.Size);
        var data = frame.LockBits(bounds, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        try
        {
            int left = frame.Width,
                top = frame.Height,
                right = 0,
                bottom = 0,
                count = 0;
            var row = new int[left];
            for (int y = 0; y < bounds.Height; y += Step)
            {
                Marshal.Copy(IntPtr.Add(data.Scan0, y * data.Stride), row, 0, row.Length);
                for (int x = 0; x < row.Length; x += Step)
                {
                    if ((row[x] & 0x00f0f0f0) == 0)
                        continue;
                    left = Math.Min(left, x);
                    right = Math.Max(right, x + Step);
                    top = Math.Min(top, y);
                    bottom = y + Step;
                    count++;
                }
                if (right - left > 480 || bottom - top > 480)
                    return Rectangle.Empty;
            }
            var pet = Rectangle.FromLTRB(left, top, right, bottom);
            if (
                count < 28
                || pet.Width < 30
                || pet.Height < 30
                || pet.Width > pet.Height * 2
                || pet.Height > pet.Width * 2.5
                || count * Step * Step < pet.Width * pet.Height * .12
            )
                return Rectangle.Empty;
            return Rectangle.Intersect(bounds, pet);
        }
        finally
        {
            frame.UnlockBits(data);
        }
    }
}
