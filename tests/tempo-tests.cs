using System;
using System.IO;

static class TempoTests
{
    static double Simulate(Rhythm r, double start, int bpm, bool syncopated)
    {
        var jitter = new Random(bpm);
        double t = start,
            next = start,
            period = 60.0 / bpm;
        int beat = 0;
        double error = 0;
        while (t < start + 12)
        {
            double dt = .023 + .016 * jitter.NextDouble();
            t += dt;
            bool hit = t >= next;
            if (hit)
            {
                next += period;
                beat++;
            }
            double elapsed = t - (next - period);
            double level = .09 + .018 * jitter.NextDouble();
            if (!syncopated || beat % 7 != 0)
                level += .72 * Math.Exp(-elapsed * 22);
            if (syncopated && elapsed > period * .5)
                level += .16 * Math.Exp(-(elapsed - period * .5) * 28);
            r.Update(t, dt, level);
            if (hit && t > start + 9)
                error = Math.Max(error, 1 - Math.Abs(Math.Sin(r.Phase)));
        }
        File.AppendAllText(
            "tempo.txt",
            bpm
                + " BPM, offbeats="
                + syncopated
                + ", estimate="
                + r.Bpm
                + ", max phase loss="
                + error.ToString("F3")
                + Environment.NewLine
        );
        if (error > .125)
            throw new Exception("Beat alignment");
        return t;
    }

    static void BeatAccents()
    {
        var r = new Rhythm();
        for (int i = 0; i < 250; i++)
            r.Update(i * .02, .02, i % 25 == 0 ? 1 : .91);
        if (Math.Abs(r.Bpm - 120) > 2)
            throw new Exception("Compressed beat train");
        for (int i = 250; i < 260; i++)
        {
            r.Update(i * .02, .02, .91);
            if (r.Pulse > .05)
                throw new Exception("Accented a missing beat");
        }
        r.Update(5.2, .02, 1);
        double first = r.Pulse;
        r.Update(5.22, .02, .91);
        if (first < .15 || first >= r.Pulse || r.Pulse > .6)
            throw new Exception("Offbeat attack");
        for (int i = 262; i < 300; i++)
            r.Update(i * .02, .02, .91);
        if (r.Pulse > .01)
            throw new Exception("Accent release");
        r.Tap(6);
        r.Tap(6.5);
        r.Tap(7);
        for (int i = 1; i <= 26; i++)
            r.Update(7 + i * .02, .02, .91);
        if (r.Pulse < .15)
            throw new Exception("Manual beat accent");
    }

    public static Rhythm Run()
    {
        File.WriteAllText("tempo.txt", "");
        BeatAccents();
        foreach (int bpm in new[] { 65, 80, 100, 120, 128, 150, 180 })
        {
            var r = new Rhythm();
            Simulate(r, 0, bpm, false);
            if (Math.Abs(r.Bpm - bpm) > 2)
                throw new Exception("Tempo estimate");
        }
        var track = new Rhythm();
        double time = Simulate(track, 0, 120, true);
        if (Math.Abs(track.Bpm - 120) > 2)
            throw new Exception("Offbeats");
        time = Simulate(track, time, 155, false);
        if (Math.Abs(track.Bpm - 155) > 2)
            throw new Exception("Tempo change");
        for (int i = 1; i <= 60; i++)
            track.Update(time + i * .03, .03, 0);
        if (track.Dancing || track.Bpm != 0)
            throw new Exception("Silence reset");
        var steady = new Rhythm();
        for (int i = 0; i < 300; i++)
            steady.Update(i * .03, .03, .5);
        if (!steady.Dancing || steady.Bpm != 0)
            throw new Exception("Constant level");
        steady.Update(9, .03, 0, true);
        if (!steady.Dancing || steady.Bpm != 0)
            throw new Exception("Continuous mode");
        steady.Tap(10);
        if (steady.TapsNeeded != 2)
            throw new Exception("Tap feedback");
        steady.Tap(10.5);
        if (steady.TapsNeeded != 1)
            throw new Exception("Tap feedback");
        steady.Tap(11);
        steady.Update(13, .03, .35);
        if (!steady.Manual || steady.Bpm != 120)
            throw new Exception("Tap tempo");
        steady.Auto();
        if (steady.Manual || steady.Bpm != 0)
            throw new Exception("Restore auto tempo");
        Simulate(track, 20, 128, false);
        return track;
    }
}
