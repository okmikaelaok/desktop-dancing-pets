using System;
using System.Drawing;
using System.Windows.Forms;

enum DockSpot
{
    Free,
    TopLeft,
    TopRight,
    BottomLeft,
    BottomRight,
}

partial class Buddy
{
    internal static readonly string[] SpotNames =
    {
        "Free",
        "Top left",
        "Top right",
        "Bottom left",
        "Bottom right",
    };
    readonly ToolStripMenuItem dockMenu = new ToolStripMenuItem("Dock position");
    DockSpot spot;
    string monitor = "";

    Screen CurrentScreen()
    {
        return Screen.FromPoint(new Point((int)x, (int)y - 2));
    }

    void AddDockMenu()
    {
        for (int i = 0; i < SpotNames.Length; i++)
        {
            DockSpot target = (DockSpot)i;
            dockMenu.DropDownItems.Add(
                SpotNames[i],
                null,
                delegate
                {
                    SetSpot(target);
                }
            );
        }
        ContextMenuStrip.Items.Add(dockMenu);
    }

    void SetSpot(DockSpot target)
    {
        StopDrift();
        spot = target;
        monitor = target == DockSpot.Free ? "" : CurrentScreen().DeviceName;
        encounter.Cancel();
        visited = dropped = art.Duet = art.Mog = false;
        returning = target == DockSpot.Free;
        stillSince = Now;
        restUntil = Now + .25;
        panel.Hide();
        Sync();
    }

    void RestoreScreen()
    {
        if (spot == DockSpot.Free)
            return;
        foreach (var screen in Screen.AllScreens)
        {
            if (screen.DeviceName != monitor)
                continue;
            x = screen.WorkingArea.Left + screen.WorkingArea.Width / 2;
            y = screen.WorkingArea.Bottom;
            break;
        }
    }

    static PointF DockPosition(Rectangle area, DockSpot target, double size)
    {
        bool right = target == DockSpot.TopRight || target == DockSpot.BottomRight;
        bool top = target == DockSpot.TopLeft || target == DockSpot.TopRight;
        double inset = Math.Min(area.Width * .5, 56 * size);
        return new PointF(
            (float)(right ? area.Right - inset : area.Left + inset),
            (float)(top ? Math.Min(area.Bottom, area.Top + 136 * size) : area.Bottom)
        );
    }

    void DragTo(Point point)
    {
        int dx = point.X - press.X,
            dy = point.Y - press.Y;
        if (!dragged && Math.Abs(dx) + Math.Abs(dy) <= 4)
            return;
        dragged = true;
        if (spot != DockSpot.Free)
            SetSpot(DockSpot.Free);
        x = anchor.X + dx;
        y = anchor.Y + dy;
    }

    Point? placed;

    void PlaceHere(Rectangle area)
    {
        x = Clamp(x, area.Left + 50 * scale, area.Right - 50 * scale);
        y = Clamp(y, area.Top + 135 * scale, area.Bottom);
        returning = false;
        StopDrift();
        if (roam.Checked)
        {
            placed = null;
            restUntil = Now + .5;
            if (y < area.Bottom)
                BeginDrift(area);
        }
        else
        {
            placed = new Point((int)x, (int)y);
        }
        Sync();
    }

    bool drifting;
    double startX,
        startY,
        driftTime,
        driftDuration,
        tilt;

    void StopDrift()
    {
        drifting = false;
        tilt = 0;
    }

    void BeginDrift(Rectangle area)
    {
        startX = x;
        startY = y;
        driftTime = 0;
        driftDuration = Clamp(.55 + (area.Bottom - y) / 560, .6, 3.8);
        drifting = true;
    }

    void Drift(Rectangle area, double dt)
    {
        driftTime += dt;
        double progress = Math.Min(1, driftTime / driftDuration);
        double eased = progress * progress * (3 - 2 * progress);
        double envelope = Math.Pow(Math.Sin(Math.PI * progress), 2);
        double phase = 2 * Math.PI * progress * Math.Max(1, driftDuration * .85);
        double amplitude = Math.Min(22 * scale, (area.Bottom - startY) * .18);
        x = Clamp(
            startX + amplitude * envelope * Math.Sin(phase),
            area.Left + 50 * scale,
            area.Right - 50 * scale
        );
        y = startY + (area.Bottom - startY) * eased;
        tilt = 7 * envelope * Math.Cos(phase);
        if (progress >= 1)
        {
            StopDrift();
            returning = false;
            restUntil = Now + .15;
        }
    }

    void ResumePosition(Rectangle area, double dt)
    {
        if (!roam.Checked && placed.HasValue)
        {
            Point home = placed.Value;
            if (area.Contains(home.X, home.Y - 1))
            {
                double tx = Clamp(home.X, area.Left + 50 * scale, area.Right - 50 * scale);
                double ty = Clamp(home.Y, area.Top + 135 * scale, area.Bottom);
                returning = !Go(tx, ty, dt * 300 * scale);
                return;
            }
        }
        if (roam.Checked && (drifting || y < area.Bottom))
        {
            if (!drifting)
                BeginDrift(area);
            Drift(area, dt);
            return;
        }
        if (returning)
        {
            returning = !Go(x, area.Bottom, dt * 300 * scale);
            return;
        }
        if (roam.Checked)
            Travel(area, dt);
    }

    void Travel(Rectangle area, double dt)
    {
        double speed = 48;
        if (rhythm.Dancing)
        {
            double lift = Math.Abs(Math.Sin(rhythm.Phase));
            speed =
                (46 + 58 * rhythm.Energy + 32 * rhythm.Pulse) * (.3 + 1.15 * lift) * rhythm.Pace;
        }
        else
            walking = true;
        x += (left ? -1 : 1) * dt * speed * scale;
        double margin = 50 * scale;
        if (x <= area.Left + margin || x >= area.Right - margin)
        {
            left = x >= area.Right - margin;
            restUntil = Now + (rhythm.Dancing ? .14 : 1 + random.NextDouble() * 2);
        }
    }
}
