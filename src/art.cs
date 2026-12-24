using System;
using System.Drawing;
using System.Drawing.Drawing2D;

partial class Art
{
    public const int W = 164,
        H = 158;
    static Color Ink = Color.FromArgb(8, 13, 39),
        Cyan = Color.FromArgb(181, 255, 255),
        Pink = Color.FromArgb(255, 137, 186),
        Gold = Color.FromArgb(255, 220, 112);

    static void Pixel(Graphics g, Color color, int x, int y, int w, int h)
    {
        using (var brush = new SolidBrush(color))
            g.FillRectangle(brush, x, y, w, h);
    }

    static readonly string[] Heart =
    {
        "0110110",
        "1111111",
        "1111111",
        "0111110",
        "0011100",
        "0001000",
    };
    static readonly string[] Note =
    {
        "0011111",
        "0011111",
        "0010001",
        "0010001",
        "1110111",
        "1110111",
    };
    static readonly string[] Star = { "00100", "00100", "11111", "00100", "00100" };

    static void Icon(Graphics g, string[] pattern, int x, int y, Color color)
    {
        for (int p = 1; p >= 0; p--)
        for (int j = 0; j < pattern.Length; j++)
        for (int i = 0; i < pattern[j].Length; i++)
            if (pattern[j][i] == '1')
                Pixel(g, p == 1 ? Ink : color, x + 2 * i - p, y + 2 * j - p, 2 + 2 * p, 2 + 2 * p);
    }

    public bool Duet,
        Mog;
    public int Kind;
    public static readonly string[] Names = { "Rammy", "Cheddar", "Mochi", "Clover" };
    static readonly Color[] Fur =
    {
        Ink,
        Color.FromArgb(255, 181, 99),
        Color.FromArgb(255, 229, 243),
        Color.FromArgb(139, 230, 161),
    };
    static readonly Color[] Shade =
    {
        Ink,
        Color.FromArgb(219, 109, 66),
        Color.FromArgb(215, 151, 194),
        Color.FromArgb(63, 164, 119),
    };
    static Color Cream = Color.FromArgb(255, 249, 224);

    // Stepped contours keep the new pets on the same pixel grid as Rammy.
    void Puff(Graphics g, int x, int y, int w, int h, Color fill)
    {
        for (int p = 0; p < 3; p++)
        {
            int size = 3 - p * 3;
            Color c =
                p == 0 ? Ink
                : p == 1 ? Shade[Kind]
                : fill;
            int top = y - h - size - (p == 2 ? 3 : 0);
            int height = 2 * (h + size);
            for (int j = 0; j < height; j += 3)
            {
                double d = (j + 1.5) * 2 / height - 1;
                int width = 3 * (int)Math.Round((w + size) * Math.Sqrt(1 - d * d) / 3);
                Pixel(g, c, x - width, top + j, width * 2, 3);
            }
        }
    }

    void Animal(Graphics g, double t, double phase, bool happy, bool dance, bool held)
    {
        Color fur = Fur[Kind];
        bool frog = Kind == 3;
        for (int s = -1; s <= 1; s += 2)
        {
            var ear = g.Save();
            g.TranslateTransform(s * 18, -12);
            g.RotateTransform((float)(s * (12 + 7 * Math.Sin(phase))));
            if (Kind == 1)
            {
                for (int j = 0; j < 9; j++)
                {
                    int w = 3 + j * 2;
                    Pixel(g, Ink, -w, -25 + j * 3, w * 2, 3);
                    if (j > 0)
                        Pixel(g, fur, 3 - w, -25 + j * 3, w * 2 - 6, 3);
                    if (j > 2)
                        Pixel(g, Pink, 7 - w, -25 + j * 3, 2 * w - 14, 3);
                }
            }
            else if (Kind == 2)
            {
                Puff(g, 0, -12, 9, 21, fur);
                Pixel(g, Pink, -3, -26, 6, 25);
            }
            else
                Puff(g, 0, 0, 15, 15, fur);
            g.Restore(ear);
        }
        Puff(g, 0, 5, 36, 24, fur);
        if (Kind == 1)
            for (int j = -1; j <= 1; j++)
                Pixel(g, Shade[Kind], j * 8 - 2, -17, 5, j == 0 ? 10 : 7);
        if (!frog)
        {
            Pixel(g, Cream, -10, 9, 20, 10);
            Pixel(g, Cream, -7, 7, 14, 14);
        }
        for (int s = -1; s <= 1; s += 2)
        {
            int x = s * (frog ? 18 : 14),
                y = frog ? -10 : 4;
            if (frog)
            {
                Pixel(g, fur, x - 10, y - 8, 20, 14);
                Pixel(g, fur, x - 7, y - 11, 14, 4);
            }
            if (happy)
                Icon(g, Heart, x - 7, y - 6, Pink);
            else if (t % 3.8 < .16 || dance && Math.Cos(phase) > .15)
            {
                Pixel(g, Ink, x - 6, y, 12, 3);
                Pixel(g, Ink, x - 3, y - 3, 6, 3);
            }
            else
            {
                Pixel(g, Ink, x - 4, y - 5, 8, 11);
                Pixel(g, Color.White, x - 2, y - 4, 3, 4);
            }
            Pixel(g, Pink, s * 23 - 5, frog ? 1 : 10, 10, 5);
            if (Kind == 1)
                Pixel(g, Ink, s * 33 - 7, 9, 14, 2);
        }
        int mouth = frog ? 3 : 12;
        Pixel(g, Ink, -3, mouth, 6, held ? 7 : 3);
        if (!held)
            for (int s = -1; s <= 1; s += 2)
                Pixel(g, Ink, s * 4 - 1, mouth - 2, 3, 3);
        if (Kind == 2)
            Icon(g, Star, 20, -21, Gold);
        if (frog)
            for (int s = -1; s <= 1; s += 2)
                Pixel(g, Shade[Kind], s * 5 - 1, -5, 3, 3);
    }

    public void Paint(
        Graphics g,
        double t,
        Rhythm r,
        bool walk,
        bool left,
        double affection,
        bool held,
        bool drifting = false,
        double tilt = 0
    )
    {
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        bool happy = affection < 1.35,
            dance = (Duet || r.Dancing) && !held && !drifting;
        double phase = dance ? r.Phase : t * 9,
            swing = Math.Sin(phase);
        double hop = happy
            ? Math.Abs(Math.Sin(affection * 7)) * Math.Max(0, 1 - affection) * 18
            : 0;
        double bounce = held
            ? 0
            : hop
                + (
                    dance
                        ? Math.Abs(swing) * ((Duet ? 10 : 5) + 7 * r.Energy) * r.Pace
                            + 7 * r.Pulse * r.Pace
                    : walk ? 4 * Math.Abs(swing)
                    : 0
                );
        double sway =
            held ? Math.Sin(t * 5) * 3
            : dance ? swing * (r.Bpm > 0 && r.Bpm < 95 ? 10 : 7)
            : walk ? swing * 2
            : 0;
        if (!held && !drifting)
            using (var shadow = new SolidBrush(Color.FromArgb(65, 13, 14, 48)))
                g.FillEllipse(shadow, 55 + (int)bounce / 3, 151, 54 - (int)bounce * 2 / 3, 6);
        g.TranslateTransform(82, 154);
        if (drifting)
            g.RotateTransform((float)tilt);
        for (int i = 0; i < 2; i++)
        {
            int side = i * 2 - 1;
            double step = walk || dance ? swing * side : 0;
            Pixel(
                g,
                Ink,
                -3 + side * 9,
                (int)(-18 - bounce),
                7,
                (int)(11 + bounce - hop - (dance ? bounce * .5 : 0) - Math.Max(0, step) * 6)
            );
            if (Kind != 0)
                Puff(
                    g,
                    -10 + i * 20 + (int)(step * 4),
                    (int)(-9 - hop - Math.Max(0, step) * 6 - (dance ? bounce * .5 : 0)),
                    9,
                    6,
                    Cream
                );
            else
                Boot(g, side, step, hop, bounce, dance);
        }
        g.TranslateTransform((float)(sway * .5), (float)-bounce);
        if (Kind != 0)
        {
            Puff(g, 0, -24, 18, 15, Fur[Kind]);
            Pixel(g, Cream, -8, -28, 16, 13);
            Icon(g, Heart, -7, -31, Pink);
        }
        else
            Battery(g, dance && Math.Abs(swing) > .6);
        var torso = g.Save();
        g.TranslateTransform(
            (float)(
                sway * .55
                + (left ? -1 : 1)
                    * (
                        Duet ? 4
                        : walk ? 2
                        : 0
                    )
            ),
            (float)(-63 + 1.4 * Math.Sin(3 * t))
        );
        g.RotateTransform(
            (float)(sway * 1.35 + (Duet ? (left ? -7 : 7) : 0) + (happy ? 7 * Math.Sin(10 * t) : 0))
        );
        if (Kind != 0)
            Animal(g, t, phase, happy, dance, held);
        else
            Helmet(g, t, phase, happy, dance, held, left, walk, r.Pulse);
        if (Mog && !happy && !held)
        {
            int eye = Kind == 3 ? -10 : 5;
            Pixel(g, Ink, -26, eye - 5, 52, 4);
            for (int side = -1; side <= 1; side += 2)
            {
                int lens = side * 12;
                Pixel(g, Ink, lens - 10, eye - 3, 20, 8);
                Pixel(g, Ink, lens - 7, eye + 5, 14, 3);
                for (int j = 0; j < 3; j++)
                    Pixel(g, Cyan, lens - 2 - j * 2, eye - 3 + j * 2, 4, 2);
            }
            Icon(g, Star, left ? -36 : 25, eye - 13, Gold);
        }
        g.Restore(torso);
        for (int i = 0; i < 2; i++)
        {
            int side = i * 2 - 1;
            var saved = g.Save();
            g.TranslateTransform(17 * side, -29);
            g.RotateTransform(
                (float)(
                    -side
                    * (
                        drifting ? 80 + side * tilt * 2
                        : held ? 100
                        : happy ? 82 + 22 * Math.Sin(16 * t)
                        : Mog ? (left == (side < 0) ? 105 : 26)
                        : dance ? 66 + side * swing * 48 + (r.Bpm >= 140 ? 18 * r.Pulse : 0)
                        : walk ? 20 + side * swing * 24
                        : 5 + 4 * Math.Sin(t * 3)
                    )
                )
            );
            if (Kind != 0)
                Puff(g, side * 4, 5, 6, 9, Fur[Kind]);
            else
                Glove(g, side);
            g.Restore(saved);
        }
        g.ResetTransform();
        if (happy || dance)
            for (int i = 0; i < 3; i++)
            {
                double q = ((happy ? affection : t * .85) + i * .33) % 1;
                int x =
                    (
                        i == 0 ? 17
                        : i == 1 ? 128
                        : 100
                    ) + (int)(6 * Math.Sin(q * 6));
                int y = (i == 2 ? 44 : 78) - (int)(q * 41);
                Icon(
                    g,
                    i == 2 ? Star
                        : happy ? Heart
                        : Note,
                    x,
                    y,
                    i == 2 ? Gold
                        : happy ? Pink
                        : Cyan
                );
            }
    }
}
