using System.Runtime.InteropServices;

namespace TraceNull.Reporting;

/// <summary>
/// Internal DTOs for JSON serialization.
/// These models mirror the camelCase structure of tracenull-schema.json.
/// </summary>
internal sealed record TraceJsonDocument
{
    public string Schema { get; init; } = "https://tracenull.dev/schema/v1";
    public string Version { get; init; } = "1.0.0-beta";
    public DateTimeOffset GeneratedAt { get; init; } = DateTimeOffset.UtcNow;
    public List<TraceJsonEntry> Traces { get; init; } = [];
}

internal sealed record TraceJsonEntry
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Method { get; init; } = string.Empty;
    public DateTimeOffset Timestamp { get; init; }
    public TraceMetrics Metrics { get; init; } = new();
    public EnergyMetrics Energy { get; init; } = new();
    public CarbonMetrics Carbon { get; init; } = new();
    public EnvironmentInfo Environment { get; init; } = new();
}

internal sealed record TraceMetrics
{
    public double CpuTimeMs { get; init; }
    public double WallTimeMs { get; init; }
    public double CpuUtilization { get; init; }
}

internal sealed record EnergyMetrics
{
    public double Wh { get; init; }
    public double Kwh { get; init; }
}

internal sealed record CarbonMetrics
{
    public double GramsCo2 { get; init; }
    public double IntensityGramsPerKwh { get; init; }
    public string Region { get; init; } = "configured";
}

internal sealed record EnvironmentInfo
{
    public double CpuTdpWatts { get; init; }
    public string Runtime { get; init; } = RuntimeInformation.FrameworkDescription;
    public string Os { get; init; } = RuntimeInformation.OSDescription;
    public string MachineName { get; init; } = Environment.MachineName;
}
