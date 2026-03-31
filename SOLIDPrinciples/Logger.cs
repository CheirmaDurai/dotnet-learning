using System.IO;

namespace SOLIDPrinciples
{
    class Logger : ILogger
    {
        public enum LogLevel
        {
            INFO,
            DEBUG,
            ERROR
        }
        private const string LogFilePath = @"/home/cheirmadurai/Projects/dotnet/dotnet-learning/Log.txt";
        public Logger()
        {
            Console.WriteLine($"Temp path: {Path.GetTempPath()}");
            // Initialize logger, e.g., set up file paths, configure log levels, etc.
        }

        private void Log(LogLevel level, string message, Exception? e = null)
        {
            using (StreamWriter sw = new StreamWriter(LogFilePath, true))
            {
                sw.WriteLine($"[{DateTime.Now}] [{level}] {message}");

                if (e != null)
                    sw.WriteLine(e.ToString());
            }
        }

        public void Info(string message)
        {
            Log(LogLevel.INFO, message);
        }

        public void Debug(string message)
        {
            Log(LogLevel.DEBUG, message);
        }

        public void Error(string message, Exception e)
        {
            Log(LogLevel.ERROR, message, e);
        }
    }
}