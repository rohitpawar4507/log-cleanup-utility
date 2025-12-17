using LogCleanupUtility_4._5.Models;
using LogCleanupUtility_4._5.Services;
using System;
using System.IO;

namespace LogCleanupUtility_4._5
{
    class Program
    {
        static void Main(string[] args)
        {
            string logFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cleanup_log.txt");

            try
            {
                LogMessage(logFile, "=== Log Cleanup Utility Started ===");

                // Load settings from app.config
                var settings = LogCleanupSettings.LoadFromConfig();

                // Validate settings
                if (settings == null || settings.LogDirectories == null || settings.LogDirectories.Count == 0)
                {
                    LogMessage(logFile, "ERROR: No log directories configured in app.config");
                    LogMessage(logFile, "Please add LogDirectories in the appSettings section of app.config");
                    return;
                }

                LogMessage(logFile, "Configuration loaded from app.config:");
                LogMessage(logFile, string.Format("  - Retention Days: {0}", settings.RetentionDays));
                LogMessage(logFile, string.Format("  - Schedule Time: {0}", settings.ScheduleTime));
                LogMessage(logFile, string.Format("  - Directories to clean: {0}", settings.LogDirectories.Count));
                LogMessage(logFile, string.Format("  - File Patterns: {0}", settings.FilePatterns.Count));

                // Execute cleanup immediately
                var service = new LogCleanupService(settings, logFile);
                service.Execute();

                LogMessage(logFile, "=== Log Cleanup Completed Successfully ===");
            }
            catch (Exception ex)
            {
                LogMessage(logFile, string.Format("FATAL ERROR: {0}", ex.Message));
                LogMessage(logFile, string.Format("Stack Trace: {0}", ex.StackTrace));
            }
        }

        static void LogMessage(string logFile, string message)
        {
            string logEntry = string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1}", DateTime.Now, message);
            Console.WriteLine(logEntry);

            try
            {
                File.AppendAllText(logFile, logEntry + Environment.NewLine);
            }
            catch
            {
                // Ignore file write errors
            }
        }
    }
}
