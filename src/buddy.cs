using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

partial class Buddy : Form
{
    [DllImport("user32.dll")]
    static extern bool SetProcessDPIAware();

    [DllImport("user32.dll")]
    static extern bool GetWindowRect(IntPtr h, out NativeRect rect);

    struct NativeRect
    {
        public int l,
            t,
            r,
            b;
    }

    [DllImport("user32.dll")]
    static extern bool UpdateLayeredWindow(
        IntPtr hwnd,
        IntPtr screen,
        ref Point dest,
        ref Size size,
        IntPtr src,
        ref Point origin,
        int key,
        ref int blend,
        int flags
    );

    [DllImport("gdi32.dll")]
    static extern IntPtr CreateCompatibleDC(IntPtr dc);

    [DllImport("gdi32.dll")]
    static extern IntPtr SelectObject(IntPtr dc, IntPtr obj);

    [DllImport("gdi32.dll")]
    static extern bool DeleteObject(IntPtr obj);

    [DllImport("gdi32.dll")]
    static extern bool DeleteDC(IntPtr dc);

    protected override bool ShowWithoutActivation
    {
        get { return true; }
    }
    protected override CreateParams CreateParams
    {
        get
        {
            var p = base.CreateParams;
            p.ExStyle |= 0x80000 | 0x80 | 0x8000000;
            return p;
        }
    }
    readonly Art art = new Art();
    readonly Audio audio = new Audio();
    readonly Rhythm rhythm = new Rhythm();
    readonly Stopwatch clock = Stopwatch.StartNew();
    readonly Timer timer = new Timer { Interval = 30 };
    readonly Random random = new Random();
    readonly Bitmap frame = new Bitmap(Art.W, Art.H, PixelFormat.Format32bppPArgb);
    double x,
        y,
        previous,
        stillSince,
        petTime,
        restUntil,
        scale = 1.5;
    Point last = Cursor.Position,
        press,
        anchor;
    bool held,
        dragged,
        left = true,
        visited,
        returning,
        walking;
    ToolStripMenuItem roam,
        listen,
        seek,
        party,
        status;
    NotifyIcon tray;
    double Now
    {
        get { return clock.Elapsed.TotalSeconds; }
    }

    ToolStripMenuItem Toggle(string label, bool value)
    {
        var item = new ToolStripMenuItem(label) { CheckOnClick = true, Checked = value };
        ContextMenuStrip.Items.Add(item);
        return item;
    }

    double markingUntil;
    readonly PetFinder finder = new PetFinder();
    readonly Encounter encounter = new Encounter();
    ToolStripMenuItem social;
    bool dropped,
        preferCursor;
    PetMenu panel;
    double hoverAt = -1,
        leaveAt;
    bool dismissed,
        testing;
    ToolStripMenuItem[] options;
    ToolStripMenuItem sizes = new ToolStripMenuItem("Size");
    string folder = System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        AppIdentity.Slug
    );

    void Sync()
    {
        panel.Sync(art.Kind, scale, spot);
        for (int i = 0; i < dockMenu.DropDownItems.Count; i++)
            ((ToolStripMenuItem)dockMenu.DropDownItems[i]).Checked = i == (int)spot;
        for (int i = 0; i < 3; i++)
            ((ToolStripMenuItem)sizes.DropDownItems[i]).Checked = scale == 1 + i * .5;
        if (testing)
            return;
        try
        {
            System.IO.Directory.CreateDirectory(folder);
            string prefs = art.Kind.ToString() + ((int)(scale * 2)).ToString();
            foreach (var o in options)
                prefs += o.Checked ? "1" : "0";
            prefs += "|" + (int)spot + "|" + monitor + "|" + finder.SavedSpot;
            if (placed.HasValue)
                prefs += "|" + placed.Value.X + "|" + placed.Value.Y;
            System.IO.File.WriteAllText(System.IO.Path.Combine(folder, "preferences.txt"), prefs);
        }
        catch (System.IO.IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    void LoadPrefs()
    {
        try
        {
            string path = System.IO.Path.Combine(folder, "preferences.txt");
            if (!System.IO.File.Exists(path))
                path = System.IO.Path.Combine(
                    System.IO.Path.GetDirectoryName(folder),
                    "MusicBuddy",
                    "preferences.txt"
                );
            string[] fields = System.IO.File.ReadAllText(path).Split('|');
            string p = fields[0];
            int saved,
                px,
                py;
            placed = null;
            if (
                fields.Length == 6
                && int.TryParse(fields[4], out px)
                && int.TryParse(fields[5], out py)
            )
            {
                Point candidate = new Point(px, py);
                if (Screen.FromPoint(candidate).WorkingArea.Contains(px, py - 1))
                    placed = candidate;
            }
            if (
                fields.Length >= 3
                && int.TryParse(fields[1], out saved)
                && saved >= 0
                && saved < SpotNames.Length
            )
            {
                spot = (DockSpot)saved;
                monitor = fields[2];
                if (fields.Length >= 4)
                    finder.RestoreSpot(fields[3]);
            }
            if (p.Length != 6 && p.Length != options.Length + 2)
                return;
            art.Kind = (int)Clamp(p[0] - '0', 0, 3);
            scale = Clamp(p[1] - '0', 2, 4) / 2;
            for (int i = 0; i < p.Length - 2; i++)
                options[i].Checked = p[i + 2] == '1';
        }
        catch (System.IO.IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    void ShowSettings()
    {
        Rectangle area = Screen.FromPoint(new Point((int)x, (int)y - 2)).WorkingArea;
        int offset = (int)(48 * scale);
        panel.Location = new Point(
            (int)Clamp(
                x + offset + panel.Width <= area.Right ? x + offset : x - offset - panel.Width,
                area.Left,
                area.Right - panel.Width
            ),
            (int)Clamp(y - panel.Height * .7, area.Top, area.Bottom - panel.Height)
        );
        panel.ShowTempo(rhythm, listen.Checked);
        panel.Show(this);
        leaveAt = Now + .65;
    }

    double outsideMenuSince = -1;

    static bool ContainsPointer(ToolStripDropDown menu, Point mouse)
    {
        if (!menu.Visible)
            return false;
        if (menu.Bounds.Contains(mouse))
            return true;
        foreach (ToolStripItem item in menu.Items)
        {
            var parent = item as ToolStripDropDownItem;
            if (
                parent != null
                && parent.HasDropDownItems
                && ContainsPointer(parent.DropDown, mouse)
            )
                return true;
        }
        return false;
    }

    void CheckMenu(Point mouse, double t, MouseButtons pressed)
    {
        if (ContainsPointer(ContextMenuStrip, mouse))
        {
            outsideMenuSince = -1;
            return;
        }
        if (outsideMenuSince < 0)
            outsideMenuSince = t;
        if (pressed != MouseButtons.None || t - outsideMenuSince >= .4)
            ContextMenuStrip.Close(ToolStripDropDownCloseReason.AppClicked);
    }

    Point hoverPointer = Cursor.Position;

    bool Hover(Point mouse, double t)
    {
        bool moved = mouse != hoverPointer;
        hoverPointer = mouse;
        bool over = Math.Abs(mouse.X - x) < 45 * scale && mouse.Y > y - 110 * scale && mouse.Y < y;
        if (!over)
        {
            hoverAt = -1;
            dismissed = false;
        }
        if (ContextMenuStrip.Visible)
        {
            CheckMenu(mouse, t, Control.MouseButtons);
            return true;
        }
        if (held)
        {
            panel.Hide();
            return false;
        }
        if (panel.Visible)
        {
            if (over || panel.Bounds.Contains(mouse))
                leaveAt = t + .55;
            if (t > leaveAt)
                panel.Hide();
        }
        else if (visited || returning || drifting || encounter.Active)
        {
            hoverAt = -1;
            if (over)
                dismissed = true;
        }
        else if (over && !dismissed)
        {
            if (hoverAt < 0 && moved)
                hoverAt = t;
            if (hoverAt >= 0 && t - hoverAt > .4)
                ShowSettings();
        }
        return panel.Visible || (over && hoverAt >= 0 && !dismissed);
    }

    Buddy(bool test = false)
    {
        testing = test;
        Text = AppIdentity.DisplayName;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        StartPosition = FormStartPosition.Manual;
        ContextMenuStrip = new ContextMenuStrip();
        status = new ToolStripMenuItem(AppIdentity.DisplayName) { Enabled = false };
        ContextMenuStrip.Items.Add(status);
        ContextMenuStrip.Closed += delegate
        {
            hoverAt = -1;
            dismissed = true;
        };
        var petStatus = new ToolStripMenuItem() { Enabled = false };
        ContextMenuStrip.Items.Add(petStatus);
        ContextMenuStrip.Opening += delegate
        {
            outsideMenuSince = -1;
            panel.Hide();
            petStatus.Text =
                spot != DockSpot.Free ? "Docked. Visits paused"
                : !social.Checked ? "Pet visits off"
                : finder.Status;
            status.Text =
                AppIdentity.DisplayName
                + "   /   "
                + (
                    art.Duet ? "Dance-off"
                    : !listen.Checked ? "Listening off"
                    : audio.Count == 0 ? "No audio output"
                    : rhythm.Dancing && rhythm.Bpm > 0
                        ? rhythm.Style + (rhythm.Manual ? " " : " ~") + rhythm.Bpm + " BPM"
                    : rhythm.Dancing ? "Dancing"
                    : "Listening"
                );
        };
        listen = Toggle("React to playback", true);
        party = Toggle("Dance all the time", false);
        roam = Toggle("Walk along the taskbar", true);
        seek = Toggle("Visit idle cursor", true);
        social = Toggle("Meet ChatGPT pets", true);
        options = new[] { listen, party, roam, seek, social };
        if (!testing)
            LoadPrefs();
        foreach (double s in new double[] { 1, 1.5, 2 })
        {
            var item = new ToolStripMenuItem(
                s == 1 ? "Small"
                : s == 2 ? "Large"
                : "Medium"
            )
            {
                Checked = s == scale,
            };
            item.Click += delegate
            {
                foreach (ToolStripMenuItem other in sizes.DropDownItems)
                    other.Checked = other == item;
                scale = s;
                Sync();
            };
            sizes.DropDownItems.Add(item);
        }
        panel = new PetMenu(
            art,
            delegate(int k)
            {
                art.Kind = k;
                petTime = Now;
                Sync();
            },
            delegate(int k)
            {
                scale = 1 + .5 * k;
                Sync();
            },
            options,
            SetSpot
        );
        panel.TapButton.Click += delegate
        {
            rhythm.Tap(Now);
        };
        panel.AutoButton.Click += delegate
        {
            rhythm.Auto();
        };
        panel.VisibleChanged += delegate
        {
            if (!panel.Visible)
                dismissed = true;
        };
        roam.CheckedChanged += delegate
        {
            if (roam.Checked)
                placed = null;
            else if (drifting)
            {
                StopDrift();
                returning = false;
                placed = new Point((int)x, (int)y);
            }
        };
        foreach (var option in options)
            option.CheckedChanged += delegate
            {
                Sync();
            };
        AddDockMenu();
        Sync();
        ContextMenuStrip.Items.Add(
            "Choose pet and settings",
            null,
            delegate
            {
                BeginInvoke(new Action(ShowSettings));
            }
        );
        ContextMenuStrip.Items.Add(sizes);
        ContextMenuStrip.Items.Add(
            "Mark ChatGPT pet in 3 seconds",
            null,
            delegate
            {
                social.Checked = true;
                markingUntil = Now + 3;
                tray.ShowBalloonTip(
                    2500,
                    AppIdentity.DisplayName,
                    "Point to your pet in ChatGPT and hold still for 3 seconds.",
                    ToolTipIcon.Info
                );
            }
        );
        ContextMenuStrip.Items.Add(
            "Forget marked spot",
            null,
            delegate
            {
                finder.Forget();
                Sync();
                markingUntil = 0;
            }
        );
        ContextMenuStrip.Items.Add(
            "Come here",
            null,
            delegate
            {
                Home();
            }
        );
        ContextMenuStrip.Items.Add(new ToolStripSeparator());
        ContextMenuStrip.Items.Add(
            "Quit " + AppIdentity.DisplayName,
            null,
            delegate
            {
                Close();
            }
        );
        Home();
        RestoreScreen();
        if (spot == DockSpot.Free && !roam.Checked && placed.HasValue)
        {
            x = placed.Value.X;
            y = placed.Value.Y;
        }
        Location = new Point((int)x - Width / 2, (int)y - Height);
        using (var iconFrame = new Bitmap(32, 32))
        {
            using (var g = Graphics.FromImage(iconFrame))
            {
                DrawFrame();
                g.DrawImage(
                    frame,
                    new Rectangle(0, 0, 32, 32),
                    new Rectangle(32, 38, 100, 100),
                    GraphicsUnit.Pixel
                );
            }
            IntPtr h = iconFrame.GetHicon();
            using (var temp = Icon.FromHandle(h))
                Icon = (Icon)temp.Clone();
            DestroyIcon(h);
        }
        tray = new NotifyIcon
        {
            Icon = Icon,
            Text = AppIdentity.DisplayName,
            ContextMenuStrip = ContextMenuStrip,
            Visible = true,
        };
        tray.DoubleClick += delegate
        {
            Home();
        };
        timer.Tick += delegate
        {
            TickPet();
        };
        Shown += delegate
        {
            TickPet();
            timer.Start();
        };
        FormClosed += delegate
        {
            timer.Dispose();
            panel.Dispose();
            tray.Dispose();
            audio.Dispose();
            frame.Dispose();
        };
    }

    [DllImport("user32.dll")]
    static extern bool DestroyIcon(IntPtr h);

    void Home()
    {
        StopDrift();
        if (tray != null && spot != DockSpot.Free)
            SetSpot(DockSpot.Free);
        if (tray != null && placed.HasValue)
        {
            placed = null;
            Sync();
        }
        Rectangle area = Screen.FromPoint(Cursor.Position).WorkingArea;
        x = area.Right - 150;
        y = area.Bottom;
        encounter.Cancel();
        petTime = stillSince = Now;
        visited = returning = false;
        restUntil = Now + 1.6;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left)
            return;
        StopDrift();
        encounter.Cancel();
        visited = false;
        Capture = held = true;
        dragged = false;
        press = Cursor.Position;
        anchor = new Point((int)x, (int)y);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (!held || e.Button != MouseButtons.Left)
            return;
        DragTo(Cursor.Position);
        dropped = dragged;
        if (dropped)
        {
            PlaceHere(CurrentScreen().WorkingArea);
            finder.Refresh();
            dismissed = true;
        }
        held = Capture = false;
        if (!dragged)
            petTime = Now;
        if (!dragged || !roam.Checked)
            restUntil = Now + 1.6;
        stillSince = Now;
        visited = false;
        returning = spot == DockSpot.Free && !dragged && (placed.HasValue || roam.Checked);
    }

    static double Clamp(double v, double lo, double hi)
    {
        return Math.Max(lo, Math.Min(hi, v));
    }

    bool Go(double tx, double ty, double step)
    {
        double dx = tx - x,
            dy = ty - y,
            d = Math.Sqrt(dx * dx + dy * dy);
        if (Math.Abs(dx) > 1)
            left = dx < 0;
        if (d <= step)
        {
            x = tx;
            y = ty;
            return true;
        }
        x += dx * step / d;
        y += dy * step / d;
        walking = true;
        return false;
    }

    void UpdateVisit(Rectangle pet, Point mouse, Rectangle area, double t, bool hovering)
    {
        bool active = encounter.Active;
        bool performing = encounter.Performing;
        bool idle = t - stillSince >= 15 && !held && !hovering && t > restUntil;
        bool cursorAvailable = seek.Checked && area.Contains(mouse);
        if (visited && (!cursorAvailable || held))
        {
            encounter.Cancel();
            visited = false;
        }
        if (visited)
        {
            encounter.VisitCursor(mouse, area, x, y, scale, t);
        }
        else
        {
            bool seekPet = idle && (!preferCursor || !cursorAvailable);
            encounter.Update(pet, area, x, y, scale, t, seekPet, dropped);
            if (!active && !encounter.Active && idle && cursorAvailable)
            {
                visited = true;
                encounter.VisitCursor(mouse, area, x, y, scale, t);
            }
        }
        dropped = false;
        if (active && !encounter.Active)
        {
            returning = true;
            visited = false;
            if (performing)
                stillSince = t;
        }
        if (encounter.Performing)
            preferCursor = !visited;
        art.Duet = encounter.Performing;
        art.Mog = art.Duet && encounter.Mog;
    }

    void TickPet()
    {
        double t = Now,
            dt = Clamp(t - previous, .001, .1);
        previous = t;
        float level = listen.Checked ? audio.Peak(t) : 0;
        rhythm.Update(t, dt, level, party.Checked);
        if (panel.Visible)
            panel.ShowTempo(rhythm, listen.Checked);
        Point mouse = Cursor.Position;
        if (mouse != last)
        {
            stillSince = t;
            last = mouse;
            if (visited)
            {
                encounter.Cancel();
                visited = false;
                returning = true;
            }
        }
        walking = false;
        double margin = 50 * scale;
        if (held)
            DragTo(mouse);
        Rectangle area = Screen.FromPoint(new Point((int)x, (int)y - 2)).WorkingArea;
        double floor = area.Bottom;
        bool hovering = Hover(mouse, t);
        if (markingUntil > 0 && t >= markingUntil)
        {
            markingUntil = 0;
            if (mouse.Y >= Screen.FromPoint(mouse).WorkingArea.Bottom - 200 || !finder.Mark(mouse))
                finder.MarkDesktop(mouse);
            Sync();
            tray.ShowBalloonTip(
                2000,
                AppIdentity.DisplayName,
                finder.SavedSpot != ""
                    ? "Pet spot saved across restarts."
                    : "Pet spot follows this window for this session.",
                ToolTipIcon.Info
            );
            preferCursor = false;
            stillSince = t - 15;
        }
        if (spot != DockSpot.Free)
        {
            PointF position = DockPosition(area, spot, scale);
            x = position.X;
            y = position.Y;
            left = x > area.Left + area.Width / 2;
            DrawFrame();
            Present();
            return;
        }
        Rectangle pet =
            social.Checked && !testing && !held ? finder.Find(t, area) : Rectangle.Empty;
        UpdateVisit(pet, mouse, area, t, hovering);
        if (encounter.Active)
        {
            StopDrift();
            if (!panel.Visible && !ContextMenuStrip.Visible)
            {
                Go(
                    encounter.Target.X,
                    encounter.Target.Y,
                    dt * scale * (encounter.Performing ? 400 : 260)
                );
                left = x > (visited ? mouse.X : pet.Left + pet.Width / 2);
            }
        }
        else if (!held && !hovering && !ContextMenuStrip.Visible && t > restUntil)
        {
            ResumePosition(area, dt);
        }
        if (!held)
        {
            x = Clamp(x, area.Left + margin, area.Right - margin);
            y = Clamp(y, area.Top + 135 * scale, floor);
        }
        DrawFrame();
        Present();
    }

    void DrawFrame()
    {
        using (var g = Graphics.FromImage(frame))
        {
            g.Clear(Color.Transparent);
            art.Paint(
                g,
                Now,
                rhythm,
                walking,
                left,
                Now - petTime,
                held && dragged,
                drifting,
                tilt
            );
        }
    }

    void Present()
    {
        Size size = new Size((int)(Art.W * scale), (int)(Art.H * scale));
        Point pos = new Point((int)x - size.Width / 2, (int)y - size.Height),
            zero = Point.Empty;
        using (var output = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppPArgb))
        {
            using (var g = Graphics.FromImage(output))
            {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(frame, new Rectangle(Point.Empty, size));
            }
            IntPtr dc = CreateCompatibleDC(IntPtr.Zero),
                bmp = output.GetHbitmap(Color.FromArgb(0)),
                old = SelectObject(dc, bmp);
            int blend = 0x01ff0000;
            bool ok = UpdateLayeredWindow(
                Handle,
                IntPtr.Zero,
                ref pos,
                ref size,
                dc,
                ref zero,
                0,
                ref blend,
                2
            );
            SelectObject(dc, old);
            DeleteObject(bmp);
            DeleteDC(dc);
            if (!ok)
                Debug.WriteLine("Layer update failed");
        }
    }

    [STAThread]
    static void Main(string[] args)
    {
        SetProcessDPIAware();
        Application.EnableVisualStyles();
        if (args.Length > 0 && args[0] == "/test")
        {
            RunTests();
            return;
        }
        bool first;
        using (var gate = new System.Threading.Mutex(true, AppIdentity.Slug, out first))
            if (first)
            {
                var app = new Buddy();
                if (app.spot == DockSpot.Free && Array.IndexOf(args, "/bottom-right") >= 0)
                {
                    var area = Screen.PrimaryScreen.WorkingArea;
                    app.finder.MarkDesktop(new Point(area.Right - 100, area.Bottom - 75));
                    app.Sync();
                    app.x = area.Right - 220;
                    app.y = area.Bottom;
                }
                Application.Run(app);
            }
    }
}
