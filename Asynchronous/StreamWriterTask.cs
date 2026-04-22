using System.Text;
namespace Asynchronous
{
    class StreamWriterTask
    {
        public async Task<string> WriteToFileAsync(string filePath, string content)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Started: {content}");
            using (StreamWriter writer = new StreamWriter(filePath, true))
            {
                //await Task.Delay(3000);
                await writer.WriteLineAsync($"[{DateTime.Now:HH:mm:ss}] {content}");
            }

            await Task.Delay(3000); // Simulate a time-consuming operation after writing to the file
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Completed: {content}");

            return $"[{DateTime.Now:HH:mm:ss}] success";
        }
    }
}