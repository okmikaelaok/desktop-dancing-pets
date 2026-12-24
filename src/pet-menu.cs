using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

class PetMenu : Form
{
    public readonly Button TapButton,
        AutoButton;
    bool? manualMode;
    readonly Label tempo = new Label
    {
        Bounds = new Rectangle(14, 486, 288, 30),
        TextAlign = ContentAlignment.MiddleCenter,
    };

    public void ShowTempo(Rhythm rhythm, bool listening)
    {
        string text =
            rhythm.TapsNeeded == 2 ? "Tap twice more"
            : rhythm.TapsNeeded == 1 ? "One more tap"
            : rhythm.Manual ? rhythm.Style + "   /   " + rhythm.Bpm + " BPM"
            : !listening ? "Playback response off"
            : !rhythm.Dancing ? "Waiting for playback"
            : rhythm.Bpm == 0 ? "Finding the beat..."
            : rhythm.Style + "   /   ~" + rhythm.Bpm + " BPM";
        if (tempo.Text != text)
            tempo.Text = text;
        tempo.ForeColor = rhythm.Bpm > 0 && (listening || rhythm.Manual) ? accent : Color.LightGray;
        if (manualMode != rhythm.Manual)
        {
            manualMode = rhythm.Manual;
            Highlight(AutoButton, !rhythm.Manual);
            Highlight(TapButton, rhythm.Manual);
        }
    }

    readonly Button[] pets = new Button[4],
        sizes = new Button[3];
    readonly ToolStripMenuItem[] options;
    readonly Button[] rows;
    readonly Button[] docks = new Button[5];
    readonly Color accent = Color.FromArgb(179, 237, 233),
        card = Color.FromArgb(52, 54, 81);
    protected override bool ShowWithoutActivation
    {
        get { return true; }
    }
    protected override CreateParams CreateParams
    {
        get
        {
            var p = base.CreateParams;
            p.ExStyle |= 0x8000080;
            return p;
        }
    }

    Button Add(string name, int x, int y, int width, int height)
    {
        var b = new Button
        {
            Text = name,
            Bounds = new Rectangle(x, y, width, height),
            FlatStyle = FlatStyle.Flat,
            BackColor = card,
            ForeColor = Color.White,
            Cursor = Cursors.Hand,
            TabStop = false,
        };
        b.FlatAppearance.BorderSize = 0;
        Controls.Add(b);
        return b;
    }

    public PetMenu(
        Art art,
        Action<int> choose,
        Action<int> resize,
        ToolStripMenuItem[] toggles,
        Action<DockSpot> dock
    )
    {
        options = toggles;
        rows = new Button[options.Length];
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        StartPosition = FormStartPosition.Manual;
        ClientSize = new Size(316, 382 + options.Length * 36);
        BackColor = Color.FromArgb(30, 31, 51);
        Controls.Add(tempo);
        TapButton = Add("Tap tempo", 14, 516, 141, 32);
        AutoButton = Add("Auto", 161, 516, 141, 32);
        Font = new Font("Segoe UI", 10, FontStyle.Regular, GraphicsUnit.Point);
        Controls.Add(
            new Label
            {
                Text = AppIdentity.DisplayName,
                Font = new Font(Font, FontStyle.Bold),
                ForeColor = accent,
                Bounds = new Rectangle(16, 12, 250, 26),
            }
        );
        Add("X", 272, 8, 30, 26).Click += delegate
        {
            Hide();
        };
        int original = art.Kind;
        for (int i = 0; i < 4; i++)
        {
            int k = i;
            var b = pets[i] = Add(Art.Names[i], 14 + i * 73, 44, 69, 92);
            b.TextImageRelation = TextImageRelation.ImageAboveText;
            art.Kind = i;
            using (var f = new Bitmap(Art.W, Art.H))
            {
                using (var g = Graphics.FromImage(f))
                    art.Paint(g, 2, new Rhythm(), false, false, 10, false);
                b.Image = new Bitmap(58, 58);
                using (var g = Graphics.FromImage(b.Image))
                {
                    g.InterpolationMode = InterpolationMode.NearestNeighbor;
                    g.DrawImage(
                        f,
                        new Rectangle(0, 0, 58, 58),
                        new Rectangle(24, 40, 116, 116),
                        GraphicsUnit.Pixel
                    );
                }
            }
            b.Click += delegate
            {
                choose(k);
            };
        }
        art.Kind = original;
        for (int i = 0; i < 3; i++)
        {
            int k = i;
            sizes[i] = Add(new[] { "Small", "Medium", "Large" }[i], 14 + i * 98, 146, 92, 32);
            sizes[i].Click += delegate
            {
                resize(k);
            };
        }
        Controls.Add(
            new Label
            {
                Text = "Dock position",
                ForeColor = accent,
                Bounds = new Rectangle(16, 190, 280, 22),
            }
        );
        for (int i = 0; i < docks.Length; i++)
        {
            int k = i;
            int column =
                i == 0 ? 1
                : i % 2 == 1 ? 0
                : 2;
            int row = i > 2 ? 1 : 0;
            docks[i] = Add(
                Buddy.SpotNames[i],
                14 + column * 98,
                214 + row * 36,
                92,
                i == 0 ? 68 : 32
            );
            docks[i].Click += delegate
            {
                dock((DockSpot)k);
            };
        }
        for (int i = 0; i < options.Length; i++)
        {
            int k = i;
            rows[i] = Add("", 14, 294 + i * 36, 288, 32);
            rows[i].TextAlign = ContentAlignment.MiddleLeft;
            rows[i].Click += delegate
            {
                options[k].PerformClick();
            };
        }
    }

    public void Sync(int kind, double scale, DockSpot position)
    {
        for (int i = 0; i < 4; i++)
            Highlight(pets[i], kind == i);
        for (int i = 0; i < 3; i++)
            Highlight(sizes[i], scale == 1 + i * .5);
        for (int i = 0; i < docks.Length; i++)
            Highlight(docks[i], i == (int)position);
        for (int i = 0; i < rows.Length; i++)
        {
            rows[i].Text = "  " + (options[i].Checked ? "\u2713   " : "      ") + options[i].Text;
            rows[i].ForeColor = options[i].Checked ? accent : Color.LightGray;
        }
    }

    void Highlight(Button b, bool active)
    {
        b.BackColor = active ? accent : card;
        b.ForeColor = active ? BackColor : Color.White;
    }
}
