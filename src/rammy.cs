using System;
using System.Drawing;

partial class Art
{
    static readonly Color Indigo = Color.FromArgb(78, 47, 158),
        Violet = Color.FromArgb(142, 92, 240),
        Orchid = Color.FromArgb(208, 160, 255),
        Frost = Color.FromArgb(244, 229, 255),
        Visor = Color.FromArgb(31, 18, 58),
        Coral = Color.FromArgb(244, 86, 120),
        Amber = Color.FromArgb(232, 122, 50),
        Mint = Color.FromArgb(82, 255, 204);

    static void Plate(Graphics g, Color c, int x, int y, int w, int h, int corner)
    {
        Pixel(g, c, x + corner, y, w - 2 * corner, h);
        Pixel(g, c, x, y + corner, w, h - 2 * corner);
        if (corner > 3)
            Pixel(g, c, x + 3, y + 3, w - 6, h - 6);
    }

    static void Boot(Graphics g, int side, double step, double hop, double bounce, bool dance)
    {
        var pose = g.Save();
        double kick = dance ? Math.Max(0, step) : 0;
        g.TranslateTransform(
            (float)(side * (11 + kick * 6) + step * 3),
            (float)(-7 - hop - Math.Max(0, step) * 5 - (dance ? bounce * .5 : 0))
        );
        g.RotateTransform((float)(-side * kick * 28));
        g.ScaleTransform(side, 1);
        Plate(g, Ink, -9, -9, 21, 16, 3);
        Pixel(g, Indigo, -6, -6, 9, 10);
        Pixel(g, Violet, -3, -6, 6, 6);
        Pixel(g, Orchid, 3, -3, 6, 6);
        Pixel(g, Frost, 3, -3, 3, 3);
        Pixel(g, Gold, -6, 1, 15, 3);
        g.Restore(pose);
    }

    static void Battery(Graphics g, bool bright)
    {
        Plate(g, Ink, -18, -39, 36, 30, 6);
        Plate(g, Indigo, -15, -36, 30, 24, 3);
        Plate(g, Violet, -15, -36, 30, 20, 3);
        Pixel(g, Orchid, -12, -30, 24, 4);
        Plate(g, Ink, -10, -30, 20, 18, 3);
        var bolt = bright ? Mint : Gold;
        Pixel(g, bolt, -1, -28, 6, 3);
        Pixel(g, bolt, -3, -25, 6, 3);
        Pixel(g, bolt, -5, -22, 10, 3);
        Pixel(g, bolt, -2, -19, 5, 3);
        Pixel(g, bolt, -4, -16, 4, 2);
        Pixel(g, Frost, 0, -28, 3, 2);
    }

    static void Glove(Graphics g, int side)
    {
        g.ScaleTransform(side, 1);
        Pixel(g, Ink, -4, -3, 10, 14);
        Pixel(g, Indigo, -1, -1, 4, 8);
        Plate(g, Ink, -6, 3, 16, 16, 3);
        Plate(g, Violet, -3, 6, 10, 10, 2);
        Pixel(g, Orchid, 2, 7, 5, 6);
        Pixel(g, Gold, -4, 4, 12, 3);
    }

    static void Headphone(Graphics g, int side, double phase, bool dance, double pulse)
    {
        var saved = g.Save();
        g.ScaleTransform(side, 1);
        Plate(g, Ink, 26, -12, 20, 35, 6);
        Plate(g, Amber, 29, -9, 14, 29, 3);
        Plate(g, Gold, 29, -9, 14, 24, 3);
        Pixel(g, Cream, 32, -9, 7, 3);
        Plate(g, Ink, 31, -4, 13, 20, 3);
        for (int i = 0; i < 3; i++)
        {
            int height = dance
                ? 3 + 3 * (int)Math.Round((1 + Math.Sin(phase * 2 + side * i)) * 1.4 + pulse)
                : 3 + i % 2 * 4;
            Pixel(g, dance ? (i == 1 ? Mint : Pink) : Orchid, 33 + i * 3, 11 - height, 2, height);
        }
        g.Restore(saved);
    }

    void Helmet(
        Graphics g,
        double t,
        double phase,
        bool happy,
        bool dance,
        bool held,
        bool left,
        bool walk,
        double pulse
    )
    {
        var saved = g.Save();
        g.TranslateTransform(9, -23);
        g.RotateTransform((float)(22 + Math.Sin(dance ? phase * 2 : t * 3) * (dance ? 16 : 6)));
        Pixel(g, Ink, -4, -17, 8, 19);
        Pixel(g, Orchid, -1, -17, 2, 19);
        Plate(g, Ink, -8, -24, 16, 15, 4);
        Plate(g, dance && pulse > .3 ? Frost : Gold, -5, -21, 10, 9, 2);
        Pixel(g, Cream, -3, -20, 4, 3);
        g.Restore(saved);

        Plate(g, Ink, -28, -29, 56, 38, 10);
        Plate(g, Indigo, -25, -26, 50, 36, 8);
        Pixel(g, Orchid, -16, -26, 32, 3);
        Plate(g, Ink, -34, -22, 68, 54, 10);
        Plate(g, Indigo, -31, -19, 62, 48, 8);
        Plate(g, Violet, -31, -19, 62, 43, 8);
        Plate(g, Orchid, -28, -19, 56, 38, 6);
        Pixel(g, Frost, -19, -19, 26, 3);
        Pixel(g, Frost, -24, -16, 6, 3);
        Plate(g, Ink, -27, -12, 54, 35, 7);
        Plate(g, Visor, -24, -9, 48, 29, 5);
        using (
            var glass = new System.Drawing.Drawing2D.LinearGradientBrush(
                new Rectangle(-22, -9, 44, 29),
                Indigo,
                Ink,
                68f
            )
        )
            g.FillEllipse(glass, -23, -9, 46, 28);
        Pixel(g, Indigo, -18, -9, 15, 2);
        Pixel(g, Indigo, -21, -7, 4, 3);
        Pixel(g, Frost, -6, 25, 12, 2);
        Pixel(g, Frost, -24, -14, 3, 3);
        Pixel(g, Violet, 24, 17, 4, 5);

        for (int side = -1; side <= 1; side += 2)
        {
            Headphone(g, side, phase, dance, pulse);
            int x = side * 12 + (walk || Duet ? (left ? -2 : 2) : 0);
            if (happy)
                Icon(g, Heart, x - 7, -3, Pink);
            else if (t % 4.3 < .13)
                Pixel(g, Mint, x - 5, 5, 10, 3);
            else if (dance && Math.Cos(phase) > .15)
            {
                Pixel(g, Mint, x - 6, 4, 3, 4);
                Pixel(g, Mint, x - 3, 1, 6, 4);
                Pixel(g, Mint, x + 3, 4, 3, 4);
            }
            else
            {
                Plate(g, Mint, x - 4, -3, 8, 13, 2);
                Pixel(g, Frost, x - 2, -2, 4, 4);
            }
            Pixel(g, Pink, side * 16 - 3, 12, 6, 3);
        }
        if (held || dance && Math.Sin(phase) > .5)
        {
            Plate(g, Coral, -4, 8, 8, 8, 2);
            Pixel(g, Pink, -2, 13, 4, 2);
        }
        else
        {
            Pixel(g, Frost, -5, 9, 3, 3);
            Pixel(g, Frost, 2, 9, 3, 3);
            Pixel(g, Frost, -2, 12, 4, 2);
        }
    }
}
