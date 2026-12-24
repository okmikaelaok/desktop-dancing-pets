using System;
using System.Drawing;
using System.Drawing.Drawing2D;

partial class Art
{
    public const int Dog = 5;
    static readonly Color Caramel = Color.FromArgb(248, 168, 91),
        Toast = Color.FromArgb(182, 93, 53),
        BiscuitShade = Color.FromArgb(196, 147, 127),
        Cocoa = Color.FromArgb(53, 29, 39);

    static void Curl(Graphics g, double t, bool happy)
    {
        var pose = g.Save();
        g.TranslateTransform(35, -67);
        g.RotateTransform((float)(Math.Sin(t * (happy ? 17 : 6)) * (happy ? 24 : 13)));
        using (var path = new GraphicsPath())
        {
            path.AddBezier(0, 0, 26, -12, 16, -38, -2, -29);
            path.AddBezier(-2, -29, -12, -24, -5, -11, 3, -19);
            using (var pen = new Pen(Ink, 18))
            {
                pen.StartCap = pen.EndCap = LineCap.Round;
                g.DrawPath(pen, path);
                pen.Width = 13;
                pen.Color = Caramel;
                g.DrawPath(pen, path);
                pen.Width = 6;
                pen.Color = Cream;
                g.DrawPath(pen, path);
            }
        }
        g.Restore(pose);
    }

    static void DogEar(Graphics g, int x, int y, int side, double flop)
    {
        var pose = g.Save();
        g.TranslateTransform(x, y);
        g.RotateTransform((float)(16 * side + flop));
        using (var path = new GraphicsPath())
        {
            path.AddBezier(-12, 4, -10, -15, -3, -23, 0, -23);
            path.AddBezier(0, -23, 6, -23, 12, -7, 12, 4);
            path.CloseFigure();
            using (var edge = new Pen(Ink, 5))
                g.DrawPath(edge, path);
            using (var fur = new SolidBrush(Caramel))
                g.FillPath(fur, path);
            Oval(g, Cream, 0, -7, 6, 10);
            Oval(g, Color.FromArgb(247, 167, 143), 0, -6, 4, 7);
        }
        g.Restore(pose);
    }

    void Biscuit(
        Graphics g,
        double t,
        double stride,
        bool happy,
        bool held,
        bool dance,
        double flop
    )
    {
        double lift = stride * stride;
        Curl(g, t, happy || dance);
        DogEar(g, -38, -80, -1, -flop);
        Loaf(g);
        DogEar(g, 4, -82, 1, flop);
        var face = g.Save();
        g.TranslateTransform(-22, -61);
        g.RotateTransform(
            (float)(
                happy ? Math.Sin(t * 9) * 7
                : dance ? -stride * 5
                : stride * 4
            )
        );
        for (int s = -1; s <= 1; s += 2)
        {
            int x = s * 16;
            Oval(g, Cream, x, -12, 4, 2);
            Oval(g, Color.FromArgb(255, 133, 145), s * 21, 8, 6, 4);
            if (happy)
                Icon(g, Heart, x - 7, -6, Pink);
            else if (t % 4 < .13 || dance && stride > .45)
            {
                using (var smile = new Pen(Cocoa, 3))
                {
                    smile.StartCap = smile.EndCap = LineCap.Round;
                    g.DrawArc(smile, x - 5, -4, 10, 12, 180, 180);
                }
            }
            else
            {
                Oval(g, Cocoa, x, 0, 6, 7);
                Oval(g, Toast, x, 3, 4, 2);
                Oval(g, Color.White, x - 2, -3, 2, 2);
                Pixel(g, Cream, x + 2, 1, 2, 2);
            }
        }
        Oval(g, Color.FromArgb(75, 148, 77, 47), 0, 10, 13, 11);
        Dome(g, 0, 8, 13, 11, Cream, Color.FromArgb(235, 195, 159));
        int pant =
            held || happy ? 3
            : dance ? (int)Math.Round(3 * lift)
            : 0;
        using (var grin = new SolidBrush(Cocoa))
            g.FillPie(grin, -8, -2 - 2 * pant, 16, 20 + 4 * pant, 0, 180);
        Oval(g, Coral, 0, 14 + pant, 5, 5);
        Oval(g, Pink, 0, 15 + pant, 4, 3);
        using (var smile = new Pen(Cocoa, 2))
        {
            smile.StartCap = smile.EndCap = LineCap.Round;
            g.DrawBezier(smile, -9, 6, -6, 11, 6, 11, 9, 6);
        }
        Oval(g, Cocoa, 0, 1, 5, 3);
        Pixel(g, Cream, -3, 0, 3, 1);
        if (Mog && !held && !happy)
            Sunglasses(g, 0, true);
        g.Restore(face);
    }
}
