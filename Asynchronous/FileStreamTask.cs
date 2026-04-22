using System.Text;
namespace Asynchronous
{
    class FileStreamTask
    {

        public async Task<string> WriteToFileAsync(string filePath, string content)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Started: {content}");
            byte[] data = Encoding.UTF8.GetBytes(content + Environment.NewLine);
            using (var fileStream = new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.None, 4096, useAsync: true))
            {
                await Task.Delay(3000);
                await fileStream.WriteAsync(data, 0, data.Length);
            }

            await Task.Delay(3000); // Simulate a time-consuming operation after writing to the file
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Completed: {content}");

            return $"[{DateTime.Now:HH:mm:ss}] success";
        }
    }
}