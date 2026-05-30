using System.Diagnostics;

namespace TraceNull.Engine;

/// <summary>
/// Ultra-lightweight CPU time measurement using two Process.TotalProcessorTime snapshots.
/// No background threads. No ETW events. No P/Invoke. No allocations beyond the struct itself.
///
/// Hardening applied:
///   Refinement #2 — Multi-core normalization via Environment.ProcessorCount
///   Refinement #3 — Pre-trace GC flush for micro-benchmark isolation
///   Refinement #4 — NaN/DivideByZero guard when WallTime delta is zero
/// </summary>
internal sealed class CpuSampler
{
    private TimeSpan _cpuStart;
    private TimeSpan _cpuEnd;
    private long _wallStart;
    private long _wallEnd;

    /// <summary>
    /// Snapshot CPU time and wall clock BEFORE execution.
    /// Performs a full GC flush to isolate the trace from memory pressure
    /// caused by any unrelated prior execution (BenchmarkDotNet isolation pattern).
    /// </summary>
    public void Start()
    {
        // ── Refinement #3: Micro-Benchmark Isolation ──────────────────────────
        // Force full GC cycle: Gen0→Gen2 + finalizers + second Gen0→Gen2 pass.
        // The second collect is required to reclaim objects promoted during finalization.
        // This prevents stale GC work from inflating our CPU time measurement.
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        // Capture baseline AFTER GC to exclude GC overhead from the measurement.
        _cpuStart = Process.GetCurrentProcess().TotalProcessorTime;
        _wallStart = Stopwatch.GetTimestamp();
    }

    /// <summary>
    /// Snapshot CPU time and wall clock AFTER execution.
    /// Wall clock is captured first to minimize the measurement window.
    /// </summary>
    public void Stop()
    {
        // Wall clock first — tightest possible window around the tracked code.
        _wallEnd = Stopwatch.GetTimestamp();
        _cpuEnd = Process.GetCurrentProcess().TotalProcessorTime;
    }

    /// <summary>
    /// Delta CPU time consumed by the tracked block across all logical cores.
    /// On an 8-core machine this can represent up to 8× the wall time.
    /// </summary>
    public TimeSpan CpuTime => _cpuEnd - _cpuStart;

    /// <summary>
    /// High-resolution wall-clock elapsed time.
    /// Uses Stopwatch.GetElapsedTime — the .NET 10 idiomatic path (no heap allocation).
    /// </summary>
    public TimeSpan WallTime => Stopwatch.GetElapsedTime(_wallStart, _wallEnd);

    /// <summary>
    /// Normalized CPU utilization ratio, clamped to [0.0, 1.0].
    ///
    /// Process.TotalProcessorTime aggregates CPU time across ALL logical cores.
    /// On an N-core machine running fully parallel code, the raw ratio reaches N.0 (N×100%).
    /// We normalize by dividing by <see cref="Environment.ProcessorCount"/>, then clamp
    /// to [0.0, 1.0] to produce a clean single-unit load percentage the EcoEngine can consume.
    ///
    /// Returns 0.0 when WallTime is at or below zero (sub-clock-granularity execution),
    /// which prevents NaN and DivideByZeroException downstream.
    /// </summary>
    public double CpuUtilization
    {
        get
        {
            // ── Refinement #4: NaN / DivideByZero guard ───────────────────────
            double wallMs = WallTime.TotalMilliseconds;
            if (wallMs <= 0.0)
                return 0.0;

            // ── Refinement #2: Multi-core normalization ───────────────────────
            double rawRatio = CpuTime.TotalMilliseconds / wallMs;
            double normalized = rawRatio / Environment.ProcessorCount;

            // Hyper-threading can occasionally push slightly above 1.0 even after
            // normalization — clamp defensively.
            return Math.Clamp(normalized, 0.0, 1.0);
        }
    }
}
