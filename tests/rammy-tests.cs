using System;
using System.Drawing;
using System.Drawing.Imaging;

partial class Buddy
{
    static void CheckRammy()
    {
        if (typeof(Art).Assembly.GetManifestResourceNames().Length != 0)
            throw new Exception("Unexpected embedded resource in the procedural build");
        var art = new Art();
        var rhythm = new Rhythm();
        using (var frame = new Bitmap(Art.W, Art.H))
        using (var g = Graphics.FromImage(frame))
        using (var poses = new Bitmap(Art.W * 4, Art.H))
        using (var canvas = Graphics.FromImage(poses))
        {
            canvas.Clear(Color.FromArgb(30, 31, 51));
            for (int i = 0; i < 4; i++)
            {
                rhythm.Dancing = i == 1 || i == 3;
                rhythm.Phase = i == 1 ? 1.18 : 4.7;
                rhythm.Energy = .72;
                rhythm.Pulse = .25;
                art.Mog = art.Duet = i == 3;
                g.Clear(Color.Transparent);
                art.Paint(g, 2, rhythm, false, i == 3, i == 2 ? .27 : 4, false);
                if (frame.GetPixel(82, 91).A == 0 || frame.GetPixel(0, 0).A != 0)
                    throw new Exception("Rammy silhouette");
                if (i == 0)
                    frame.Save("rammy.png", ImageFormat.Png);
                canvas.DrawImageUnscaled(frame, i * Art.W, 0);
            }
            poses.Save("rammy-poses.png", ImageFormat.Png);
        }
    }
}
