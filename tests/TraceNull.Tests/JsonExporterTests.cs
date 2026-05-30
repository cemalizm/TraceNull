using System.Text.Json;
using TraceNull.Configuration;
using Xunit;

namespace TraceNull.Tests;

public class JsonExporterTests : IDisposable
{
    private readonly string _tempPath;

    public JsonExporterTests()
    {
        _tempPath = Path.Combine(Path.GetTempPath(), $"tracenull-test-{Guid.NewGuid()}.json");
        TraceNull.ResetConfiguration();
    }

    [Fact]
    public void Export_CreatesValidJsonFile()
    {
        TraceNull.Configure(opts =>
        {
            opts.OutputPath = _tempPath;
            opts.EnableConsoleReport = false;
        });

        TraceNull.Track(() => Thread.Sleep(10));
        
        Assert.True(File.Exists(_tempPath));
        var json = File.ReadAllText(_tempPath);
        var doc = JsonDocument.Parse(json);
        Assert.Equal("https://tracenull.dev/schema/v1", 
            doc.RootElement.GetProperty("schema").GetString());
    }

    [Fact]
    public void Export_AppendsMultipleTraces()
    {
        TraceNull.ResetConfiguration();

        TraceNull.Configure(opts =>
        {
            opts.OutputPath = _tempPath;
            opts.EnableConsoleReport = false;
        });

        TraceNull.Track(() => Thread.Sleep(10));
        TraceNull.Track(() => Thread.Sleep(10));

        var json = File.ReadAllText(_tempPath);
        var doc = JsonDocument.Parse(json);
        var traces = doc.RootElement.GetProperty("traces");
        Assert.Equal(2, traces.GetArrayLength());
    }

    public void Dispose()
    {
        if (File.Exists(_tempPath))
        {
            try { File.Delete(_tempPath); } catch { /* Ignore cleanup errors in tests */ }
        }
    }
}
