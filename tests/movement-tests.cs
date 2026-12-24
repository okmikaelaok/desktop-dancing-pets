using System;
using System.Drawing;
using System.Windows.Forms;

partial class Buddy
{
    void CheckMovement()
    {
        Rectangle area = new Rectangle(-1920, 40, 1920, 1040);
        foreach (double size in new[] { 1, 1.5, 2 })
        {
            var tl = DockPosition(area, DockSpot.TopLeft, size);
            var tr = DockPosition(area, DockSpot.TopRight, size);
            var bl = DockPosition(area, DockSpot.BottomLeft, size);
            var br = DockPosition(area, DockSpot.BottomRight, size);
            if (
                tl.X != bl.X
                || tr.X != br.X
                || tl.Y != tr.Y
                || bl.Y != br.Y
                || tl.X >= tr.X
                || tl.Y >= bl.Y
                || tl.X - 50 * size < area.Left
                || tr.X + 50 * size > area.Right
                || tl.Y - 135 * size < area.Top
                || br.Y != area.Bottom
            )
                throw new Exception("Corner bounds");
        }
        area = CurrentScreen().WorkingArea;
        party.Checked = true;
        ShowSettings();
        foreach (Control c in panel.Controls)
            if (c.Text == "Bottom right")
                ((Button)c).PerformClick();
        if (spot != DockSpot.BottomRight)
            throw new Exception("Dock selection");
        stillSince = Now - 18;
        restUntil = 0;
        TickPet();
        var target = DockPosition(area, spot, scale);
        if (!rhythm.Dancing || x != target.X || y != target.Y || visited || encounter.Active)
            throw new Exception("Dock did not hold during playback");
        string savedMonitor = monitor;
        spot = DockSpot.Free;
        monitor = "";
        LoadPrefs();
        if (spot != DockSpot.BottomRight || monitor != savedMonitor || monitor == "")
            throw new Exception("Saved corner");
        dockMenu.DropDownItems[0].PerformClick();
        if (spot != DockSpot.Free)
            throw new Exception("Release dock");
        x = area.Left + area.Width / 2;
        double start = x;
        left = true;
        for (int i = 0; i < 30; i++)
        {
            rhythm.Update(i / 30.0, 1.0 / 30, .4);
            Travel(area, 1.0 / 30);
        }
        if (start - x < 30)
            throw new Exception("No dance travel");
        x = area.Left + 50 * scale;
        Travel(area, .03);
        if (left)
            throw new Exception("Dance edge turn");
        System.IO.File.WriteAllText(System.IO.Path.Combine(folder, "preferences.txt"), "0410111");
        LoadPrefs();
        if (art.Kind != 0 || scale != 2 || !roam.Checked || party.Checked || spot != DockSpot.Free)
            throw new Exception("Legacy preferences");
    }
}
