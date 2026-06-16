using System;

namespace SmartBackup.Models
{
    public class BackupHistory
    {
        public string Id { get; set; }
        public string JobId { get; set; }
        public string JobName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public BackupStatus Status { get; set; }
        public int FilesCopied { get; set; }
        public int FilesSkipped { get; set; }
        public int FilesFailed { get; set; }
        public long SizeCopiedBytes { get; set; }
        public long TotalSizeBytes { get; set; }
        public string DestinationPath { get; set; }
        public string ErrorMessage { get; set; }
        public BackupType BackupType { get; set; }

        public BackupHistory()
        {
            Id = Guid.NewGuid().ToString();
            StartTime = DateTime.Now;
            Status = BackupStatus.Running;
        }

        public string DurationFormatted
        {
            get
            {
                if (!EndTime.HasValue) return "In Progress";
                var duration = EndTime.Value - StartTime;
                if (duration.TotalHours >= 1) return $"{(int)duration.TotalHours}h {duration.Minutes}m";
                if (duration.TotalMinutes >= 1) return $"{(int)duration.TotalMinutes}m {duration.Seconds}s";
                return $"{(int)duration.TotalSeconds}s";
            }
        }

        public string SizeCopiedFormatted
        {
            get
            {
                if (SizeCopiedBytes < 1024) return $"{SizeCopiedBytes} B";
                if (SizeCopiedBytes < 1048576) return $"{SizeCopiedBytes / 1024.0:F1} KB";
                if (SizeCopiedBytes < 1073741824) return $"{SizeCopiedBytes / 1048576.0:F1} MB";
                return $"{SizeCopiedBytes / 1073741824.0:F2} GB";
            }
        }

        public double ProgressPercentage
        {
            get
            {
                if (TotalSizeBytes == 0) return 0;
                return Math.Min(100, (double)SizeCopiedBytes / TotalSizeBytes * 100);
            }
        }
    }

    public enum BackupStatus
    {
        Running,
        Completed,
        Failed,
        Cancelled,
        Warning
    }
}
