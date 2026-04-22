namespace Asynchronous
{
    class Program
    {
        static async Task Main(string[] args)
        {
            StreamWriterTask taskA = new StreamWriterTask();
            var task1 = await taskA.WriteToFileAsync("output.txt", "Task 1");
            Console.WriteLine($"Task 1 return : {task1}");

            // await PerformAsyncOperation();

            var task2 = await taskA.WriteToFileAsync("output.txt", "Task 2");
            Console.WriteLine($"Task 2 return : {task2}");
            // await PerformAsyncOperation();

            Console.WriteLine(new string('-', 50));
            var task3 = taskA.WriteToFileAsync("output.txt", "Task 3");
            var task4 = taskA.WriteToFileAsync("output.txt", "Task 4");
            Console.WriteLine($"Task 3 return : {await task3}");
            Console.WriteLine($"Task 4 return : {await task4}");

            Console.WriteLine(new string('-', 50));
            var task5 = taskA.WriteToFileAsync("output.txt", "Task 5");
            await Task.Delay(4000);
            var task6 = taskA.WriteToFileAsync("output.txt", "Task 6");
            Console.WriteLine($"Task 5 return : {await task5}");
            Console.WriteLine($"Task 6 return : {await task6}");

            Console.WriteLine(new string('-', 50));
            Console.WriteLine(new string('-', 50));

            FileStreamTask taskB = new FileStreamTask();
            task1 = await taskB.WriteToFileAsync("output.txt", "\nTask 1");
            Console.WriteLine($"Task 1 return : {task1}");

            // await PerformAsyncOperation();

            task2 = await taskB.WriteToFileAsync("output.txt", "Task 2");
            Console.WriteLine($"Task 2 return : {task2}");
            // await PerformAsyncOperation();

            try
            {
                Console.WriteLine(new string('-', 50));
                task3 = taskB.WriteToFileAsync("output.txt", "Task 3");
                task4 = taskB.WriteToFileAsync("output.txt", "Task 4");
                Console.WriteLine($"Task 3 return : {await task3}");
                Console.WriteLine($"Task 4 return : {await task4}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine(new string('-', 50));
            task5 = taskB.WriteToFileAsync("output.txt", "Task 5");
            await Task.Delay(4000);
            task6 = taskB.WriteToFileAsync("output.txt", "Task 6");
            Console.WriteLine($"Task 5 return : {await task5}");
            Console.WriteLine($"Task 6 return : {await task6}");

        }

        static async Task PerformAsyncOperation()
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Starting asynchronous operation...");
            await Task.Delay(2000); // Simulate a time-consuming operation
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Asynchronous operation completed.");
        }
    }
}