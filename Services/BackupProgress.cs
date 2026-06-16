using System;
using System.Diagnostics;

namespace SmartBackup.Services
{
    public class BackupProgress
    {
        public int TotalFiles { get; set; }
        public int CurrentFileIndex { get; set; }
        public long TotalBytes { get; set; }
        public long CurrentBytes { get; set; }
        public string CurrentFileName { get; set; }
        public string CurrentCategory { get; set; }

        private Stopwatch _stopwatch;
        private DateTime _startTime;

        public BackupProgress()
        {
            _stopwatch = new Stopwatch();
            _startTime = DateTime.Now;
        }

        public void Start()
        {
            _stopwatch.Start();
        }

        public void Stop()
        {
            _stopwatch.Stop();
        }

        public double Percentage
        {
            get
            {
                if (TotalBytes > 0)
                    return Math.Min(100, (double)CurrentBytes / TotalBytes * 100);
                if (TotalFiles > 0)
                    return Math.Min(100, (double)CurrentFileIndex / TotalFiles * 100);
                return 0;
            }
        }

        public string ETA
        {
            get
            {
                if (!_stopwatch.IsRunning || _stopwatch.ElapsedMilliseconds == 0) return "Calculating...";

                var elapsed = _stopwatch.Elapsed;
                var progress = Percentage / 100.0;
                if (progress <= 0) return "Calculating...";

                var remaining = elapsed.TotalSeconds / progress - elapsed.TotalSeconds;
                if (remaining < 0) remaining = 0;

                if (remaining < 60) return $"{(int)remaining}s remaining";
                if (remaining < 3600) return $"{(int)remaining / 60}m {(int)remaining % 60}s remaining";
                return $"{(int)remaining / 3600}h {((int)remaining % 3600) / 60}m remaining";
            }
        }

        public string Elapsed
        {
            get
            {
                var ts = _stopwatch.Elapsed;
                if (ts.TotalHours >= 1) return $"{(int)ts.TotalHours}h {ts.Minutes}m {ts.Seconds}s";
                if (ts.TotalMinutes >= 1) return $"{(int)ts.Minutes}m {ts.Seconds}s";
                return $"{(int)ts.TotalSeconds}s";
            }
        }

        public string SpeedFormatted
        {
            get
            {
                if (!_stopwatch.IsRunning || _stopwatch.ElapsedMilliseconds == 0) return "";
                var speed = CurrentBytes / _stopwatch.Elapsed.TotalSeconds;
                if (speed < 1024) return $"{speed:F0} B/s";
                if (speed < 1048576) return $"{speed / 1024.0:F1} KB/s";
                return $"{speed / 1048576.0:F1} MB/s";
            }
        }

        public string FileProgress => TotalFiles > 0 ? $"{CurrentFileIndex} / {TotalFiles} files" : "";
    }
}
