using System.IO;

namespace SOLIDPrinciples
{
    class Logger : ILogger
    {
        private const string INFO = "INFO";
        private const string DEBUG = "DEBUG";
        private const string ERROR = "ERROR";
        private const string LogFilePath = @"/home/cheirmadurai/Projects/dotnet/dotnet-learning/Log.txt";
        public Logger()
        {
            Console.WriteLine($"Temp path: {Path.GetTempPath()}");
            // Initialize logger, e.g., set up file paths, configure log levels, etc.
        }

        private void Log(string level, string message, Exception? e = null)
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
            Log(INFO, message);
        }

        public void Debug(string message)
        {
            Log(DEBUG, message);
        }

        public void Error(string message, Exception e)
        {
            Log(ERROR, message, e);
        }
    }
}