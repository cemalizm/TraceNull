namespace TraceNull.Configuration;

/// <summary>
/// Configurable options for the TraceNull profiler.
/// Sensible defaults are provided — zero-configuration is fully supported.
///
/// Output path resolution order:
///   1. Explicit <see cref="OutputPath"/> assignment via <c>Configure()</c>
///   2. <c>TRACENULL_OUTPUT_PATH</c> environment variable
///   3. Hardcoded fallback: <c>"tracenull.json"</c>
/// </summary>
public sealed class TraceNullOptions
{
    private bool _frozen;

    /// <summary>
    /// CPU Thermal Design Power in Watts.
    /// Used as the energy consumption baseline for calculations.
    /// Default: <c>65W</c> (conservative developer workstation estimate).
    /// Common values: 15W (ultrabook), 45W (laptop), 65W (desktop), 125W+ (workstation).
    /// </summary>
    public double CpuTdpWatts
    {
        get => _cpuTdpWatts;
        set { ThrowIfFrozen(); _cpuTdpWatts = Guard.Positive(value, nameof(CpuTdpWatts)); }
    }
    private double _cpuTdpWatts = 65.0;

    /// <summary>
    /// Regional grid carbon intensity in gCO₂/kWh.
    /// Default: <c>400</c> (Turkey 2025 grid average ~395 gCO₂/kWh).
    /// Reference values: France ~67, Germany ~350, Turkey ~400, Poland ~750, World ~475.
    /// </summary>
    public double CarbonIntensityGramsPerKwh
    {
        get => _carbonIntensityGramsPerKwh;
        set { ThrowIfFrozen(); _carbonIntensityGramsPerKwh = Guard.Positive(value, nameof(CarbonIntensityGramsPerKwh)); }
    }
    private double _carbonIntensityGramsPerKwh = 400.0;

    /// <summary>
    /// Output file path for <c>tracenull.json</c>.
    /// Resolution order: explicit set → TRACENULL_OUTPUT_PATH env var → "tracenull.json".
    /// Supports absolute and relative paths.
    /// </summary>
    public string OutputPath
    {
        get => _outputPath;
        set { ThrowIfFrozen(); _outputPath = Guard.NotEmpty(value, nameof(OutputPath)); }
    }
    private string _outputPath =
        Environment.GetEnvironmentVariable("TRACENULL_OUTPUT_PATH") ?? "tracenull.json";

    /// <summary>
    /// Enable or disable the color-coded console report.
    /// Default: <c>true</c>. Set to <c>false</c> for CI/CD pipelines or quiet mode.
    /// </summary>
    public bool EnableConsoleReport
    {
        get => _enableConsoleReport;
        set { ThrowIfFrozen(); _enableConsoleReport = value; }
    }
    private bool _enableConsoleReport = true;

    /// <summary>
    /// Enable or disable JSON file export.
    /// Default: <c>true</c>. Set to <c>false</c> for ephemeral or test environments.
    /// </summary>
    public bool EnableJsonExport
    {
        get => _enableJsonExport;
        set { ThrowIfFrozen(); _enableJsonExport = value; }
    }
    private bool _enableJsonExport = true;

    /// <summary>
    /// Freezes the options object, making it immutable.
    /// Called automatically by <c>TraceNull.Configure()</c> after the delegate completes.
    /// </summary>
    internal void Freeze() => _frozen = true;

    private void ThrowIfFrozen()
    {
        if (_frozen)
            throw new InvalidOperationException(
                "TraceNull options cannot be modified after Configure() has been called. " +
                "Call Configure() once at application startup.");
    }

    /// <summary>
    /// Creates a fresh options instance with all defaults applied.
    /// </summary>
    public static TraceNullOptions Default => new();
}
