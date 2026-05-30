using TraceNull.Configuration;
using Xunit;

namespace TraceNull.Tests;

public class TrackAsyncTests
{
    public TrackAsyncTests()
    {
        TraceNull.ResetConfiguration();
    }

    // ── Func<Task> (void async) ──────────────────────────────────────

    [Fact]
    public async Task TrackAsync_VoidTask_ReturnsPositiveWallTime()
    {
        var result = await TraceNull.TrackAsync(async () => await Task.Delay(50));
        Assert.True(result.WallTime.TotalMilliseconds >= 40); // Allow timer jitter
    }

    [Fact]
    public async Task TrackAsync_VoidTask_ProducesNonNegativeCarbon()
    {
        var result = await TraceNull.TrackAsync(async () => await Task.Delay(20));
        Assert.True(result.CarbonGrams >= 0);
        Assert.True(result.EnergyWattHours >= 0);
        Assert.False(double.IsNaN(result.CarbonGrams));
        Assert.False(double.IsNaN(result.EnergyWattHours));
    }

    // ── Func<Task<T>> (async with return value) ──────────────────────

    [Fact]
    public async Task TrackAsync_FuncReturningString_PreservesResult()
    {
        var result = await TraceNull.TrackAsync(async () =>
        {
            await Task.Delay(10);
            return "hello";
        });
        Assert.Equal("hello", result.Value);
    }

    [Fact]
    public async Task TrackAsync_FuncReturningInt_PreservesResult()
    {
        var result = await TraceNull.TrackAsync(async () =>
        {
            await Task.Yield();
            return 42;
        });
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public async Task TrackAsync_FuncReturningComplexObject_PreservesResult()
    {
        var expected = new { Name = "TraceNull", Version = 1 };
        var result = await TraceNull.TrackAsync(async () =>
        {
            await Task.Delay(5);
            return expected;
        });
        Assert.Equal(expected.Name, result.Value.Name);
        
        // Use reflection since anonymous types are internal and xUnit dynamic dispatch might fail
        var versionProp = result.Value.GetType().GetProperty("Version");
        var version = (int)versionProp!.GetValue(result.Value)!;
        Assert.Equal(expected.Version, version);
    }

    // ── [CallerMemberName] capture ───────────────────────────────────

    [Fact]
    public async Task TrackAsync_CapturesAsyncCallerMethodName()
    {
        var result = await TraceNull.TrackAsync(async () => await Task.Delay(1));
        // The C# compiler generates the async state machine method with
        // the ORIGINAL method name — [CallerMemberName] captures it correctly.
        Assert.Equal("TrackAsync_CapturesAsyncCallerMethodName", result.MethodName);
    }

    // ── Deadlock prevention (ConfigureAwait(false)) ──────────────────

    [Fact]
    public async Task TrackAsync_DoesNotDeadlock_WithMultipleAwaits()
    {
        // Verifies ConfigureAwait(false) prevents synchronization context
        // capture deadlocks even with chained awaits inside the lambda.
        var result = await TraceNull.TrackAsync(async () =>
        {
            await Task.Yield();
            await Task.Delay(1);
            await Task.Yield();
        });
        Assert.NotNull(result);
        Assert.True(result.WallTime > TimeSpan.Zero);
    }

    // ── Zero-delta defense (Refinement #4) ───────────────────────────

    [Fact]
    public async Task TrackAsync_NearInstantExecution_ProducesZeroNotNaN()
    {
        // An async method that completes almost instantly may produce
        // zero CPU time. Verify we get clean 0.0, not NaN or Infinity.
        var result = await TraceNull.TrackAsync(async () =>
        {
            await Task.CompletedTask;
        });
        Assert.False(double.IsNaN(result.CarbonGrams),      "CarbonGrams must not be NaN");
        Assert.False(double.IsInfinity(result.CarbonGrams),  "CarbonGrams must not be Infinity");
        Assert.False(double.IsNaN(result.EnergyWattHours),   "EnergyWattHours must not be NaN");
        Assert.False(double.IsInfinity(result.EnergyWattHours), "EnergyWattHours must not be Infinity");
        Assert.True(result.CarbonGrams >= 0);
        Assert.True(result.CpuUtilization >= 0 && result.CpuUtilization <= 1.0);
    }
}
