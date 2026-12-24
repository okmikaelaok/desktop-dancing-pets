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

    public static Rhythm Run()
    {
        File.WriteAllText("tempo.txt", "");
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
