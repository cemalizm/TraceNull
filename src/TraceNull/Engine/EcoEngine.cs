using TraceNull.Configuration;

namespace TraceNull.Engine;

/// <summary>
/// Converts CPU time deltas into energy consumption and carbon emission estimates.
///
/// Mathematical model (aligned with ISO/IEC 21031:2024 — SCI specification):
///   SCI = ((E × I) + M) / R
///   For this beta: M (embodied carbon) = 0, R = 1 (per invocation).
///
///   Utilization = Clamp(CpuTime / WallTime / ProcessorCount, 0.0, 1.0)
///   Energy (Wh) = TDP_watts × Utilization × WallTime_hours
///   Energy (kWh) = Energy_Wh / 1000
///   Carbon (gCO₂) = Energy_kWh × CarbonIntensity_gCO₂/kWh
///
/// Hardening (Refinement #4):
///   Zero-safe short-circuit when wallTime or utilization is zero.
///   Final NaN/Infinity safety net on all outputs as defense-in-depth.
/// </summary>
internal static class EcoEngine
{
    /// <summary>
    /// Run the full calculation pipeline for a completed <see cref="CpuSampler"/> measurement.
    /// Returns an <see cref="EcoResult"/> with all values set to <c>0.0</c> when the
    /// execution was faster than the OS clock granularity (~15.6ms on Windows).
    /// </summary>
    public static EcoResult Calculate(CpuSampler sampler, TraceNullOptions options)
    {
        double wallTimeHours = sampler.WallTime.TotalHours;
        double utilization   = sampler.CpuUtilization;

        // ── Refinement #4: Zero-safe short-circuit ────────────────────────────
        // Both properties already guard against zero/negative internally,
        // but we re-check here as the explicit "business rule" boundary:
        // zero wall time or zero utilization → zero energy → zero carbon.
        if (wallTimeHours <= 0.0 || utilization <= 0.0)
        {
            return new EcoResult(
                EnergyWattHours:      0.0,
                EnergyKilowattHours:  0.0,
                CarbonGrams:          0.0,
                CarbonIntensityUsed:  options.CarbonIntensityGramsPerKwh,
                CpuTdpUsed:           options.CpuTdpWatts
            );
        }

        // Step 1 — Energy (E)
        // TDP_watts × normalised_utilization × wall_time_hours = Wh
        double energyWh = options.CpuTdpWatts * utilization * wallTimeHours;

        // Step 2 — Convert to kWh
        double energyKwh = energyWh / 1_000.0;

        // Step 3 — Carbon (E × I)
        double carbonGrams = energyKwh * options.CarbonIntensityGramsPerKwh;

        // ── Defense-in-depth: sanitise outputs ────────────────────────────────
        // Should never trigger given the guards above, but ensures the library
        // never surfaces NaN or Infinity to callers even in unexpected edge cases.
        energyWh    = Sanitise(energyWh);
        energyKwh   = Sanitise(energyKwh);
        carbonGrams = Sanitise(carbonGrams);

        return new EcoResult(
            EnergyWattHours:      energyWh,
            EnergyKilowattHours:  energyKwh,
            CarbonGrams:          carbonGrams,
            CarbonIntensityUsed:  options.CarbonIntensityGramsPerKwh,
            CpuTdpUsed:           options.CpuTdpWatts
        );
    }

    /// <summary>Replaces NaN or Infinity with 0.0 as a final safety net.</summary>
    private static double Sanitise(double value) =>
        double.IsFinite(value) ? value : 0.0;
}

/// <summary>
/// Immutable value type carrying the results of a single EcoEngine calculation.
/// </summary>
internal readonly record struct EcoResult(
    double EnergyWattHours,
    double EnergyKilowattHours,
    double CarbonGrams,
    double CarbonIntensityUsed,
    double CpuTdpUsed
);
