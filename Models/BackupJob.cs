using System;
using System.Collections.Generic;

namespace SmartBackup.Models
{
    public class BackupJob
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<string> SourcePaths { get; set; }
        public string DestinationPath { get; set; }
        public BackupType Type { get; set; }
        public ScheduleFrequency Frequency { get; set; }
        public TimeSpan ScheduledTime { get; set; }
        public bool IsEnabled { get; set; }
        public bool IsRunning { get; set; }
        public DateTime? LastRunTime { get; set; }
        public DateTime CreatedTime { get; set; }
        public long TotalSizeBytes { get; set; }
        public int FileCount { get; set; }
        public string Status { get; set; }

        public BackupCategories Categories { get; set; }

        public BackupJob()
        {
            Id = Guid.NewGuid().ToString();
            SourcePaths = new List<string>();
            IsEnabled = true;
            CreatedTime = DateTime.Now;
            Status = "Ready";
            Categories = BackupCategories.None;
        }

        public string TotalSizeFormatted
        {
            get
            {
                if (TotalSizeBytes < 1024) return $"{TotalSizeBytes} B";
                if (TotalSizeBytes < 1048576) return $"{TotalSizeBytes / 1024.0:F1} KB";
                if (TotalSizeBytes < 1073741824) return $"{TotalSizeBytes / 1048576.0:F1} MB";
                return $"{TotalSizeBytes / 1073741824.0:F2} GB";
            }
        }
    }

    [Flags]
    public enum BackupCategories
    {
        None = 0,
        Documents = 1,
        Pictures = 2,
        Music = 4,
        Videos = 8,
        Desktop = 16,
        Downloads = 32,
        Drivers = 64,
        Printers = 128,
        WifiProfiles = 256,
        SystemInfo = 512,
        InstalledApps = 1024,
        Fonts = 2048,
        Contacts = 4096,
        Bookmarks = 8192,
        Email = 16384,
        Registry = 32768,
        Favorites = 65536,
        SavedGames = 131072,
        Links = 262144,
        Searches = 524284,
        Screenshots = 524288,
        AppData = 1048576,
        OneDrive = 2097152,
        PublicDesktop = 4194304,
        Templates = 8388608,
        StartMenu = 16777216,
        Startup = 33554432,
    }

    public enum BackupType
    {
        Full,
        Incremental,
        Differential,
        Mirror
    }

    public enum ScheduleFrequency
    {
        Manual,
        Daily,
        Weekly,
        Monthly
    }
}
