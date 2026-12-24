using System;
using System.Drawing;
using System.Drawing.Drawing2D;

partial class Art
{
    public const int Duck = 4;
    static readonly Color Tangerine = Color.FromArgb(255, 157, 36),
        Sienna = Color.FromArgb(166, 69, 24);

    void Waddle(
        Graphics g,
        double t,
        double phase,
        bool walk,
        bool left,
        bool happy,
        bool held,
        bool dance,
        bool drifting,
        double hop
    )
    {
        bool stepping = walk && !held && !drifting;
        bool bouncing = dance && !stepping;
        double sway = stepping || dance ? Math.Sin(phase) : 0;
        double lift = sway * sway;
        int direction = left ? -1 : 1;
        double breath = Math.Sin(t * 2.7);
        double air = bouncing ? Math.Abs(sway) : 0;
        double squash = bouncing ? Math.Pow(1 - air, 3) * Math.Max(0, 1 - hop / 14) : 0;
        double height = hop * (1 - air) + 16 * air;
        g.TranslateTransform(0, (float)(held ? 0 : -height));
        for (int side = -1; side <= 1; side += 2)
        {
            double step = stepping ? Math.Max(0, -side * sway) : 0;
            double forward = stepping ? direction * side * Math.Cos(phase) * (dance ? 5 : 8) : 0;
            WebbedFoot(
                g,
                side,
                (float)(side * (19 + step * 4) + forward),
                (float)(-6 - step * (dance ? 8 : 6)),
                step
            );
        }

        double bob = bouncing ? 0 : lift * (dance ? 6 : 3);
        double lean = held ? Math.Sin(t * 5) * 5 : sway * (dance ? 10 : 8);
        double shift =
            sway
            * (
                bouncing ? 3
                : dance ? 6
                : 7
            );
        if (bouncing)
            g.ScaleTransform(
                (float)(1 + .065 * squash - .035 * air),
                (float)(1 - .11 * squash + .035 * air)
            );
        g.TranslateTransform((float)shift, (float)(-64 - bob));
        g.RotateTransform((float)lean);
        g.ScaleTransform((float)(1 + .025 * (1 - lift)), (float)(1 + .016 * breath + .035 * lift));
        SunnyBody(g, t, dance, sway);
        var face = g.Save();
        g.TranslateTransform(stepping ? direction * (dance ? 3 : 8) : 0, (float)(-2 * lift));
        double tilt =
            happy ? Math.Sin(t * 10) * 6
            : stepping || dance ? -lean * .5
            : Math.Pow(Math.Max(0, Math.Sin(t * 1.35)), 6) * 7;
        g.RotateTransform((float)tilt);
        SunnyFace(g, t, dance, sway, happy, held);
        if (Mog && !happy && !held)
            Sunglasses(g, -11, left);
        g.Restore(face);

        for (int side = -1; side <= 1; side += 2)
        {
            var wing = g.Save();
            double flap =
                drifting || held ? 80
                : happy ? 76 + 22 * Math.Sin(t * 16)
                : Mog ? (direction == side ? 110 : 32)
                : dance ? 58 + 32 * Math.Sin(phase * 2 - .5) + side * sway * 12
                : stepping ? 26 - side * sway * 18
                : 12 + 3 * breath;
            g.TranslateTransform(side * 44, 6);
            g.ScaleTransform(side, 1);
            g.RotateTransform((float)-flap);
            DuckWing(g);
            g.Restore(wing);
        }
    }

    static void SunnyBody(Graphics g, double t, bool dance, double swing)
    {
        var tuft = g.Save();
        g.TranslateTransform(0, -38);
        g.RotateTransform((float)(dance ? swing * 16 : Math.Sin(t * 3) * 5));
        for (int pass = 0; pass < 2; pass++)
        for (int side = -1; side <= 1; side += 2)
        {
            var feather = g.Save();
            g.RotateTransform(side * 32);
            if (pass == 0)
                Oval(g, Ink, 0, -6, 6, side < 0 ? 12 : 10);
            else
                Dome(g, 0, -6, 4, side < 0 ? 10 : 8, Gold, Amber);
            g.Restore(feather);
        }
        g.Restore(tuft);

        using (var body = new GraphicsPath())
        {
            body.AddBezier(0, -41, 32, -41, 54, -20, 54, 13);
            body.AddBezier(54, 13, 54, 45, 33, 56, 0, 56);
            body.AddBezier(0, 56, -33, 56, -54, 45, -54, 13);
            body.AddBezier(-54, 13, -54, -20, -32, -41, 0, -41);
            body.CloseFigure();
            using (var edge = new Pen(Ink, 5))
                g.DrawPath(edge, body);
            using (var light = new PathGradientBrush(body))
            {
                light.CenterPoint = new PointF(-10, -19);
                light.InterpolationColors = new ColorBlend
                {
                    Colors = new[] { Shade[Duck], Fur[Duck], Color.FromArgb(255, 251, 164) },
                    Positions = new[] { 0f, .3f, 1f },
                };
                g.FillPath(light, body);
            }
        }
    }

    static void SunnyFace(Graphics g, double t, bool dance, double swing, bool happy, bool held)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            int x = side * 20;
            if (happy)
                Icon(g, Heart, x - 7, -17, Pink);
            else if (t % 4.2 < .14 || dance && swing > .65)
            {
                using (var eye = new Pen(Ink, 3))
                    g.DrawArc(eye, x - 5, -14, 10, 12, 180, 180);
            }
            else
            {
                Oval(g, Ink, x, -11, 5, 6);
                Oval(g, Color.White, x - 1, -13, 2, 2);
                Pixel(g, Cyan, x + 1, -9, 2, 2);
            }
            Oval(g, Color.FromArgb(255, 168, 108), side * 25, -2, 5, 2);
        }
        DuckBill(g, held || happy || dance && swing < -.45);
    }

    static void DuckBill(Graphics g, bool open)
    {
        int gap = open ? 5 : 0;
        Oval(g, Color.FromArgb(62, 157, 72, 20), 0, 5 + gap, 13, 6);
        Oval(g, Sienna, 0, 1 + gap / 2, 15, 9 + gap / 2);
        if (open)
            Oval(g, Pink, 0, 5, 7, 3);
        Dome(g, 0, 4 + gap, 14, 6, Tangerine, Amber);
        using (
            var top = new LinearGradientBrush(new Rectangle(-15, -9, 30, 10), Gold, Tangerine, 90f)
        )
            g.FillPie(top, -15, -9, 30, 18, 180, 180);
        for (int s = -1; s <= 1; s += 2)
            Oval(g, Sienna, s * 5, -5, 2, 1);
    }

    static void WebbedFoot(Graphics g, int side, float x, float y, double step)
    {
        var pose = g.Save();
        g.TranslateTransform(x, y);
        g.ScaleTransform(side, 1);
        g.RotateTransform((float)(6 - 34 * step));
        Oval(g, Ink, 0, -3, 10, 8);
        for (int i = -1; i <= 1; i++)
            Oval(g, Ink, i * 6, i == 0 ? 2 : 1, 6, 5);
        Oval(g, Amber, 0, -3, 8, 6);
        for (int i = -1; i <= 1; i++)
            Dome(g, i * 6, i == 0 ? 2 : 1, 4, 3, Tangerine, Amber);
        g.Restore(pose);
    }

    static void DuckWing(Graphics g)
    {
        g.ScaleTransform(.96f, .88f);
        Oval(g, Ink, 3, 9, 11, 17);
        for (int i = -1; i <= 1; i++)
            Oval(g, Ink, 3 + i * 5, 21 - Math.Abs(i) * 3, 6, 9);
        for (int i = -1; i <= 1; i++)
            Oval(g, Shade[Duck], 3 + i * 5, 21 - Math.Abs(i) * 3, 4, 7);
        Dome(g, 3, 10, 9, 16, Fur[Duck], Shade[Duck]);
    }
}
