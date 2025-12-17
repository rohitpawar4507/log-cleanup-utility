using LogCleanupUtility_4._5.Models;
using System;
using System.IO;

namespace LogCleanupUtility_4._5.Services
{
    public class LogCleanupService
    {
        private readonly LogCleanupSettings _settings;
        private readonly string _logFile;

        public LogCleanupService(LogCleanupSettings settings, string logFile)
        {
            _settings = settings;
            _logFile = logFile;
        }

        public void Execute()
        {
            var cutoffDate = DateTime.Now.AddDays(-_settings.RetentionDays);
            LogMessage(string.Format("Current Date/Time: {0:yyyy-MM-dd HH:mm:ss}", DateTime.Now));
            LogMessage(string.Format("Retention Days: {0}", _settings.RetentionDays));
            LogMessage(string.Format("Deleting files older than: {0:yyyy-MM-dd HH:mm:ss}", cutoffDate));
            LogMessage(string.Format("Files to KEEP: From {0:yyyy-MM-dd} to Today ({1:yyyy-MM-dd})", cutoffDate, DateTime.Now));

            int totalDeleted = 0;
            int totalFailed = 0;
            int totalKept = 0;

            foreach (var rootDir in _settings.LogDirectories)
            {
                if (!Directory.Exists(rootDir))
                {
                    LogMessage(string.Format("\nWARNING: Directory not found: {0}", rootDir));
                    continue;
                }

                LogMessage(string.Format("\n{0}", new string('=', 70)));
                LogMessage(string.Format("Processing directory: {0}", rootDir));
                LogMessage(string.Format("{0}", new string('=', 70)));

                // Delete logs in root directory
                int deleted, failed, kept;
                DeleteOldLogs(rootDir, cutoffDate, out deleted, out failed, out kept);
                totalDeleted += deleted;
                totalFailed += failed;
                totalKept += kept;

                // Delete logs in subdirectories (logs0, logs1, logs2, etc.)
                try
                {
                    var subDirectories = Directory.GetDirectories(rootDir, "*", SearchOption.AllDirectories);

                    foreach (var subDir in subDirectories)
                    {
                        LogMessage(string.Format("\n  Subdirectory: {0}", Path.GetFileName(subDir)));
                        DeleteOldLogs(subDir, cutoffDate, out deleted, out failed, out kept);
                        totalDeleted += deleted;
                        totalFailed += failed;
                        totalKept += kept;
                    }
                }
                catch (Exception ex)
                {
                    LogMessage(string.Format("ERROR scanning subdirectories: {0}", ex.Message));
                }
            }

            LogMessage(string.Format("\n{0}", new string('=', 70)));
            LogMessage("CLEANUP SUMMARY");
            LogMessage(string.Format("{0}", new string('=', 70)));
            LogMessage(string.Format("Files Deleted: {0}", totalDeleted));
            LogMessage(string.Format("Files Kept (within retention): {0}", totalKept));
            LogMessage(string.Format("Files Failed: {0}", totalFailed));
            LogMessage(string.Format("{0}", new string('=', 70)));
        }

        private void DeleteOldLogs(string folderPath, DateTime cutoffDate, out int deleted, out int failed, out int kept)
        {
            deleted = 0;
            failed = 0;
            kept = 0;

            if (!Directory.Exists(folderPath))
                return;

            foreach (var pattern in _settings.FilePatterns)
            {
                try
                {
                    var files = Directory.GetFiles(folderPath, pattern);

                    if (files.Length == 0)
                        continue;

                    LogMessage(string.Format("\n    Pattern: {0} (Found {1} files)", pattern, files.Length));

                    foreach (var file in files)
                    {
                        try
                        {
                            var fileInfo = new FileInfo(file);
                            var daysOld = (DateTime.Now - fileInfo.LastWriteTime).Days;

                            if (fileInfo.LastWriteTime < cutoffDate)
                            {
                                fileInfo.Delete();
                                LogMessage(string.Format("      DELETED: {0} | Modified: {1:yyyy-MM-dd HH:mm} | Age: {2} days",
                                    Path.GetFileName(file), fileInfo.LastWriteTime, daysOld));
                                deleted++;
                            }
                            else
                            {
                                LogMessage(string.Format("      KEPT: {0} | Modified: {1:yyyy-MM-dd HH:mm} | Age: {2} days",
                                    Path.GetFileName(file), fileInfo.LastWriteTime, daysOld));
                                kept++;
                            }
                        }
                        catch (Exception ex)
                        {
                            LogMessage(string.Format("      FAILED: {0} | Error: {1}", Path.GetFileName(file), ex.Message));
                            failed++;
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogMessage(string.Format("    ERROR processing pattern '{0}' in {1}: {2}", pattern, folderPath, ex.Message));
                }
            }
        }

        private void LogMessage(string message)
        {
            string logEntry = string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1}", DateTime.Now, message);
            Console.WriteLine(logEntry);

            try
            {
                File.AppendAllText(_logFile, logEntry + Environment.NewLine);
            }
            catch
            {
                // Ignore file write errors
            }
        }
    }
}