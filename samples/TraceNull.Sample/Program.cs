using TraceNull;

namespace TraceNull.Sample;

public static class Program
{
    public static async Task Main()
    {
        Console.WriteLine("=== TraceNull v1.0.0-Beta Showcase ===\n");

        // 1. Zero-Configuration Synchronous Void Tracking
        Console.WriteLine("1. Tracking synchronous void operation (Zero-Config)...");
        TraceNull.Track(() =>
        {
            // Simulate CPU-bound work
            double sum = 0;
            for (int i = 0; i < 5_000_000; i++)
            {
                sum += Math.Sqrt(i);
            }
        });

        // 2. Tracking with Return Value
        Console.WriteLine("\n2. Tracking function with return value...");
        var result = TraceNull.Track(() =>
        {
            Thread.Sleep(50); // Simulate some I/O or wait
            return "TraceNull Data Processed";
        });
        Console.WriteLine($"   Result Value Captured: '{result.Value}'");

        // 3. Asynchronous Tracking (Func<Task>)
        Console.WriteLine("\n3. Tracking async operation...");
        await TraceNull.TrackAsync(async () =>
        {
            await Task.Delay(100);
        });

        // 4. Custom Configuration and Async Return (Func<Task<T>>)
        Console.WriteLine("\n4. Custom configuration and async return...");
        
        // Configure TraceNull (usually done once at startup)
        TraceNull.Configure(opts =>
        {
            opts.CpuTdpWatts = 45; // Laptop baseline
            opts.CarbonIntensityGramsPerKwh = 233; // E.g., France nuclear grid
            opts.OutputPath = "custom-tracenull-report.json";
        });

        var asyncResult = await TraceNull.TrackAsync(async () =>
        {
            using var httpClient = new HttpClient();
            // We use a dummy delay here to avoid making actual network calls in the sample
            await Task.Delay(200); 
            return 42;
        });
        
        Console.WriteLine($"   Async Result Captured: {asyncResult.Value}");
        Console.WriteLine($"\nShowcase complete! Check the generated JSON files.");
    }
}
