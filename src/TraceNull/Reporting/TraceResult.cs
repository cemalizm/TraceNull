using TraceNull.Engine;

namespace TraceNull.Reporting;

/// <summary>
/// Immutable profiling result for a void tracked operation.
/// Carries all timing, energy, and carbon metrics for a single <c>Track()</c> invocation.
/// </summary>
public record TraceResult
{
    /// <summary>Name of the calling method. Auto-captured via <c>[CallerMemberName]</c>.</summary>
    public string MethodName { get; }

    /// <summary>UTC timestamp recorded when the trace completed.</summary>
    public DateTimeOffset Timestamp { get; }

    /// <summary>CPU time consumed across all logical cores.</summary>
    public TimeSpan CpuTime { get; }

    /// <summary>Wall-clock elapsed time (actual duration as perceived by the user).</summary>
    public TimeSpan WallTime { get; }

    /// <summary>
    /// Normalised CPU utilization ratio in [0.0, 1.0].
    /// Computed as <c>CpuTime / WallTime / ProcessorCount</c>, clamped.
    /// </summary>
    public double CpuUtilization { get; }

    /// <summary>Estimated energy consumed in Watt-hours (Wh).</summary>
    public double EnergyWattHours { get; }

    /// <summary>Estimated carbon emissions in grams of CO₂.</summary>
    public double CarbonGrams { get; }

    /// <summary>Full eco-calculation details. Internal-only — used by JSON exporter.</summary>
    internal EcoResult EcoDetails { get; }

    internal TraceResult(string? caller, CpuSampler sampler, EcoResult eco)
    {
        MethodName     = caller ?? "anonymous";
        Timestamp      = DateTimeOffset.UtcNow;
        CpuTime        = sampler.CpuTime;
        WallTime       = sampler.WallTime;
        CpuUtilization = sampler.CpuUtilization;
        EnergyWattHours = eco.EnergyWattHours;
        CarbonGrams    = eco.CarbonGrams;
        EcoDetails     = eco;
    }
}

/// <summary>
/// Immutable profiling result for a tracked function with a return value.
/// Inherits all timing and carbon metrics from <see cref="TraceResult"/>.
/// </summary>
/// <typeparam name="T">The return type of the tracked function.</typeparam>
public sealed record TraceResult<T> : TraceResult
{
    /// <summary>The return value of the tracked function. Never null for non-nullable types.</summary>
    public T Value { get; }

    internal TraceResult(string? caller, CpuSampler sampler, EcoResult eco, T value)
        : base(caller, sampler, eco)
    {
        Value = value;
    }
}
