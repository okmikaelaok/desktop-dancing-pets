using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

static class EncounterTests
{
    static void Check(bool success, string label)
    {
        if (!success)
            throw new Exception(label);
    }

    public static void Run()
    {
        var zone = new Rectangle(0, 0, 1920, 1080);
        var pet = new Rectangle(1400, 800, 160, 160);
        Check(!PetFinder.Compact(zone, 8) && !PetFinder.Compact(pet, 0), "Reject ordinary windows");
        using (var mock = new Form())
        {
            int own = Process.GetCurrentProcess().Id;
            var finder = new PetFinder(id => id == own);
            mock.FormBorderStyle = FormBorderStyle.None;
            mock.ShowInTaskbar = false;
            mock.StartPosition = FormStartPosition.Manual;
            mock.TopMost = true;
            mock.Opacity = .01;
            mock.Bounds = new Rectangle(Screen.PrimaryScreen.WorkingArea.Location, pet.Size);
            mock.Show();
            Check(
                finder.Find(0, Screen.PrimaryScreen.WorkingArea) == mock.Bounds,
                "Find floating window"
            );
            mock.Left += 30;
            Check(
                finder.Find(.1, Screen.PrimaryScreen.WorkingArea) == mock.Bounds,
                "Track movement"
            );
            mock.TopMost = false;
            Check(finder.Mark(new Point(mock.Left + 75, mock.Top + 75)), "Mark embedded pet");
            mock.Left += 30;
            Check(
                finder.Find(.15, Screen.PrimaryScreen.WorkingArea).Left == mock.Left + 15,
                "Follow marked window"
            );
            finder.MarkDesktop(new Point(mock.Left + 50, mock.Top + 50));
            Check(
                finder
                    .Find(.18, Screen.PrimaryScreen.WorkingArea)
                    .Contains(mock.Left + 50, mock.Top + 50),
                "Desktop spot"
            );
            mock.Hide();
            Check(finder.Find(1.2, Screen.PrimaryScreen.WorkingArea).IsEmpty, "Ignore hidden pet");
        }
        var actual = new PetFinder();
        var screen = Screen.PrimaryScreen.WorkingArea;
        actual.MarkDesktop(new Point(screen.Right - 100, screen.Bottom - 75));
        var probe = actual.Find(0, screen);
        if (!probe.IsEmpty)
        {
            var live = new Encounter();
            live.Update(
                probe,
                screen,
                probe.Left + probe.Width / 2,
                probe.Top + probe.Height / 2 + 75,
                1.5,
                0,
                false,
                true
            );
            Check(live.Performing && live.Mog, "Live target encounter");
        }
        System.IO.File.WriteAllText("target-check.txt", actual.Status + " " + probe);
        var e = new Encounter();
        e.Update(pet, zone, 200, 1080, 1, 1, false, false);
        Check(!e.Active, "No distant contact");
        e.Update(pet, zone, 200, 1080, 1, 16, true, false);
        Check(e.Active && !e.Performing && e.Target.X < pet.Left, "Idle approach");
        e.Update(pet, zone, e.Target.X, e.Target.Y, 1, 21, true, false);
        Check(e.Performing && e.Mog, "Pose on arrival");
        e.Update(pet, zone, e.Target.X, e.Target.Y, 1, 28, false, false);
        Check(!e.Active, "Routine ends");
        e.Update(pet, zone, 1480, 930, 1, 29, false, false);
        Check(!e.Active, "Cooldown");
        e.Update(pet, zone, 1630, 930, 1, 30, false, true);
        Check(e.Performing && !e.Mog && e.Target.X > pet.Right, "Drag beside pet");
        e.Update(Rectangle.Empty, zone, 1630, 930, 1, 31, false, false);
        Check(!e.Active, "Cancel when pet disappears");
        e.Update(pet, zone, 1480, 930, 1, 50, false, false);
        Check(e.Performing, "Unprompted contact");
    }

    public static void Preview(Art art)
    {
        var rhythm = new Rhythm();
        rhythm.Update(.25, .03, 0);
        art.Duet = true;
        art.Mog = true;
        using (var sheet = new Bitmap(4 * Art.W, Art.H))
        using (var g = Graphics.FromImage(sheet))
        {
            g.Clear(Color.FromArgb(39, 40, 63));
            for (int i = 0; i < 4; i++)
            {
                art.Kind = i;
                using (var f = new Bitmap(Art.W, Art.H))
                {
                    using (var canvas = Graphics.FromImage(f))
                        art.Paint(canvas, 2.1, rhythm, false, i % 2 == 1, 5, false);
                    g.DrawImageUnscaled(f, i * Art.W, 0);
                }
            }
            sheet.Save("dance-off.png", ImageFormat.Png);
        }
        art.Mog = art.Duet = false;
    }
}
