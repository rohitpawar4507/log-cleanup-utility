using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace LogCleanupUtility_4._5.Models
{
    public class LogCleanupSettings
    {
        public int RetentionDays { get; set; }
        public string ScheduleTime { get; set; }
        public List<string> LogDirectories { get; set; }
        public List<string> FilePatterns { get; set; }

        public LogCleanupSettings()
        {
            RetentionDays = 4;
            ScheduleTime = "11:00";
            LogDirectories = new List<string>();
            FilePatterns = new List<string>();
        }

        public static LogCleanupSettings LoadFromConfig()
        {
            try
            {
                var settings = new LogCleanupSettings();

                // Read RetentionDays
                string retentionDaysStr = ConfigurationManager.AppSettings["RetentionDays"];
                if (!string.IsNullOrEmpty(retentionDaysStr))
                {
                    settings.RetentionDays = int.Parse(retentionDaysStr);
                }

                // Read ScheduleTime
                settings.ScheduleTime = ConfigurationManager.AppSettings["ScheduleTime"];
                if (string.IsNullOrEmpty(settings.ScheduleTime))
                {
                    settings.ScheduleTime = "11:00";
                }

                // Read LogDirectories (semicolon-separated)
                string directoriesString = ConfigurationManager.AppSettings["LogDirectories"];
                if (!string.IsNullOrEmpty(directoriesString))
                {
                    settings.LogDirectories = directoriesString
                        .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(d => d.Trim())
                        .ToList();
                }

                // Read FilePatterns (semicolon-separated)
                string patternsString = ConfigurationManager.AppSettings["FilePatterns"];
                if (!string.IsNullOrEmpty(patternsString))
                {
                    settings.FilePatterns = patternsString
                        .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(p => p.Trim())
                        .ToList();
                }
                else
                {
                    // Default patterns
                    settings.FilePatterns.Add("*.log");
                    settings.FilePatterns.Add("*.log.*");
                }

                return settings;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to load configuration from app.config: " + ex.Message);
            }
        }
    }
}