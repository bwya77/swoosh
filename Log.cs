using System.IO;
using System.Diagnostics;

namespace Swoosh;

/// <summary>Minimal file logger for diagnosing input/snap behavior.</summary>
public static class Log
{
    private static readonly string Path =
        System.IO.Path.Combine(System.IO.Path.GetTempPath(), "swoosh.log");
    private static readonly object Gate = new();

    /// <summary>
    /// When true, high-frequency per-frame input diagnostics are emitted. Off by
    /// default: the touchpad decoder runs on the real-time input thread at up to
    /// ~1 kHz, where formatting diagnostic strings and writing them to disk every
    /// frame would dominate the hot path. Enable by setting the SWOOSH_LOG
    /// environment variable (1, true, yes, or on) before launching Swoosh.
    /// </summary>
    public static readonly bool Verbose = ParseVerbose();

    private static bool ParseVerbose()
    {
        var v = Environment.GetEnvironmentVariable("SWOOSH_LOG")?.Trim();
        if (string.IsNullOrEmpty(v)) return false;
        return v == "1"
            || v.Equals("true", StringComparison.OrdinalIgnoreCase)
            || v.Equals("yes", StringComparison.OrdinalIgnoreCase)
            || v.Equals("on", StringComparison.OrdinalIgnoreCase);
    }

    public static void Write(string msg)
    {
        try
        {
            lock (Gate)
                File.AppendAllText(Path, $"{DateTime.Now:HH:mm:ss.fff}  {msg}{Environment.NewLine}");
        }
        catch { /* ignore */ }
    }
}

/// <summary>Low-overhead opt-in perf timing helper for hot-path latency traces.</summary>
public static class Perf
{
    public static readonly bool Enabled = ParseEnabled();
    private static readonly double TickMs = 1000.0 / Stopwatch.Frequency;

    private static bool ParseEnabled()
    {
        var v = Environment.GetEnvironmentVariable("SWOOSH_PERF")?.Trim();
        if (string.IsNullOrEmpty(v)) return false;
        return v == "1"
            || v.Equals("true", StringComparison.OrdinalIgnoreCase)
            || v.Equals("yes", StringComparison.OrdinalIgnoreCase)
            || v.Equals("on", StringComparison.OrdinalIgnoreCase);
    }

    public static long Stamp() => Stopwatch.GetTimestamp();

    public static double ElapsedMs(long startStamp) =>
        (Stopwatch.GetTimestamp() - startStamp) * TickMs;

    public static void Mark(string stage, long startStamp, string? details = null)
    {
        if (!Enabled) return;
        var text = details is null ? string.Empty : $" {details}";
        Log.Write($"PERF {stage} {ElapsedMs(startStamp):0.00}ms{text}");
    }
}
