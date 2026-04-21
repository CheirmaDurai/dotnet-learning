namespace Asynchronous
{
    class Program
    {
        static async Task Main(string[] args)
        {
            TaskA taskA = new TaskA();
            await taskA.WriteToFile("output.txt", "Task 1 completed.");

            await PerformAsyncOperation();

            await taskA.WriteToFile("output.txt", "Task 2 completed.");
            await PerformAsyncOperation();
        }

        static async Task PerformAsyncOperation()
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Starting asynchronous operation...");
            await Task.Delay(2000); // Simulate a time-consuming operation
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Asynchronous operation completed.");
        }
    }
}