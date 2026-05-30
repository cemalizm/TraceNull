using TraceNull.Configuration;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace TraceNull.Tests;

public class ConfigurationTests
{
    public ConfigurationTests()
    {
        TraceNull.ResetConfiguration();
    }

    [Fact]
    public void Configure_ThrowsIfCalledTwice()
    {
        TraceNull.Configure(opts => opts.CpuTdpWatts = 45);
        Assert.Throws<InvalidOperationException>(() => TraceNull.Configure(opts => opts.CpuTdpWatts = 65));
        TraceNull.ResetConfiguration();
    }

    [Fact]
    public void Configure_ValidatesPositiveTdp()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TraceNull.Configure(opts => opts.CpuTdpWatts = -5));
        TraceNull.ResetConfiguration();
    }
}
