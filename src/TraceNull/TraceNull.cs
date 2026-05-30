using System.Runtime.CompilerServices;
using TraceNull.Configuration;
using TraceNull.Engine;
using TraceNull.Reporting;

[assembly: InternalsVisibleTo("TraceNull.Tests")]

namespace TraceNull;

/// <summary>
/// The sole public entry point for TraceNull.
/// Trace your execution. Nullify your carbon footprint.
///
/// Usage:
///   TraceNull.Track(() => MyWork());
///   var result = TraceNull.Track(() => Compute());
///   await TraceNull.TrackAsync(async () => await FetchAsync());
///   await TraceNull.TrackAsync(async () => await FetchAsync()); // returns TraceResult&lt;T&gt;
/// </summary>
public static class TraceNull
{
    private static TraceNullOptions _options = TraceNullOptions.Default;
    private static bool _isConfigured;

    // ── Configuration ────────────────────────────────────────────────────────

    /// <summary>
    /// Optionally configure TraceNull before first use.
    /// Zero-config by default — this call is never required.
    /// Must be called before the first Track/TrackAsync call.
    /// </summary>
    /// <param name="configure">Configuration delegate.</param>
    /// <example>
    /// TraceNull.Configure(opts => {
    ///     opts.CpuTdpWatts = 45;
    ///     opts.CarbonIntensityGramsPerKwh = 233; // France nuclear grid
    /// });
    /// </example>
    public static void Configure(Action<TraceNullOptions> configure)
    {
        if (_isConfigured)
            throw new InvalidOperationException("TraceNull options cannot be modified after Configure() has been called.");

        var opts = TraceNullOptions.Default;
        configure(opts);
        opts.Freeze();
        _options = opts;
        _isConfigured = true;
    }

    /// <summary>
    /// For internal testing only. Resets the configuration to default.
    /// </summary>
    internal static void ResetConfiguration()
    {
        _options = TraceNullOptions.Default;
        _isConfigured = false;
    }

    // ── Synchronous Tracking ──────────────────────────────────────────────────

    /// <summary>
    /// Track a void synchronous action.
    /// </summary>
    /// <param name="action">The code block to profile.</param>
    /// <param name="caller">Auto-captured calling method name. Do not pass this argument.</param>
    /// <returns>Profiling result with energy and carbon metrics.</returns>
    /// <example>
    /// TraceNull.Track(() => MyAlgorithm());
    /// </example>
    public static TraceResult Track(Action action, [CallerMemberName] string? caller = null)
    {
        var sampler = new CpuSampler();
        sampler.Start();
        action();
        sampler.Stop();
        return Finalize(sampler, caller);
    }

    /// <summary>
    /// Track a synchronous function and capture its return value.
    /// </summary>
    /// <typeparam name="T">The return type of the tracked function.</typeparam>
    /// <param name="func">The function to profile.</param>
    /// <param name="caller">Auto-captured calling method name. Do not pass this argument.</param>
    /// <returns>Profiling result with energy, carbon metrics, and the function's return value.</returns>
    /// <example>
    /// var result = TraceNull.Track(() => CalculateData());
    /// Console.WriteLine(result.Value);
    /// </example>
    public static TraceResult<T> Track<T>(Func<T> func, [CallerMemberName] string? caller = null)
    {
        var sampler = new CpuSampler();
        sampler.Start();
        T value = func();
        sampler.Stop();
        return Finalize(sampler, caller, value);
    }

    // ── Asynchronous Tracking ─────────────────────────────────────────────────

    /// <summary>
    /// Track an asynchronous void operation.
    /// </summary>
    /// <param name="asyncAction">The async operation to profile.</param>
    /// <param name="caller">Auto-captured calling method name. Do not pass this argument.</param>
    /// <returns>A task that resolves to the profiling result.</returns>
    /// <example>
    /// await TraceNull.TrackAsync(async () => await FetchDataAsync());
    /// </example>
    public static async Task<TraceResult> TrackAsync(
        Func<Task> asyncAction,
        [CallerMemberName] string? caller = null)
    {
        var sampler = new CpuSampler();
        sampler.Start();
        await asyncAction().ConfigureAwait(false);
        sampler.Stop();
        return Finalize(sampler, caller);
    }

    /// <summary>
    /// Track an asynchronous function and capture its return value.
    /// </summary>
    /// <typeparam name="T">The return type of the tracked async function.</typeparam>
    /// <param name="asyncFunc">The async function to profile.</param>
    /// <param name="caller">Auto-captured calling method name. Do not pass this argument.</param>
    /// <returns>A task that resolves to the profiling result with the function's return value.</returns>
    /// <example>
    /// var result = await TraceNull.TrackAsync(async () => await client.GetStringAsync(url));
    /// Console.WriteLine(result.Value);
    /// </example>
    public static async Task<TraceResult<T>> TrackAsync<T>(
        Func<Task<T>> asyncFunc,
        [CallerMemberName] string? caller = null)
    {
        var sampler = new CpuSampler();
        sampler.Start();
        T value = await asyncFunc().ConfigureAwait(false);
        sampler.Stop();
        return Finalize(sampler, caller, value);
    }

    // ── Internal Pipeline ─────────────────────────────────────────────────────

    private static TraceResult Finalize(CpuSampler sampler, string? caller)
    {
        var eco = EcoEngine.Calculate(sampler, _options);
        var result = new TraceResult(caller, sampler, eco);
        ConsoleReporter.Print(result, _options);
        JsonExporter.Export(result, _options);
        return result;
    }

    private static TraceResult<T> Finalize<T>(CpuSampler sampler, string? caller, T value)
    {
        var eco = EcoEngine.Calculate(sampler, _options);
        var result = new TraceResult<T>(caller, sampler, eco, value);
        ConsoleReporter.Print(result, _options);
        JsonExporter.Export(result, _options);
        return result;
    }
}
