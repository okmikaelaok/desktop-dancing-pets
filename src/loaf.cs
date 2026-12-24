using System;
using System.Drawing;
using System.Drawing.Drawing2D;

partial class Art
{
    void Loaf(Graphics g)
    {
        using (var shape = new GraphicsPath())
        {
            shape.AddBezier(-57, -43, -57, -74, -40, -91, -15, -91);
            shape.AddBezier(-15, -91, 25, -91, 57, -79, 57, -47);
            shape.AddBezier(57, -47, 57, -17, 41, -12, 9, -11);
            shape.AddBezier(9, -11, -34, -8, -57, -14, -57, -43);
            shape.CloseFigure();
            using (var edge = new Pen(Ink, 5))
                g.DrawPath(edge, shape);
            using (var light = new PathGradientBrush(shape))
            {
                light.CenterPoint = new PointF(-19, -64);
                light.InterpolationColors = new ColorBlend
                {
                    Colors =
                        Kind == Cat
                            ? new[]
                            {
                                Color.FromArgb(207, 122, 33),
                                Color.FromArgb(251, 187, 49),
                                Color.FromArgb(255, 221, 115),
                            }
                            : new[] { Toast, Caramel, Color.FromArgb(255, 215, 157) },
                    Positions = new[] { 0f, .35f, 1f },
                };
                g.FillPath(light, shape);
            }
            var clip = g.Save();
            g.SetClip(shape, CombineMode.Intersect);
            if (Kind == Cat)
                TabbyMarkings(g);
            using (var bib = new GraphicsPath())
            using (
                var cream = new LinearGradientBrush(
                    new Rectangle(-60, -62, 120, 56),
                    Cream,
                    BiscuitShade,
                    78f
                )
            )
            {
                if (Kind == Cat)
                    bib.AddBezier(-59, -26, -35, -16, 16, -14, 60, -31);
                else
                    bib.AddBezier(-59, -60, -35, -49, 12, -45, 60, -52);
                bib.AddLine(bib.GetLastPoint(), new PointF(60, 0));
                bib.AddLine(60, 0, -59, 0);
                cream.Blend = new Blend
                {
                    Factors = new[] { 0f, .12f, 1f },
                    Positions = new[] { 0f, .6f, 1f },
                };
                g.FillPath(cream, bib);
            }
            g.Restore(clip);
        }
    }

    static void LoafPaw(Graphics g, int x, bool near, double stride, bool dancing)
    {
        int lift = (int)(Math.Max(0, stride) * (dancing ? 13 : 5));
        int slide = (int)(dancing ? Math.Max(0, stride) * (near ? -5 : 5) : stride * 5);
        x += slide;
        int y = (near ? -9 : -13) - lift;
        Oval(g, Ink, x, y - 5, 10, 15);
        Dome(g, x, y - 5, 8, 13, near ? Cream : Color.Bisque, BiscuitShade);
        if (near)
            Oval(g, Color.FromArgb(251, 236, 212), x, y - 13, 9, 8);
        for (int i = -1; i <= 1; i += 2)
            Pixel(g, BiscuitShade, x + i * 3 - 1, y + 3, 2, 4);
    }

    void DrawLoaf(
        Graphics g,
        double t,
        double phase,
        bool walk,
        bool left,
        bool happy,
        bool held,
        bool dance,
        double hop
    )
    {
        if (!left)
            g.ScaleTransform(-1, 1);
        double stride = !held && (walk || dance) ? Math.Sin(phase) : 0;
        double lift = stride * stride;
        double bob = dance ? 7 * lift : Math.Abs(stride) * 2;
        double flop = dance ? 13 * Math.Sin(phase * 2 - .7) : 0;
        g.TranslateTransform(0, (float)-hop);
        LoafPaw(g, -39, false, stride, dance);
        LoafPaw(g, 21, false, -stride, dance);
        var body = g.Save();
        g.TranslateTransform((float)(dance ? stride * 4 : 0), (float)(-bob + Math.Sin(t * 3) * .7));
        if (dance)
        {
            g.TranslateTransform(0, -44);
            g.RotateTransform((float)(-stride * 5));
            g.TranslateTransform(0, 44);
            g.ScaleTransform((float)(1.04 - .07 * lift), (float)(.94 + .10 * lift));
        }
        else
            g.RotateTransform((float)stride);
        if (Kind == Cat)
            Cheddar(g, t, stride, happy, held, dance);
        else
            Biscuit(g, t, stride, happy, held, dance, flop);
        g.Restore(body);
        LoafPaw(g, -10, true, -stride, dance);
        LoafPaw(g, 41, true, stride, dance);
    }
}
