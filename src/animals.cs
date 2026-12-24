using System;
using System.Drawing;
using System.Drawing.Drawing2D;

partial class Art
{
    static readonly Color Berry = Color.FromArgb(218, 48, 74),
        Plum = Color.FromArgb(103, 58, 135),
        Lilac = Color.FromArgb(184, 146, 255),
        Teal = Color.FromArgb(24, 126, 124);

    static void Oval(Graphics g, Color color, int x, int y, int w, int h)
    {
        using (var brush = new SolidBrush(color))
            g.FillEllipse(brush, x - w, y - h, 2 * w, 2 * h);
    }

    static void Dome(Graphics g, int x, int y, int w, int h, Color fill, Color shade)
    {
        using (var path = new GraphicsPath())
        {
            path.AddEllipse(x - w, y - h, w * 2, h * 2);
            using (var brush = new PathGradientBrush(path))
            {
                brush.CenterPoint = new PointF(x - w * .29f, y - h * .36f);
                brush.InterpolationColors = new ColorBlend
                {
                    Colors = new[]
                    {
                        shade,
                        fill,
                        Color.FromArgb((fill.R + 255) / 2, (fill.G + 255) / 2, (fill.B + 255) / 2),
                    },
                    Positions = new[] { 0f, .43f, 1f },
                };
                g.FillPath(brush, path);
            }
        }
    }

    void Puff(Graphics g, int x, int y, int w, int h, Color fill)
    {
        Oval(g, Ink, x, y, w + 3, h + 3);
        Dome(g, x, y, w, h, fill, Shade[Kind]);
    }

    static void Shadow(Graphics g, double bounce)
    {
        int width = 32 - (int)(bounce * .35);
        for (int i = 0; i < 4; i++)
            Oval(g, Color.FromArgb(18 + i * 9, 27, 19, 64), 82, 153, width - i * 4, 5 - i);
    }

    static void Tail(Graphics g, double phase, bool left, double bounce)
    {
        var pose = g.Save();
        g.TranslateTransform(left ? 14 : -14, (float)(-18 - bounce));
        g.ScaleTransform(left ? 1 : -1, 1);
        g.RotateTransform((float)(11 * Math.Sin(phase)));
        using (var path = new GraphicsPath())
        {
            path.AddBezier(0, 0, 20, 5, 30, -12, 22, -23);
            using (var border = new Pen(Ink, 16))
            using (var fluff = new Pen(Fur[1], 10))
            {
                border.StartCap = border.EndCap = fluff.StartCap = fluff.EndCap = LineCap.Round;
                g.DrawPath(border, path);
                g.DrawPath(fluff, path);
            }
        }
        Oval(g, Cream, 22, -23, 5, 5);
        Pixel(g, Shade[1], 20, -16, 10, 4);
        Pixel(g, Shade[1], 9, -6, 4, 9);
        g.Restore(pose);
    }

    void Body(Graphics g)
    {
        Puff(g, 0, -24, 18, 15, Fur[Kind]);
        Oval(g, Color.FromArgb(72, 81, 39, 86), 0, -31, 17, 6);
        if (Kind == 1)
        {
            Oval(g, Cream, 0, -21, 10, 10);
            Plate(g, Teal, -15, -32, 30, 7, 2);
            Pixel(g, Mint, -11, -30, 20, 2);
            Oval(g, Ink, 0, -22, 8, 8);
            Dome(g, 0, -22, 6, 6, Gold, Amber);
            Pixel(g, Ink, -4, -22, 8, 2);
            Pixel(g, Ink, -1, -21, 2, 4);
            Pixel(g, Cream, -3, -26, 3, 2);
        }
        else if (Kind == 2)
        {
            Oval(g, Cream, 0, -20, 11, 9);
            for (int s = -1; s <= 1; s += 2)
            {
                Oval(g, Plum, s * 8, -26, 7, 7);
                Dome(g, s * 8, -26, 5, 5, Lilac, Plum);
                Pixel(g, Cream, s * 8 - 2, -29, 3, 2);
            }
            Oval(g, Plum, 0, -26, 5, 5);
            Oval(g, Gold, 0, -26, 3, 3);
        }
        else if (Kind == 3)
        {
            Oval(g, Cream, 0, -21, 12, 10);
            for (int i = 0; i < 4; i++)
            {
                int x = i % 2 == 0 ? -4 : 4;
                int y = i < 2 ? -26 : -18;
                Oval(g, Teal, x, y, 5, 5);
                Oval(g, Fur[3], x - 1, y - 1, 3, 3);
            }
            Oval(g, Gold, 0, -22, 2, 2);
        }
    }

    static void Chicken(Graphics g, double phase, bool happy, bool open)
    {
        Comb(g, phase);
        using (var shape = new GraphicsPath())
        {
            shape.AddBezier(0, -34, 29, -34, 44, -4, 45, 19);
            shape.AddBezier(45, 19, 46, 46, 26, 54, 0, 54);
            shape.AddBezier(0, 54, -26, 54, -46, 46, -45, 19);
            shape.AddBezier(-45, 19, -44, -4, -29, -34, 0, -34);
            shape.CloseFigure();
            using (var edge = new Pen(Ink, 5))
                g.DrawPath(edge, shape);
            using (var light = new PathGradientBrush(shape))
            {
                light.CenterPoint = new PointF(-10, -6);
                light.InterpolationColors = new ColorBlend
                {
                    Colors = new[] { Shade[4], Fur[4], Color.FromArgb(255, 244, 138) },
                    Positions = new[] { 0f, .35f, 1f },
                };
                g.FillPath(light, shape);
            }
        }
        using (var eyes = new Pen(Color.FromArgb(71, 35, 42), 3))
        {
            eyes.StartCap = eyes.EndCap = LineCap.Round;
            for (int side = -1; side <= 1; side += 2)
            {
                int x = side * 17;
                if (happy)
                    Icon(g, Heart, x - 7, -11, Pink);
                else
                    g.DrawArc(eyes, x - 6, -11, 12, 16, 180, 180);
                Oval(g, Pink, side * 26, 5, 5, 3);
            }
        }
        Oval(g, Color.FromArgb(72, 171, 83, 22), 0, 11, 9, 6);
        Oval(g, Berry, 0, 6, 10, open ? 9 : 7);
        Dome(g, 0, open ? 11 : 9, 9, 4, Color.Orange, Amber);
        Dome(g, 0, 3, 10, 5, Color.Orange, Amber);
        Pixel(g, Cream, -5, 1, 5, 2);
    }

    static void Comb(Graphics g, double phase)
    {
        var pose = g.Save();
        g.TranslateTransform(0, -29);
        g.RotateTransform((float)(Math.Sin(phase) * 9));
        for (int p = 2; p >= 0; p -= 2)
        for (int i = -1; i <= 1; i++)
        {
            int y = i == 0 ? -11 : -6;
            if (p > 0)
                Oval(g, Ink, i * 9, y, 9, 12);
            else
                Dome(g, i * 9, y, 7, 10, Coral, Berry);
        }
        Oval(g, Cream, -2, -17, 2, 2);
        g.Restore(pose);
    }

    static void Talons(Graphics g, int side, int x, int y)
    {
        Pixel(g, Amber, x - 2, y - 6, 5, 10);
        for (int border = 2; border >= 0; border -= 2)
        for (int toe = -1; toe <= 1; toe++)
        {
            Oval(
                g,
                border > 0 ? Ink
                    : toe == 0 ? Gold
                    : Amber,
                x + side * (3 + toe * 5),
                y + (toe == 0 ? 6 : 4),
                4 + border,
                3 + border
            );
        }
    }

    static void Wing(Graphics g, int side)
    {
        g.ScaleTransform(side, 1);
        Oval(g, Ink, 5, 9, 10, 16);
        Dome(g, 5, 9, 8, 14, Fur[4], Shade[4]);
    }
}
