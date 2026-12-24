using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

class PetFinder
{
    delegate bool Callback(IntPtr window, IntPtr state);

    [DllImport("user32.dll")]
    static extern bool EnumWindows(Callback callback, IntPtr state);

    [DllImport("user32.dll")]
    static extern bool IsWindowVisible(IntPtr window);

    [DllImport("user32.dll")]
    static extern bool IsIconic(IntPtr window);

    [DllImport("user32.dll")]
    static extern int GetWindowThreadProcessId(IntPtr window, out int id);

    [DllImport("user32.dll")]
    static extern int GetWindowLong(IntPtr window, int index);

    [DllImport("user32.dll")]
    static extern bool GetWindowRect(IntPtr window, out Bounds rect);

    [DllImport("dwmapi.dll")]
    static extern int DwmGetWindowAttribute(IntPtr window, int attribute, out int value, int size);

    struct Bounds
    {
        public int Left,
            Top,
            Right,
            Bottom;
    }

    readonly Predicate<int> matches;

    public PetFinder(Predicate<int> matches = null)
    {
        this.matches = matches ?? IsChat;
    }

    readonly PetOverlay overlay = new PetOverlay();
    bool chatVisible,
        tracking,
        detected,
        sawOverlay;
    Rectangle scanArea;
    Point? desktopSpot;
    public string SavedSpot
    {
        get { return desktopSpot.HasValue ? desktopSpot.Value.X + "," + desktopSpot.Value.Y : ""; }
    }

    public void RestoreSpot(string value)
    {
        var parts = value.Split(',');
        int x,
            y;
        if (parts.Length == 2 && int.TryParse(parts[0], out x) && int.TryParse(parts[1], out y))
            MarkDesktop(new Point(x, y));
    }

    public string Status
    {
        get
        {
            if (tracking)
                return detected ? "Tracking ChatGPT pet" : "Looking for ChatGPT pet";
            if (current != IntPtr.Zero)
                return "Floating pet detected";
            if (sawOverlay && pinned == IntPtr.Zero)
                return "Waiting for ChatGPT pet";
            if (desktopSpot.HasValue)
                return chatVisible ? "Saved pet spot" : "Waiting for ChatGPT";
            return pinned != IntPtr.Zero ? "Window spot" : "No pet found. Mark a spot";
        }
    }

    public void Refresh()
    {
        nextScan = 0;
    }

    public void MarkDesktop(Point point)
    {
        Forget();
        sawOverlay = false;
        desktopSpot = point;
        nextScan = 0;
    }

    IntPtr pinned;
    Point offset;

    public void Forget()
    {
        desktopSpot = null;
        pinned = IntPtr.Zero;
        Refresh();
    }

    public bool Mark(Point point)
    {
        Forget();
        EnumWindows(
            delegate(IntPtr h, IntPtr state)
            {
                Rectangle box = VisibleBounds(h);
                if (!box.Contains(point))
                    return true;
                int id;
                GetWindowThreadProcessId(h, out id);
                if (!matches(id))
                    return true;
                pinned = h;
                offset = new Point(point.X - box.X, point.Y - box.Y);
                return false;
            },
            IntPtr.Zero
        );
        return pinned != IntPtr.Zero;
    }

    Rectangle Marked(Rectangle area)
    {
        if (!sawOverlay && chatVisible && desktopSpot.HasValue && area.Contains(desktopSpot.Value))
        {
            Point spot = desktopSpot.Value;
            return new Rectangle(spot.X - 60, spot.Y - 60, 120, 120);
        }
        if (pinned == IntPtr.Zero)
            return Rectangle.Empty;
        Rectangle box = VisibleBounds(pinned);
        if (box.IsEmpty)
            return Rectangle.Empty;
        int id;
        GetWindowThreadProcessId(pinned, out id);
        if (!matches(id))
        {
            Forget();
            return Rectangle.Empty;
        }
        Point center = new Point(box.X + offset.X, box.Y + offset.Y);
        return area.Contains(center) && box.Contains(center)
            ? new Rectangle(center.X - 60, center.Y - 60, 120, 120)
            : Rectangle.Empty;
    }

    IntPtr current;
    double nextScan;

    [DllImport("kernel32.dll")]
    static extern IntPtr OpenProcess(int access, bool inherit, int id);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    static extern bool QueryFullProcessImageName(
        IntPtr process,
        int flags,
        StringBuilder path,
        ref int length
    );

    [DllImport("kernel32.dll")]
    static extern bool CloseHandle(IntPtr handle);

    public static string ProcessName(int id)
    {
        const int queryLimitedInformation = 0x1000;
        IntPtr process = OpenProcess(queryLimitedInformation, false, id);
        if (process == IntPtr.Zero)
            return "";
        try
        {
            var path = new StringBuilder(1024);
            int length = path.Capacity;
            return QueryFullProcessImageName(process, 0, path, ref length)
                ? System.IO.Path.GetFileNameWithoutExtension(path.ToString())
                : "";
        }
        finally
        {
            CloseHandle(process);
        }
    }

    static bool IsChat(int id)
    {
        return string.Equals(ProcessName(id), "ChatGPT", StringComparison.OrdinalIgnoreCase);
    }

    static Rectangle VisibleBounds(IntPtr h)
    {
        Bounds b;
        int cloaked;
        if (
            !IsWindowVisible(h)
            || IsIconic(h)
            || !GetWindowRect(h, out b)
            || (DwmGetWindowAttribute(h, 14, out cloaked, 4) == 0 && cloaked != 0)
        )
            return Rectangle.Empty;
        return Rectangle.FromLTRB(b.Left, b.Top, b.Right, b.Bottom);
    }

    public static bool Compact(Rectangle box, int style)
    {
        return (style & 8) != 0
            && box.Width >= 48
            && box.Height >= 48
            && box.Width <= 540
            && box.Height <= 540
            && box.Width < box.Height * 2.5
            && box.Height < box.Width * 2.5;
    }

    public Rectangle Find(double time, Rectangle area)
    {
        if (time >= nextScan || area != scanArea)
        {
            scanArea = area;
            nextScan = time + .75;
            Scan(area);
        }
        if (current == IntPtr.Zero)
            return Marked(area);
        Rectangle box = VisibleBounds(current);
        int style = GetWindowLong(current, -20);
        if (
            !area.IntersectsWith(box)
            || !(tracking ? PetOverlay.Matches(box, style) : Compact(box, style))
        )
        {
            current = IntPtr.Zero;
            tracking = false;
            Refresh();
            return Rectangle.Empty;
        }
        if (!tracking)
            return box;
        Rectangle pet = overlay.Locate(current, box, time);
        detected =
            !pet.IsEmpty && area.Contains(pet.Left + pet.Width / 2, pet.Top + pet.Height / 2);
        return detected ? pet : Rectangle.Empty;
    }

    void Scan(Rectangle area)
    {
        chatVisible = tracking = false;
        current = IntPtr.Zero;
        EnumWindows(
            delegate(IntPtr h, IntPtr state)
            {
                int style = GetWindowLong(h, -20);
                if ((style & 8) == 0 && !desktopSpot.HasValue)
                    return true;
                Rectangle box = VisibleBounds(h);
                bool compact = Compact(box, style);
                bool layered = !compact && PetOverlay.Matches(box, style);
                if (box.IsEmpty || (!desktopSpot.HasValue && !compact && !layered))
                    return true;
                int id;
                GetWindowThreadProcessId(h, out id);
                if (!matches(id))
                    return true;
                chatVisible = true;
                if (layered)
                    sawOverlay = true;
                if ((!compact && !layered) || !area.IntersectsWith(box))
                    return true;
                current = h;
                tracking = layered;
                return false;
            },
            IntPtr.Zero
        );
    }
}

class Encounter
{
    const double MissedDetectionGrace = .5;
    double until,
        cooldown,
        lastSeen;
    bool approaching;
    public bool Performing { get; private set; }
    public bool Mog { get; private set; }
    public PointF Target { get; private set; }
    public double FocusX { get; private set; }
    public bool Active
    {
        get { return approaching || Performing; }
    }

    public void Cancel()
    {
        Performing = approaching = false;
        until = 0;
    }

    void Perform(double now)
    {
        Performing = true;
        approaching = false;
        Mog = !Mog;
        until = now + 6;
    }

    public void VisitCursor(
        Point cursor,
        Rectangle area,
        double x,
        double y,
        double scale,
        double now
    )
    {
        if (Performing)
        {
            if (now >= until)
                Cancel();
            return;
        }
        FocusX = cursor.X;
        double side = cursor.X > area.Left + area.Width / 2 ? -1 : 1;
        Target = new PointF(
            (float)(cursor.X + side * 65 * scale),
            (float)Math.Min(area.Bottom, Math.Max(area.Top + 135 * scale, cursor.Y + 60 * scale))
        );
        approaching = true;
        if (Math.Abs(x - Target.X) < 4 && Math.Abs(y - Target.Y) < 4)
            Perform(now);
    }

    public void Update(
        Rectangle pet,
        Rectangle area,
        double x,
        double y,
        double scale,
        double now,
        bool idle,
        bool dropped
    )
    {
        if (pet.IsEmpty)
        {
            if (!Performing || now >= until || now - lastSeen >= MissedDetectionGrace)
                Cancel();
            return;
        }
        lastSeen = now;
        double cx = pet.Left + pet.Width * .5,
            cy = pet.Top + pet.Height * .5;
        FocusX = cx;
        double radius = Math.Min(85, Math.Min(pet.Width, pet.Height) * .35);
        double spacing = radius + 48 * scale;
        bool standLeft = x < cx;
        if (cx - spacing < area.Left + 50 * scale)
            standLeft = false;
        if (cx + spacing > area.Right - 50 * scale)
            standLeft = true;
        Target = new PointF(
            (float)(cx + (standLeft ? -spacing : spacing)),
            (float)Math.Min(area.Bottom, Math.Max(area.Top + 135 * scale, cy + 48 * scale))
        );
        double extra = dropped ? 50 * scale : 8 * scale;
        bool touching =
            Math.Abs(x - cx) <= spacing + extra
            && Math.Abs(y - 50 * scale - cy) <= radius + 52 * scale + extra;
        if (Performing)
        {
            if (
                now >= until
                || Math.Abs(x - Target.X) > spacing * 3
                || Math.Abs(y - Target.Y) > spacing * 3
            )
            {
                Cancel();
                cooldown = now + 12;
            }
            return;
        }
        if (now < cooldown && !dropped)
            return;
        approaching = idle || touching;
        if (approaching && (touching || (Math.Abs(x - Target.X) < 4 && Math.Abs(y - Target.Y) < 4)))
        {
            Perform(now);
        }
    }
}
