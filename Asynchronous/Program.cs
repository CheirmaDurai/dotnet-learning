namespace Asynchronous
{
    class Program
    {
        static async Task Main(string[] args)
        {
            TaskA taskA = new TaskA();
            var task1 = await taskA.WriteToFile("output.txt", "Task 1");
            Console.WriteLine($"Task 1 return value : {task1}");

            // await PerformAsyncOperation();

            var task2 = await taskA.WriteToFile("output.txt", "Task 2");
            Console.WriteLine($"Task 2 return value : {task2}");
            // await PerformAsyncOperation();

            Console.WriteLine(new string('-', 50));
            var task3 = taskA.WriteToFile("output.txt", "Task 3");
            var task4 = taskA.WriteToFile("output.txt", "Task 4");
            Console.WriteLine($"Task 3 return value : {await task3}");
            Console.WriteLine($"Task 4 return value : {await task4}");

            Console.WriteLine(new string('-', 50));
            var task5 = taskA.WriteToFile("output.txt", "Task 5");
            await Task.Delay(4000);
            var task6 = taskA.WriteToFile("output.txt", "Task 6");
            Console.WriteLine($"Task 5 return value : {await task5}");
            Console.WriteLine($"Task 6 return value : {await task6}");

        }

        static async Task PerformAsyncOperation()
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Starting asynchronous operation...");
            await Task.Delay(2000); // Simulate a time-consuming operation
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Asynchronous operation completed.");
        }
    }
}