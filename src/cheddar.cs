using System;
using System.Drawing;
using System.Drawing.Drawing2D;

partial class Art
{
    public const int Cat = 1;
    static readonly Color Ginger = Color.FromArgb(179, 77, 24);

    static readonly Color Cinnamon = Color.FromArgb(166, 73, 29);

    static void TabbyMarkings(Graphics g)
    {
        using (var stripes = new GraphicsPath())
        using (var coat = new SolidBrush(Color.FromArgb(198, Cinnamon)))
        {
            for (int i = 0; i < 3; i++)
            {
                int x = 13 + 14 * i,
                    y = i == 1 ? -49 : -57;
                stripes.StartFigure();
                stripes.AddBezier(x, -96, x + 10, -79, x + 8, y - 7, x + 2, y);
                stripes.AddBezier(x + 2, y, x + 2, y - 14, x - 6, -80, x - 10, -96);
                stripes.CloseFigure();
            }
            g.FillPath(coat, stripes);
        }
        using (var brow = new Pen(Color.FromArgb(212, Cinnamon), 4))
        {
            brow.StartCap = brow.EndCap = LineCap.Round;
            brow.LineJoin = LineJoin.Round;
            g.DrawLines(
                brow,
                new[]
                {
                    new Point(-34, -72),
                    new Point(-29, -84),
                    new Point(-22, -76),
                    new Point(-16, -84),
                    new Point(-12, -72),
                }
            );
        }
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < 2; i++)
            {
                int x = -22 + side * 24,
                    y = -62 + i * 6;
                using (var brush = new SolidBrush(Color.FromArgb(173, Cinnamon)))
                    g.FillPolygon(
                        brush,
                        new[]
                        {
                            new Point(x, y),
                            new Point(x + side * 11, y - 4 + i * 3),
                            new Point(x + side * 11, y + 1 + i * 3),
                        }
                    );
            }
        }
    }

    static void CatEar(Graphics g, int side, double flick)
    {
        var pose = g.Save();
        g.TranslateTransform(side < 0 ? -40 : 4, -81);
        g.RotateTransform((float)(side * (22 + flick)));
        using (var path = new GraphicsPath())
        {
            path.AddBezier(-13, 5, -11, -7, -5, -22, 0, -22);
            path.AddBezier(0, -22, 6, -22, 13, -5, 13, 5);
            path.CloseFigure();
            using (var border = new Pen(Ink, 4))
                g.DrawPath(border, path);
            using (var fur = new SolidBrush(side < 0 ? Gold : Ginger))
                g.FillPath(fur, path);
            using (var blush = new SolidBrush(side < 0 ? Cream : Amber))
                g.FillPolygon(
                    blush,
                    new[] { new Point(-8, 2), new Point(0, -15), new Point(8, 2) }
                );
        }
        g.Restore(pose);
    }

    void Cheddar(Graphics g, double t, double stride, bool happy, bool held, bool dance)
    {
        double flick = dance ? stride * 10 : Math.Pow(Math.Max(0, Math.Cos(t * 3)), 12) * 8;
        var tail = g.Save();
        g.TranslateTransform(29, -76);
        g.RotateTransform((float)(30 + Math.Sin(t * (dance ? 10 : 3)) * 22));
        Oval(g, Ink, 0, -10, 11, 18);
        Dome(g, 0, -10, 9, 16, Fur[Cat], Ginger);
        Oval(g, Cinnamon, 0, -21, 7, 5);
        Pixel(g, Cinnamon, -9, -13, 18, 4);
        Pixel(g, Ginger, -8, -5, 16, 3);
        g.Restore(tail);
        CatEar(g, -1, flick);
        Loaf(g);
        var patch = g.Save();
        g.TranslateTransform(3, -76);
        g.RotateTransform(31);
        Oval(g, Ginger, 0, 0, 17, 9);
        g.Restore(patch);
        CatEar(g, 1, -flick);

        g.TranslateTransform(-22, -59);
        g.RotateTransform((float)(happy ? Math.Sin(t * 9) * 7 : stride * 4));
        for (int s = -1; s <= 1; s += 2)
        {
            int x = s * 15;
            if (happy)
                Icon(g, Heart, x - 7, -6, Pink);
            else if (t % 4.5 < .19 || dance && stride > .35)
            {
                using (var eye = new Pen(Cocoa, 3))
                    g.DrawArc(eye, x - 5, -4, 10, 12, 180, 180);
            }
            else
            {
                Oval(g, Cocoa, x, 0, 4, 5);
                Pixel(g, Cream, x - 2, -3, 2, 2);
            }
            Oval(g, Color.FromArgb(255, 154, 99), s * 20, 7, 5, 3);
            using (var whisker = new Pen(Cocoa, 2))
            {
                whisker.StartCap = whisker.EndCap = LineCap.Round;
                int end = s < 0 ? -31 : 40;
                g.DrawBezier(whisker, s * 19, 11, s * 24, 11, end, 13, end, 16);
                g.DrawBezier(whisker, s * 18, 16, s * 24, 17, end, 22, end, 25);
            }
        }
        Oval(g, Color.FromArgb(60, 144, 63, 22), 0, 10, 13, 10);
        Dome(g, 0, 8, 13, 10, Cream, Color.FromArgb(245, 207, 168));
        Oval(g, Cocoa, 0, 3, 4, 3);
        if (held || happy || dance && stride < -.35)
        {
            Oval(g, Cocoa, 0, 13, 4, 5);
            Oval(g, Pink, 0, 15, 3, 3);
        }
        using (var smile = new Pen(Cocoa, 2))
        {
            smile.StartCap = smile.EndCap = LineCap.Round;
            g.DrawLine(smile, 0, 4, 0, 7);
            for (int s = -1; s <= 1; s += 2)
                g.DrawBezier(smile, 0, 7, s * 2, 13, s * 8, 13, s * 9, 7);
        }
        if (Mog && !held && !happy)
            Sunglasses(g, 0, true);
    }
}
