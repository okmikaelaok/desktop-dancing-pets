using System;

class Rhythm
{
    const double StepSeconds = .51;
    public double Phase;
    public bool Dancing;

    public void Update(double dt, double level, bool continuous = false)
    {
        Dancing = continuous || level > .003;
        Phase = (Phase + dt * Math.PI / StepSeconds) % (2 * Math.PI);
    }
}
