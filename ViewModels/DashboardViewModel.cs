using System;
using System.Linq;

namespace SmartBackup.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        private MainViewModel _mainVM;

        private string _totalBackupSize;
        private string _totalBackups;
        private string _lastBackupTime;
        private string _nextScheduledBackup;
        private int _totalFilesBackedUp;
        private int _activeJobs;
        private int _completedToday;

        public string TotalBackupSize
        {
            get => _totalBackupSize;
            set => SetProperty(ref _totalBackupSize, value);
        }

        public string TotalBackups
        {
            get => _totalBackups;
            set => SetProperty(ref _totalBackups, value);
        }

        public string LastBackupTime
        {
            get => _lastBackupTime;
            set => SetProperty(ref _lastBackupTime, value);
        }

        public string NextScheduledBackup
        {
            get => _nextScheduledBackup;
            set => SetProperty(ref _nextScheduledBackup, value);
        }

        public int TotalFilesBackedUp
        {
            get => _totalFilesBackedUp;
            set => SetProperty(ref _totalFilesBackedUp, value);
        }

        public int ActiveJobs
        {
            get => _activeJobs;
            set => SetProperty(ref _activeJobs, value);
        }

        public int CompletedToday
        {
            get => _completedToday;
            set => SetProperty(ref _completedToday, value);
        }

        public MainViewModel MainVM => _mainVM;

        public DashboardViewModel(MainViewModel mainVM)
        {
            _mainVM = mainVM;
        }

        public void Refresh()
        {
            var jobs = _mainVM.BackupJobs;
            var history = _mainVM.BackupHistory;

            TotalBackups = history.Count.ToString();
            ActiveJobs = jobs.Count(j => j.IsEnabled);
            TotalFilesBackedUp = jobs.Sum(j => j.FileCount);

            var totalBytes = jobs.Sum(j => j.TotalSizeBytes);
            if (totalBytes < 1073741824)
                TotalBackupSize = $"{totalBytes / 1048576.0:F1} MB";
            else
                TotalBackupSize = $"{totalBytes / 1073741824.0:F2} GB";

            var lastBackup = history.OrderByDescending(h => h.EndTime).FirstOrDefault();
            LastBackupTime = lastBackup?.EndTime?.ToString("MMM dd, yyyy HH:mm") ?? "Never";

            var nextJob = jobs.Where(j => j.IsEnabled)
                .OrderBy(j => j.ScheduledTime)
                .FirstOrDefault();
            NextScheduledBackup = nextJob != null
                ? $"Today at {nextJob.ScheduledTime.ToString(@"hh\:mm")}"
                : "No scheduled backups";

            CompletedToday = history.Count(h =>
                h.EndTime.HasValue &&
                h.EndTime.Value.Date == DateTime.Now.Date &&
                h.Status == Models.BackupStatus.Completed);
        }
    }
}
