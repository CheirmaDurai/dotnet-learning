using StopWatchApp;

class Program
{
    static void Main(string[] args)
    {
        var stopwatch = new Stopwatch();

        // First use: measure execution time
        Console.WriteLine("Starting stopwatch...");
        stopwatch.Start();
        System.Threading.Thread.Sleep(1000); // Simulate work
        stopwatch.Stop();

        TimeSpan duration1 = stopwatch.GetDuration();
        Console.WriteLine($"Duration (first use): {duration1.TotalMilliseconds:F0} ms");

        // Second use: reuse the same stopwatch instance
        Console.WriteLine("\nStarting stopwatch again...");
        stopwatch.Start();
        System.Threading.Thread.Sleep(500); // Simulate work
        stopwatch.Stop();

        TimeSpan duration2 = stopwatch.GetDuration();
        Console.WriteLine($"Duration (second use): {duration2.TotalMilliseconds:F0} ms");

        // Demonstrate the exception when starting twice
        Console.WriteLine("\nAttempting to start stopwatch twice without stopping...");
        try
        {
            stopwatch.Start();
            stopwatch.Start(); // This should throw an exception
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Exception caught: {ex.Message}");
        }
    }
}

