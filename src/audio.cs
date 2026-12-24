using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Read peak levels only. No audio buffers or microphone access.
class Audio : IDisposable
{
    [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
    class Enumerator { }

    [
        ComImport,
        Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"),
        InterfaceType(ComInterfaceType.InterfaceIsIUnknown)
    ]
    interface Devices
    {
        void EnumAudioEndpoints(int flow, uint mask, out Collection result);
    }

    [
        ComImport,
        Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"),
        InterfaceType(ComInterfaceType.InterfaceIsIUnknown)
    ]
    interface Collection
    {
        void GetCount(out uint count);
        void Item(uint index, out Device device);
    }

    [
        ComImport,
        Guid("D666063F-1587-4E43-81F1-B948E807363F"),
        InterfaceType(ComInterfaceType.InterfaceIsIUnknown)
    ]
    interface Device
    {
        void Activate(
            ref Guid id,
            uint context,
            IntPtr args,
            [MarshalAs(UnmanagedType.IUnknown)] out object result
        );
    }

    [
        ComImport,
        Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064"),
        InterfaceType(ComInterfaceType.InterfaceIsIUnknown)
    ]
    interface Meter
    {
        void GetPeakValue(out float value);
    }

    [
        ComImport,
        Guid("5CDF2C82-841E-4546-9722-0CF74078229A"),
        InterfaceType(ComInterfaceType.InterfaceIsIUnknown)
    ]
    interface Volume
    {
        void RegisterControlChangeNotify();
        void UnregisterControlChangeNotify();
        void GetChannelCount();
        void SetMasterVolumeLevel();
        void SetMasterVolumeLevelScalar();
        void GetMasterVolumeLevel();
        void GetMasterVolumeLevelScalar(out float level);
        void SetChannelVolumeLevel();
        void SetChannelVolumeLevelScalar();
        void GetChannelVolumeLevel();
        void GetChannelVolumeLevelScalar();
        void SetMute();
        void GetMute(out int muted);
    }

    List<Volume> controls = new List<Volume>();
    List<Meter> meters = new List<Meter>();
    double refresh = -1;
    public int Count
    {
        get { return meters.Count; }
    }
    public int VolumeReads;
    public float RawPeak,
        AudiblePeak;
    public string Error = "";

    public void Dispose()
    {
        foreach (var m in meters)
            Marshal.ReleaseComObject(m);
        meters.Clear();
        foreach (var v in controls)
            if (v != null)
                Marshal.ReleaseComObject(v);
        controls.Clear();
    }

    void Scan()
    {
        Dispose();
        Devices devices = null;
        Collection list = null;
        try
        {
            devices = (Devices)new Enumerator();
            devices.EnumAudioEndpoints(0, 1, out list);
            uint count;
            list.GetCount(out count);
            Guid id = typeof(Meter).GUID;
            for (uint i = 0; i < count; i++)
            {
                Device device = null;
                try
                {
                    list.Item(i, out device);
                    object result;
                    device.Activate(ref id, 23, IntPtr.Zero, out result);
                    meters.Add((Meter)result);
                    Guid vid = typeof(Volume).GUID;
                    Volume volume = null;
                    try
                    {
                        device.Activate(ref vid, 23, IntPtr.Zero, out result);
                        volume = (Volume)result;
                    }
                    finally
                    {
                        controls.Add(volume);
                    }
                }
                catch (COMException e)
                {
                    Error = e.Message;
                }
                finally
                {
                    if (device != null)
                        Marshal.ReleaseComObject(device);
                }
            }
        }
        catch (COMException e)
        {
            Error = e.Message;
        }
        finally
        {
            if (list != null)
                Marshal.ReleaseComObject(list);
            if (devices != null)
                Marshal.ReleaseComObject(devices);
        }
    }

    public float Peak(double time)
    {
        if (time >= refresh)
        {
            Scan();
            refresh = time + 8;
        }
        float peak = 0;
        for (int i = 0; i < meters.Count; i++)
        {
            try
            {
                float p;
                meters[i].GetPeakValue(out p);
                RawPeak = Math.Max(RawPeak, p);
                if (p <= peak && VolumeReads >= meters.Count)
                    continue;
                if (controls[i] != null)
                {
                    int muted;
                    float volume;
                    controls[i].GetMute(out muted);
                    controls[i].GetMasterVolumeLevelScalar(out volume);
                    VolumeReads++;
                    if (muted != 0 || volume == 0)
                        continue;
                }
                peak = Math.Max(peak, p);
                AudiblePeak = Math.Max(AudiblePeak, p);
            }
            catch (COMException) { }
        }
        return peak;
    }
}

class Rhythm
{
    public double Pulse,
        Phase,
        Energy;
    public bool Dancing;
    double average,
        lastBeat = -1,
        period = .51;

    public void Update(double time, double dt, double level)
    {
        Dancing = level > .003;
        average += (level - average) * (1 - Math.Exp(-dt * 3));
        Energy += (Math.Min(1, Math.Sqrt(level) * 2) - Energy) * (1 - Math.Exp(-dt * 10));
        Pulse *= Math.Exp(-dt * 7);
        double gap = time - lastBeat;
        if (level > Math.Max(.007, average * 1.35) && gap > .265)
        {
            if (gap < .85)
                period = .75 * period + .25 * gap;
            lastBeat = time;
            Pulse = 1;
        }
        Phase += dt * Math.PI / period;
    }
}
