using System;
using System.IO;

namespace HMS.Desktop.Utils
{
    /// <summary>
    /// Centralized file logger for desktop runtime exceptions and activity events.
    /// </summary>
    public static class Logger
    {
        private static readonly string LogsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");

        /// <summary>
        /// Writes a timestamped message to today's daily log file.
        /// </summary>
        public static void Log(string message)
        {
            try
            {
                if (!Directory.Exists(LogsFolder))
                {
                    Directory.CreateDirectory(LogsFolder);
                }

                string fileName = Path.Combine(LogsFolder, $"log_{DateTime.Now:yyyy-MM-dd}.txt");
                using (StreamWriter sw = new StreamWriter(fileName, true))
                {
                    sw.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}");
                }
            }
            catch
            {
                // Logging must never crash the desktop UI.
            }
        }

        /// <summary>
        /// Logs an exception message and stack trace with context.
        /// </summary>
        public static void LogException(string context, Exception ex)
        {
            if (ex == null)
            {
                Log(context);
                return;
            }

            Log($"ERROR [{context}] {ex.Message}{Environment.NewLine}{ex.StackTrace}");
        }
    }
}
