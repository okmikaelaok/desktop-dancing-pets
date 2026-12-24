using System;
using System.Drawing;
using System.Drawing.Drawing2D;

partial class Art
{
    static readonly Color Plum = Color.FromArgb(103, 58, 135),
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

    void Body(Graphics g)
    {
        Puff(g, 0, -24, 18, 15, Fur[Kind]);
        Oval(g, Color.FromArgb(72, 81, 39, 86), 0, -31, 17, 6);
        if (Kind == 2)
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
}
