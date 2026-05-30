# TraceNull v1.0.0-Beta

> *"Trace your execution. Nullify your carbon footprint."*

A production-ready, open-source Green Software profiling library for **.NET 10** that estimates the carbon footprint of any code block with a single line of code. Designed with the zero-configuration, weightless elegance of Lua.

## Features
- **Zero-Configuration:** Start profiling instantly with a single line of code.
- **Ultra-Lightweight:** Minimal overhead using `Process.TotalProcessorTime` snapshots and an optimized `CpuSampler` with pre-trace GC isolation.
- **Multi-Core Accuracy:** CPU utilization is properly normalized across all logical cores.
- **Eco-Engine:** Calculates estimated Watt-hours (Wh) and Carbon footprint (gCO₂) using a customizable CPU TDP and regional grid carbon intensity metric.
- **Antigravity IDE Ready:** Exports structured JSON (`tracenull.json`) designed specifically for visualization via the Antigravity IDE sidebar extension.

## Usage

```csharp
using TraceNull;

// Track a simple synchronous block
TraceNull.Track(() => 
{
    // Your heavy algorithm here
});

// Track and return a value
var data = TraceNull.Track(() => ProcessData());

// Track Async
var result = await TraceNull.TrackAsync(async () => await FetchFromApiAsync());

// Custom Configuration
TraceNull.Configure(opts =>
{
    opts.CpuTdpWatts = 45; // e.g. Laptop CPU
    opts.CarbonIntensityGramsPerKwh = 233; // e.g. France nuclear grid
    // Or set output path via TRACENULL_OUTPUT_PATH env variable
});
```

## Contributing
TraceNull is open-source under the MIT license. Feel free to open issues and pull requests!
