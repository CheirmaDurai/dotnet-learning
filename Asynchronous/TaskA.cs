namespace Asynchronous
{
    class TaskA
    {
        public async Task<string> WriteToFile(string filePath, string content)
        {
            using (StreamWriter writer = new StreamWriter(filePath, true))
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Writing to file: {content}");
                await Task.Delay(3000);
                await writer.WriteLineAsync($"[{DateTime.Now:HH:mm:ss}] {content}");
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Completed writing to file: {content}");
            }

            return $"[{DateTime.Now:HH:mm:ss}] success";
        }
    }
}