using System;
using System.Collections.Generic;

class Rhythm
{
    public double Pulse,
        Phase,
        Energy;
    public bool Dancing;
    public int Bpm { get; private set; }
    public string Style
    {
        get { return Manual ? "Tapped" : "Groove"; }
    }

    struct Hit
    {
        public double Time,
            Weight;
    }

    readonly List<Hit> hits = new List<Hit>();
    double average,
        previous,
        variation,
        impulse,
        lastAccent = -10,
        lastSound = -10,
        lastUpdate = -10,
        lastMatch = -10;
    double period = .51,
        correction;
    public bool Manual { get; private set; }
    readonly Queue<double> taps = new Queue<double>();
    double lastTap = -10;

    public int TapsNeeded
    {
        get
        {
            return lastUpdate - lastTap <= 1.1 && taps.Count > 0 ? Math.Max(0, 3 - taps.Count) : 0;
        }
    }

    public void Tap(double now)
    {
        double gap = now - lastTap;
        if (gap < .25)
            return;
        if (gap > 1.1)
            taps.Clear();
        lastTap = now;
        taps.Enqueue(now);
        if (taps.Count > 6)
            taps.Dequeue();
        if (taps.Count < 3)
            return;
        period = (now - taps.Peek()) / (taps.Count - 1);
        Bpm = (int)Math.Round(60 / period);
        Manual = true;
        correction = 0;
        Phase = (Math.Round(Phase / Math.PI - .5) + .5) * Math.PI;
        impulse = 1;
    }

    public void Auto()
    {
        Manual = false;
        taps.Clear();
        lastTap = -10;
        Reset();
    }

    int candidate,
        confirmations;

    void Reset()
    {
        hits.Clear();
        Bpm = candidate = confirmations = 0;
        previous = average = variation = impulse = Pulse = correction = 0;
        lastAccent = -10;
        period = .51;
        lastMatch = lastSound = -10;
    }

    public void Update(double time, double dt, double level, bool continuous = false)
    {
        if (!Manual && (time < lastUpdate || time - lastUpdate > .5))
            Reset();
        lastUpdate = time;
        bool audible = level > .003;
        Dancing = continuous || audible;
        if (audible)
            lastSound = time;
        if (!Manual && time - lastSound > 1.3 && hits.Count > 0)
            Reset();
        if (!Manual && Bpm > 0 && time - lastMatch > 2.3)
        {
            Bpm = confirmations = 0;
            correction = 0;
            period = .51;
        }

        double advance = dt * Math.PI / period;
        double adjust = Math.Sign(correction) * Math.Min(Math.Abs(correction), advance * .4);
        correction -= adjust;
        double before = Phase;
        Phase += advance + adjust;
        if (Manual && Math.Floor(before / Math.PI + .5) != Math.Floor(Phase / Math.PI + .5))
            impulse = 1;
        double drive = continuous && !audible ? .55 : Math.Min(1, Math.Sqrt(level) * 2);
        Energy += (drive - Energy) * (1 - Math.Exp(-dt * 10));

        if (!Manual)
            Listen(time, dt, level, audible);
        Pulse += (impulse - Pulse) * (1 - Math.Exp(-dt * 14));
        impulse *= Math.Exp(-dt * 11);
    }

    void Listen(double time, double dt, double level, bool audible)
    {
        double rise = level - previous;
        double noise = Math.Max(.004, Math.Max(average * .015, variation * 1.6));
        if (audible && rise > noise && level >= average && time - lastAccent >= .175)
        {
            impulse = Math.Min(1, rise / (noise * 3));
            lastAccent = time;
        }
        variation += (Math.Abs(rise) - variation) * (1 - Math.Exp(-dt * 2));
        double threshold = Math.Max(.004, average * (.02 + .10 * Math.Max(0, 1 - 2 * average)));
        if (audible && rise > threshold && level > average * .98)
        {
            double strength = Math.Min(1, rise / Math.Max(.04, average * 1.5));
            int n = hits.Count;
            if (n == 0 || time - hits[n - 1].Time >= .135)
            {
                while (hits.Count > 0 && time - hits[0].Time > 6)
                    hits.RemoveAt(0);
                hits.Add(new Hit { Time = time, Weight = strength });
                if (hits.Count >= 4)
                    Estimate(time);
            }
        }
        average += (level - average) * (1 - Math.Exp(-dt * 3));
        previous = level;
    }

    void Estimate(double now)
    {
        double best = 0,
            anchor = now,
            total = 0;
        int tempo = 0;
        var weights = new double[hits.Count];
        for (int i = 0; i < hits.Count; i++)
        {
            Hit h = hits[i];
            weights[i] = h.Weight * Math.Exp((h.Time - now) / 3);
            total += weights[i];
        }
        for (int bpm = 60; bpm <= 190; bpm++)
        {
            double interval = 60.0 / bpm;
            double tolerance = Math.Min(.068, interval * .15);
            for (int j = hits.Count - 1; j >= 0 && now - hits[j].Time < 1.1; j--)
            {
                double origin = hits[j].Time;
                double score = 0;
                int count = 0;
                for (int k = hits.Count - 1; k >= 0; k--)
                {
                    Hit h = hits[k];
                    double delta = origin - h.Time;
                    double error = (delta - Math.Round(delta / interval) * interval) / tolerance;
                    if (Math.Abs(error) >= 1)
                        continue;
                    count++;
                    score += weights[k] * (1 - error * error);
                }
                if (count < 4)
                    continue;
                double slots = 1 + (now - hits[0].Time) / interval;
                score = score / total * Math.Min(1, count / slots);
                if (score > best)
                {
                    best = score;
                    anchor = origin;
                    tempo = bpm;
                }
            }
        }
        if (best < .52)
        {
            confirmations = 0;
            return;
        }
        if (Math.Abs(tempo - candidate) > 3)
            confirmations = 0;
        candidate = tempo;
        confirmations++;
        if (confirmations < 2 && Math.Abs(Bpm - tempo) > 3)
            return;
        lastMatch = now;
        if (Bpm == 0 || Math.Abs(Bpm - tempo) > 3)
            period = 60.0 / tempo;
        else
            period = .75 * period + .25 * 60.0 / tempo;
        Bpm = (int)Math.Round(60 / period);
        double target = .5 + (now - anchor) / period;
        double offset = target - Phase / Math.PI;
        correction = (offset - Math.Round(offset)) * Math.PI;
    }
}
