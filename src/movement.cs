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
        spot = target;
        monitor = target == DockSpot.Free ? "" : CurrentScreen().DeviceName;
        encounter.Cancel();
        visited = returning = dropped = art.Duet = art.Mog = false;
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

    void Travel(Rectangle area, double dt)
    {
        double speed = 48;
        if (rhythm.Dancing)
        {
            double lift = Math.Abs(Math.Sin(rhythm.Phase));
            speed = (46 + 58 * rhythm.Energy + 32 * rhythm.Pulse) * (.3 + 1.15 * lift);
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
