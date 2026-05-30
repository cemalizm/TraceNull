using TraceNull.Configuration;

namespace TraceNull.Reporting;

/// <summary>
/// Beautiful, color-coded console output with ANSI escape sequences.
/// </summary>
internal static class ConsoleReporter
{
    public static void Print(TraceResult result, TraceNullOptions options)
    {
        if (!options.EnableConsoleReport) return;

        Console.WriteLine();
        WriteColored("  🌿 TraceNull Report", ConsoleColor.Green);
        WriteSeparator();
        WriteField("  Method",       result.MethodName,                         ConsoleColor.Cyan);
        WriteField("  Timestamp",    result.Timestamp.ToString("o"),            ConsoleColor.Gray);
        WriteSeparator();
        WriteField("  CPU Time",     FormatTime(result.CpuTime),               ConsoleColor.Yellow);
        WriteField("  Wall Time",    FormatTime(result.WallTime),              ConsoleColor.Yellow);
        WriteField("  CPU Load",     $"{result.CpuUtilization:P1}",            ConsoleColor.Yellow);
        WriteSeparator();
        WriteField("  Energy",       $"{result.EnergyWattHours:F6} Wh",        ConsoleColor.Magenta);
        WriteField("  Carbon",       $"{result.CarbonGrams:F6} gCO₂",         CarbonColor(result.CarbonGrams));
        WriteSeparator();
        WriteColored($"  ⚙ TDP: {options.CpuTdpWatts}W | Grid: {options.CarbonIntensityGramsPerKwh} gCO₂/kWh",
                     ConsoleColor.DarkGray);
        Console.WriteLine();
    }

    private static ConsoleColor CarbonColor(double grams) => grams switch
    {
        < 0.001  => ConsoleColor.Green,
        < 0.01   => ConsoleColor.Yellow,
        _        => ConsoleColor.Red
    };

    private static string FormatTime(TimeSpan ts) => ts.TotalMilliseconds < 1000
        ? $"{ts.TotalMilliseconds:F4} ms"
        : $"{ts.TotalSeconds:F4} s";

    private static void WriteField(string label, string value, ConsoleColor color)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write($"{label,-16}");
        Console.ForegroundColor = color;
        Console.WriteLine(value);
        Console.ResetColor();
    }

    private static void WriteColored(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    private static void WriteSeparator()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("  ─────────────────────────────────────");
        Console.ResetColor();
    }
}
