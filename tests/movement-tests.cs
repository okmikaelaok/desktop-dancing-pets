using System;
using System.Drawing;
using System.Windows.Forms;

partial class Buddy
{
    void CheckPlacement()
    {
        var area = Screen.PrimaryScreen.WorkingArea;
        var point = new Point(area.Right - 100, area.Bottom - 75);
        finder.MarkDesktop(point);
        Sync();
        finder.Forget();
        LoadPrefs();
        if (finder.SavedSpot != point.X + "," + point.Y)
            throw new Exception("Saved meeting spot");
        finder.Forget();
        Sync();
        LoadPrefs();
        if (finder.SavedSpot != "")
            throw new Exception("Forget meeting spot");
        social.Checked = false;
        roam.Checked = false;
        x = area.Left + area.Width / 2;
        y = area.Bottom - 320;
        PlaceHere(area);
        var saved = new Point((int)x, (int)y);
        if (roam.Checked || placed != saved)
            throw new Exception("Free placement");
        placed = null;
        LoadPrefs();
        if (placed != saved)
            throw new Exception("Saved placement");
        stillSince = Now;
        restUntil = 0;
        TickPet();
        if (y != saved.Y || x != saved.X)
            throw new Exception("Unexpected motion after placement");
        var pointer = new Point(saved.X, saved.Y - 75);
        var away = new Point(area.Left, area.Top);
        Hover(away, 10);
        hoverPointer = pointer;
        Hover(pointer, 11);
        Hover(pointer, 12);
        if (panel.Visible)
            throw new Exception("Pet moved under stationary pointer");
        visited = true;
        Hover(away, 13);
        Hover(pointer, 14);
        Hover(pointer, 15);
        visited = false;
        returning = true;
        Hover(pointer, 16);
        if (panel.Visible)
            throw new Exception("Cursor chase opened settings");
        x += 200;
        y -= 100;
        for (int i = 0; i < 80; i++)
            ResumePosition(area, .03);
        if (returning || x != saved.X || y != saved.Y)
            throw new Exception("Return after visit");
        Hover(pointer, 17);
        if (panel.Visible)
            throw new Exception("Menu opened after chase");
        Hover(away, 18);
        Hover(pointer, 19);
        Hover(pointer, 20);
        if (!panel.Visible)
            throw new Exception("Intentional hover failed");
        panel.Hide();
        SetSpot(DockSpot.TopRight);
        TickPet();
        if (y != DockPosition(area, DockSpot.TopRight, scale).Y)
            throw new Exception("Placement overrides docking");
        SetSpot(DockSpot.Free);
        roam.Checked = true;
        if (placed.HasValue)
            throw new Exception("Resume walking");
        CheckDrift(area);
        Home();
    }

    void CheckDrift(Rectangle area)
    {
        foreach (double dt in new[] { .016, .03, .1 })
        {
            x = area.Left + area.Width / 2;
            y = area.Bottom - 350;
            double initialX = x,
                initialY = y,
                release = Now;
            PlaceHere(area);
            if (!roam.Checked || !drifting || placed.HasValue || restUntil - release < .49)
                throw new Exception("Walking release delay");
            stillSince = Now;
            TickPet();
            if (x != initialX || y != initialY)
                throw new Exception("Moved during delay");
            double maxSway = 0,
                fastest = 0,
                first = 0,
                lastStep = 0;
            for (int i = 0; i < 300 && drifting; i++)
            {
                double before = y;
                ResumePosition(area, dt);
                if (y < before || y > area.Bottom)
                    throw new Exception("Drift overshoot");
                if (i == 0)
                    first = y - before;
                lastStep = y - before;
                fastest = Math.Max(fastest, lastStep);
                maxSway = Math.Max(maxSway, Math.Abs(x - initialX));
            }
            if (
                drifting
                || maxSway < 3
                || y != area.Bottom
                || Math.Abs(x - initialX) > .01
                || first >= fastest
                || lastStep >= fastest
            )
                throw new Exception("Drift easing or landing");
            ResumePosition(area, dt);
            if (x == initialX)
                throw new Exception("Walking did not resume");
        }
        y = area.Bottom - 250;
        PlaceHere(area);
        SetSpot(DockSpot.TopRight);
        if (drifting || tilt != 0)
            throw new Exception("Dock interrupts drift");
        SetSpot(DockSpot.Free);
    }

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
