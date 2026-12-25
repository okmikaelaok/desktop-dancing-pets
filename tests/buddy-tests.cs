using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

partial class Buddy
{
    void CheckMenuDismissal()
    {
        var menu = ContextMenuStrip;
        var away = new Point(-9999, -9999);
        foreach (var parent in new[] { sizes, dockMenu })
        {
            menu.Show(new Point(200, 200));
            if (!menu.Visible)
                throw new Exception("Context menu did not open");
            CheckMenu(away, 1, MouseButtons.None);
            CheckMenu(away, 1.2, MouseButtons.None);
            if (!menu.Visible)
                throw new Exception("Menu closed during pointer travel");
            parent.ShowDropDown();
            var bounds = parent.DropDown.Bounds;
            CheckMenu(new Point(bounds.Left + 10, bounds.Top + 10), 2, MouseButtons.None);
            if (!parent.DropDown.Visible || !menu.Visible)
                throw new Exception("Submenu closed early");
            CheckMenu(away, 3, MouseButtons.None);
            CheckMenu(away, 3.5, MouseButtons.None);
            if (menu.Visible || parent.DropDown.Visible)
                throw new Exception("Menu stuck open");
        }
        menu.Show(new Point(200, 200));
        CheckMenu(away, 4, MouseButtons.Left);
        if (menu.Visible)
            throw new Exception("Outside click did not dismiss menu");
        Point over = new Point((int)x, (int)y - 60);
        Hover(over, 5);
        Hover(over, 6);
        if (panel.Visible)
            throw new Exception("Hover panel reopened on dismissal");
    }

    void CheckTrayMenu()
    {
        var menu = ContextMenuStrip;
        menu.Show(new Point(200, 200));
        outsideMenuSince = -1;
        var beside = new Point(menu.Bounds.Left + 20, menu.Bounds.Bottom);
        CheckMenu(beside, 1, MouseButtons.None);
        CheckMenu(beside, 1.5, MouseButtons.None);
        if (!menu.Visible)
            throw new Exception("Tray menu closed beside a resting pointer");
        CheckMenu(beside, 2, MouseButtons.Left);
        if (menu.Visible)
            throw new Exception("Click beside the menu did not dismiss it");
        menu.Show(new Point(200, 200));
        var far = new Point(beside.X, beside.Y + 80);
        CheckMenu(far, 3, MouseButtons.None);
        CheckMenu(far, 3.5, MouseButtons.None);
        if (menu.Visible)
            throw new Exception("Tray menu stuck open");
    }

    void CheckSettingsFromTray()
    {
        var away = new Point(-9999, -9999);
        returning = false;
        ShowSettings();
        double opened = Now;
        Hover(away, opened + 5);
        if (!panel.Visible)
            throw new Exception("Settings closed before the pointer arrived");
        var inside = new Point(panel.Left + 20, panel.Top + 20);
        Hover(inside, opened + 6);
        Hover(away, opened + 6.4);
        if (!panel.Visible)
            throw new Exception("Settings closed during pointer travel");
        Hover(away, opened + 7);
        if (panel.Visible)
            throw new Exception("Settings stuck open after a visit");
        Hover(away, opened + 7.5);
        var over = new Point((int)x, (int)y - 60);
        Hover(over, opened + 8);
        Hover(over, opened + 8.5);
        if (!panel.Visible)
            throw new Exception("Hover did not open settings");
        Hover(away, opened + 9.5);
        if (panel.Visible)
            throw new Exception("Brief hover left settings open");
        ShowSettings();
        Hover(away, opened + 10, MouseButtons.Left);
        if (panel.Visible)
            throw new Exception("Outside click did not dismiss settings");
    }

    void CheckVisits()
    {
        var area = new Rectangle(0, 0, 1920, 1080);
        var pet = new Rectangle(1400, 920, 160, 160);
        var pointer = new Point(370, 420);
        stillSince = restUntil = 0;
        x = 1330;
        y = 1080;
        left = false;
        rhythm.Update(.03, .6);
        for (int i = 0; i < 30 && !art.Duet; i++)
        {
            Travel(area, .03);
            UpdateVisit(pet, pointer, area, 1 + i * .03, false);
        }
        if (!rhythm.Dancing || !art.Duet || !art.Mog || visited)
            throw new Exception("Dancing contact");
        UpdateVisit(pet, pointer, area, 9, false);
        if (art.Duet || !returning)
            throw new Exception("Resume travel");
        x = 1000;
        rhythm.Update(.03, 0);
        UpdateVisit(pet, pointer, area, 23, false);
        if (encounter.Active)
            throw new Exception("Early visit");
        UpdateVisit(pet, pointer, area, 24, false);
        if (!visited || art.Duet)
            throw new Exception("Approach cursor");
        Go(encounter.Target.X, encounter.Target.Y, 3000);
        UpdateVisit(pet, pointer, area, 26, false);
        if (!art.Duet || art.Mog || !visited || rhythm.Dancing)
            throw new Exception("Cursor dance in silence");
        UpdateVisit(pet, pointer, area, 32, false);
        if (visited || art.Duet || !returning)
            throw new Exception("Cursor routine ends");
        UpdateVisit(pet, pointer, area, 47, false);
        if (visited || !encounter.Active)
            throw new Exception("Alternate to pet");
        Go(encounter.Target.X, encounter.Target.Y, 3000);
        UpdateVisit(pet, pointer, area, 50, false);
        if (!art.Duet || !art.Mog)
            throw new Exception("Pet pose");
        UpdateVisit(Rectangle.Empty, pointer, area, 51, false);
        UpdateVisit(Rectangle.Empty, pointer, area, 66, false);
        Go(encounter.Target.X, encounter.Target.Y, 3000);
        UpdateVisit(Rectangle.Empty, pointer, area, 68, false);
        if (!visited || !art.Duet)
            throw new Exception("Cursor fallback");
        last = new Point(-9999, -9999);
        TickPet();
        if (visited || art.Duet || encounter.Active)
            throw new Exception("Cursor movement cancels visit");
        Home();
    }

    static void CheckClassicDance()
    {
        var steady = new Rhythm();
        var edm = new Rhythm();
        for (int i = 0; i < 400; i++)
        {
            steady.Update(.03, .04);
            edm.Update(.03, i % 11 == 0 ? 1 : .15);
            if (!steady.Dancing || !edm.Dancing || steady.Phase != edm.Phase)
                throw new Exception("Playback peaks changed the classic dance");
        }
        edm.Update(.03, 0, true);
        if (!edm.Dancing)
            throw new Exception("Continuous dance stopped during silence");
        edm.Update(.03, 0);
        if (edm.Dancing)
            throw new Exception("Silent playback did not stop the dance");
    }

    static void RunTests()
    {
        CheckClassicDance();
        EncounterTests.Run();
        using (var b = new Buddy(true))
        {
            Exception failure = null;
            b.Shown += delegate
            {
                b.BeginInvoke(
                    new Action(
                        delegate
                        {
                            try
                            {
                                RunWindowTests(b);
                            }
                            catch (Exception error)
                            {
                                failure = error;
                            }
                            finally
                            {
                                b.Close();
                            }
                        }
                    )
                );
            };
            Application.Run(b);
            if (failure != null)
                throw new Exception("Window tests failed", failure);
        }
    }

    static void RunWindowTests(Buddy b)
    {
        b.timer.Stop();
        b.TickPet();
        string report = "Outputs " + b.audio.Count + " " + b.audio.Error + " bounds " + b.Bounds;
        NativeRect rect;
        GetWindowRect(b.Handle, out rect);
        report +=
            " actual " + rect.l + "," + rect.t + " " + (rect.r - rect.l) + "x" + (rect.b - rect.t);
        b.CheckVisits();
        report += " dancing contact, idle pet and cursor visits passed";
        double max = 0;
        for (int k = 0; k < 65; k++)
        {
            double peak = b.audio.Peak(b.Now);
            max = Math.Max(max, peak);
            b.rhythm.Update(.02, peak);
            System.Threading.Thread.Sleep(20);
        }
        report += " peak " + max + " live dance=" + b.rhythm.Dancing;
        using (var sheet = new Bitmap(Art.W * Art.Names.Length, Art.H))
        using (var g = Graphics.FromImage(sheet))
        {
            g.Clear(Color.FromArgb(39, 40, 63));
            for (int i = 0; i < Art.Names.Length; i++)
            {
                for (int j = 0; j < 90; j++)
                    b.rhythm.Update(1.0 / 30, i == 2 && j % 15 != 0 ? .42 : 0);
                if (b.rhythm.Dancing != (i == 2))
                    throw new Exception("Dance transition");
                b.art.Kind = i;
                using (var f = Graphics.FromImage(b.frame))
                {
                    f.Clear(Color.Transparent);
                    b.art.Paint(f, 2.26, b.rhythm, i == 1, true, i == 3 ? .3 : 3, false);
                }
                g.DrawImageUnscaled(b.frame, i * Art.W, 0);
            }
            sheet.Save("preview.png", ImageFormat.Png);
        }
        using (var lineup = new Bitmap(Art.W * Art.Names.Length, Art.H))
        using (var canvas = Graphics.FromImage(lineup))
        {
            canvas.Clear(Color.FromArgb(30, 31, 51));
            for (int i = 0; i < Art.Names.Length; i++)
            {
                b.art.Kind = i;
                using (var f = Graphics.FromImage(b.frame))
                {
                    f.Clear(Color.Transparent);
                    b.art.Paint(f, 2, new Rhythm(), false, false, 10, false);
                }
                if (b.frame.GetPixel(82, 91).A == 0 || b.frame.GetPixel(82, 132).A == 0)
                    throw new Exception("Missing face or body for " + Art.Names[i]);
                canvas.DrawImageUnscaled(b.frame, i * Art.W, 0);
            }
            lineup.Save("pets.png", ImageFormat.Png);
        }
        using (var poses = new Bitmap(Art.W * 4, Art.H))
        using (var canvas = Graphics.FromImage(poses))
        {
            canvas.Clear(Color.FromArgb(30, 31, 51));
            b.art.Kind = Art.Duck;
            for (int i = 0; i < 4; i++)
            {
                var dance = new Rhythm { Dancing = i > 0, Phase = i * Math.PI / 2 };
                using (var f = Graphics.FromImage(b.frame))
                {
                    f.Clear(Color.Transparent);
                    b.art.Paint(f, 2, dance, false, false, i == 2 ? .2 : 10, false);
                }
                if (
                    b.frame.GetPixel(82, 110).A == 0
                    || b.frame.GetPixel(0, 90).A != 0
                    || b.frame.GetPixel(Art.W - 1, 90).A != 0
                )
                    throw new Exception("Sunny pose bounds");
                canvas.DrawImageUnscaled(b.frame, i * Art.W, 0);
            }
            poses.Save("sunny.png", ImageFormat.Png);
            using (var f = Graphics.FromImage(b.frame))
                for (int i = 0; i < 96; i++)
                {
                    double phase = i * Math.PI / 16;
                    var dance = new Rhythm { Dancing = i < 64, Phase = phase };
                    f.Clear(Color.Transparent);
                    b.art.Paint(f, phase / 9, dance, i >= 32, i >= 64, 10, false);
                    if (i % 16 == 8)
                    {
                        bool leftDown = b.frame.GetPixel(63, 152).A == 255;
                        bool rightDown = b.frame.GetPixel(101, 152).A == 255;
                        if (i < 32)
                        {
                            if (
                                leftDown
                                || rightDown
                                || b.frame.GetPixel(63, 136).A != 255
                                || b.frame.GetPixel(101, 136).A != 255
                            )
                                throw new Exception("Sunny bounce");
                        }
                        else if (leftDown != (i % 32 == 24) || rightDown != (i % 32 == 8))
                            throw new Exception("Sunny waddle");
                    }
                    for (int y = 0; y < Art.H; y++)
                        if (b.frame.GetPixel(0, y).A != 0 || b.frame.GetPixel(Art.W - 1, y).A != 0)
                            throw new Exception("Sunny wing clipped");
                }
        }
        foreach (int kind in new[] { Art.Dog, Art.Cat })
            using (var poses = new Bitmap(Art.W * 5, Art.H))
            using (var canvas = Graphics.FromImage(poses))
            {
                canvas.Clear(Color.FromArgb(30, 31, 51));
                b.art.Kind = kind;
                for (int i = 0; i < 5; i++)
                {
                    var dance = new Rhythm
                    {
                        Dancing = i == 2 || i == 3,
                        Phase = i == 2 ? Math.PI / 2 : -Math.PI / 2,
                    };
                    using (var f = Graphics.FromImage(b.frame))
                    {
                        f.Clear(Color.Transparent);
                        b.art.Paint(f, 2, dance, i == 1, i != 1, i == 4 ? .2 : 10, false);
                    }
                    if (i == 2 || i == 3)
                    {
                        bool frontDown = b.frame.GetPixel(72, 150).A == 255;
                        bool backDown = b.frame.GetPixel(123, 150).A == 255;
                        if (frontDown != (i == 2) || backDown != (i == 3))
                            throw new Exception(Art.Names[kind] + " paw alternation");
                    }
                    int baseY = i == 4 ? 118 : 132;
                    if (b.frame.GetPixel(82, 110).A == 0 || b.frame.GetPixel(82, baseY).A == 0)
                        throw new Exception(Art.Names[kind] + " body");
                    canvas.DrawImageUnscaled(b.frame, i * Art.W, 0);
                }
                poses.Save(Art.Names[kind].ToLowerInvariant() + ".png", ImageFormat.Png);
            }
        CheckRammy();
        EncounterTests.Preview(b.art);
        var r = new Rhythm();
        r.Update(.03, .5);
        if (!r.Dancing)
            throw new Exception("Start");
        r.Update(.03, 0);
        if (r.Dancing)
            throw new Exception("Stop");
        Point center = new Point((int)b.x, (int)b.y - 80);
        b.Hover(new Point(-9999, -9999), 9);
        b.Hover(center, 10);
        b.Hover(center, 10.5);
        if (!b.panel.Visible)
            throw new Exception("Hover");
        using (var menu = new Bitmap(b.panel.Width, b.panel.Height))
        {
            b.panel.DrawToBitmap(menu, b.panel.ClientRectangle);
            menu.Save("menu.png", ImageFormat.Png);
            var info = (Button)b.panel.Controls["Info"];
            var about = b.panel.Controls["About"];
            info.PerformClick();
            if (
                !about.Visible
                || about.Controls["Version"].Text
                    != "Version " + typeof(Buddy).Assembly.GetName().Version.ToString(3)
            )
                throw new Exception("About version");
            b.panel.DrawToBitmap(menu, b.panel.ClientRectangle);
            menu.Save("about.png", ImageFormat.Png);
            ((Button)about.Controls["Back"]).PerformClick();
            if (about.Visible)
                throw new Exception("Back to settings");
            info.PerformClick();
            b.panel.Hide();
            b.ShowSettings();
            if (about.Visible)
                throw new Exception("Reopen settings");
            b.Hover(center, 19);
        }
        foreach (Control c in b.panel.Controls)
            if (c.Text == "Biscuit" || c.Text == "Small")
                ((Button)c).PerformClick();
        if (b.art.Kind != Art.Dog || b.scale != 1)
            throw new Exception("Selection");
        b.Hover(new Point(-9999, -9999), 20);
        if (b.panel.Visible)
            throw new Exception("Dismiss");
        b.folder = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString());
        b.testing = false;
        b.Sync();
        b.art.Kind = 0;
        b.scale = 2;
        b.LoadPrefs();
        if (b.art.Kind != Art.Dog || b.scale != 1)
            throw new Exception("Preferences");
        b.CheckMovement();
        b.CheckMenuDismissal();
        b.CheckTrayMenu();
        b.CheckSettingsFromTray();
        b.CheckPlacement();
        System.IO.File.Delete(System.IO.Path.Combine(b.folder, "preferences.txt"));
        System.IO.Directory.Delete(b.folder);
        System.IO.File.WriteAllText(
            "test.txt",
            report
                + " mute reads="
                + b.audio.VolumeReads
                + " raw="
                + b.audio.RawPeak
                + " audible="
                + b.audio.AudiblePeak
                + " feather fall, free placement, chase hover, saved spots, menu dismissal, tray settings, movement, docking, encounter, instant, preferences and hover checks passed"
        );
    }
}
