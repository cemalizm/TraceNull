using System.Text.Json;
using System.Text.Json.Serialization;
using TraceNull.Configuration;

namespace TraceNull.Reporting;

/// <summary>
/// Handles the serialization and export of <see cref="TraceResult"/> objects to a JSON file.
/// </summary>
internal static class JsonExporter
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private static readonly object FileLock = new();

    /// <summary>
    /// Exports a trace result to the configured JSON file.
    /// Appends to an existing file's "traces" array, or creates a new file if one does not exist.
    /// Thread-safe via a static lock.
    /// </summary>
    public static void Export(TraceResult result, TraceNullOptions options)
    {
        if (!options.EnableJsonExport)
            return;

        var entry = ToJsonEntry(result, options);

        lock (FileLock)
        {
            var traces = ReadExistingTraces(options.OutputPath);
            traces.Add(entry);

            var document = new TraceJsonDocument
            {
                Traces = traces
            };

            var json = JsonSerializer.Serialize(document, SerializerOptions);

            // Ensure the directory exists before writing
            var directory = Path.GetDirectoryName(options.OutputPath);
            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(options.OutputPath, json);
        }
    }

    private static TraceJsonEntry ToJsonEntry(TraceResult result, TraceNullOptions options)
    {
        return new TraceJsonEntry
        {
            Method = result.MethodName,
            Timestamp = result.Timestamp,
            Metrics = new TraceMetrics
            {
                CpuTimeMs = result.CpuTime.TotalMilliseconds,
                WallTimeMs = result.WallTime.TotalMilliseconds,
                CpuUtilization = result.CpuUtilization
            },
            Energy = new EnergyMetrics
            {
                Wh = result.EnergyWattHours,
                Kwh = result.EcoDetails.EnergyKilowattHours
            },
            Carbon = new CarbonMetrics
            {
                GramsCo2 = result.CarbonGrams,
                IntensityGramsPerKwh = options.CarbonIntensityGramsPerKwh
            },
            Environment = new EnvironmentInfo
            {
                CpuTdpWatts = options.CpuTdpWatts
            }
        };
    }

    private static List<TraceJsonEntry> ReadExistingTraces(string path)
    {
        if (!File.Exists(path))
            return [];

        try
        {
            var json = File.ReadAllText(path);
            var document = JsonSerializer.Deserialize<TraceJsonDocument>(json, SerializerOptions);
            return document?.Traces ?? [];
        }
        catch
        {
            // If the file is corrupted or unreadable, we start fresh to prevent crashing the host application.
            return [];
        }
    }
}
