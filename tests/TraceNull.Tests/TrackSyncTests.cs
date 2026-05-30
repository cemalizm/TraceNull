using System.Runtime.CompilerServices;
using Xunit;
using TraceNull.Configuration;

namespace TraceNull.Tests;

public class TrackSyncTests
{
    public TrackSyncTests()
    {
        TraceNull.ResetConfiguration();
    }

    [Fact]
    public void Track_VoidAction_ReturnsPositiveWallTime()
    {
        var result = TraceNull.Track(() => Thread.Sleep(50));
        Assert.True(result.WallTime.TotalMilliseconds >= 40); // Allow timer jitter
    }

    [Fact]
    public void Track_FuncWithReturnValue_PreservesResult()
    {
        var result = TraceNull.Track(() => 42);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void Track_CapturesCallerMethodName()
    {
        var result = TraceNull.Track(() => { });
        Assert.Equal("Track_CapturesCallerMethodName", result.MethodName);
    }
}
