using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows.Input;
using SmartBackup.Models;
using SmartBackup.Services;

namespace SmartBackup.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private BackupService _backupService;
        private SchedulerService _scheduler;

        private BaseViewModel _currentView;
        private string _currentViewName;
        private string _currentStatusMessage;
        private bool _isBackupRunning;
        private double _backupProgress;
        private string _currentFileName;

        public ObservableCollection<BackupJob> BackupJobs { get; set; }
        public ObservableCollection<BackupHistory> BackupHistory { get; set; }
        public AppSettings Settings { get; set; }

        public DashboardViewModel DashboardVM { get; set; }
        public ICommand NavigateCommand { get; set; }
        public ICommand CreateBackupCommand { get; set; }
        public ICommand CancelBackupCommand { get; set; }

        public BaseViewModel CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public string CurrentViewName
        {
            get => _currentViewName;
            set => SetProperty(ref _currentViewName, value);
        }

        public string CurrentStatusMessage
        {
            get => _currentStatusMessage;
            set => SetProperty(ref _currentStatusMessage, value);
        }

        public bool IsBackupRunning
        {
            get => _isBackupRunning;
            set => SetProperty(ref _isBackupRunning, value);
        }

        public double BackupProgress
        {
            get => _backupProgress;
            set => SetProperty(ref _backupProgress, value);
        }

        public string CurrentFileName
        {
            get => _currentFileName;
            set => SetProperty(ref _currentFileName, value);
        }

        public MainViewModel()
        {
            _backupService = new BackupService();
            _scheduler = new SchedulerService(_backupService);

            BackupJobs = new ObservableCollection<BackupJob>();
            BackupHistory = new ObservableCollection<BackupHistory>();
            Settings = LoadSettings();

            DashboardVM = new DashboardViewModel(this);

            NavigateCommand = new RelayCommand<string>(Navigate);
            CreateBackupCommand = new RelayCommand<object>(async _ => await RunBackup(null));
            CancelBackupCommand = new RelayCommand<object>(_ => _backupService.CancelBackup());

            _backupService.ProgressChanged += OnBackupProgress;
            _backupService.BackupCompleted += OnBackupCompleted;
            _scheduler.BackupTriggered += OnSchedulerTriggered;

            LoadSampleData();
            Navigate("dashboard");
        }

        private void Navigate(string viewName)
        {
            CurrentViewName = viewName;
            switch (viewName)
            {
                case "dashboard":
                    DashboardVM.Refresh();
                    CurrentView = DashboardVM;
                    break;
            }
        }

        public async System.Threading.Tasks.Task RunBackup(BackupJob job)
        {
            if (job == null && BackupJobs.Any())
                job = BackupJobs.First();

            if (job == null) return;

            IsBackupRunning = true;
            BackupProgress = 0;
            CurrentStatusMessage = $"Backing up: {job.Name}";

            var history = await _backupService.StartBackupAsync(job);

            if (history != null)
            {
                BackupHistory.Insert(0, history);
                CurrentStatusMessage = $"Backup completed: {history.Status}";
            }

            IsBackupRunning = false;
            DashboardVM.Refresh();
        }

        private void OnBackupProgress(BackupProgress progress)
        {
            CurrentFileName = progress.CurrentFileName;
            BackupProgress = progress.Percentage;
        }

        private void OnBackupCompleted(BackupHistory history)
        {
            IsBackupRunning = false;
            CurrentStatusMessage = $"Backup completed: {history.Status}";
        }

        private async void OnSchedulerTriggered(BackupJob job)
        {
            await RunBackup(job);
        }

        private void LoadSampleData()
        {
            BackupJobs.Add(new BackupJob
            {
                Name = "Documents Backup",
                SourcePaths = new List<string> { Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) },
                DestinationPath = @"E:\Backups\Documents",
                Type = BackupType.Incremental,
                Frequency = ScheduleFrequency.Daily,
                ScheduledTime = new TimeSpan(22, 0, 0),
                FileCount = 1247,
                TotalSizeBytes = 2147483648,
                LastRunTime = DateTime.Now.AddHours(-6)
            });

            BackupJobs.Add(new BackupJob
            {
                Name = "Photos Collection",
                SourcePaths = new List<string> { Environment.GetFolderPath(Environment.SpecialFolder.MyPictures) },
                DestinationPath = @"E:\Backups\Photos",
                Type = BackupType.Full,
                Frequency = ScheduleFrequency.Weekly,
                ScheduledTime = new TimeSpan(2, 0, 0),
                FileCount = 8543,
                TotalSizeBytes = 15032385536,
                LastRunTime = DateTime.Now.AddDays(-3)
            });

            BackupJobs.Add(new BackupJob
            {
                Name = "Project Files",
                SourcePaths = new List<string> { @"E:\codes" },
                DestinationPath = @"E:\Backups\Projects",
                Type = BackupType.Mirror,
                Frequency = ScheduleFrequency.Daily,
                ScheduledTime = new TimeSpan(18, 0, 0),
                FileCount = 342,
                TotalSizeBytes = 536870912,
                LastRunTime = DateTime.Now.AddHours(-2)
            });

            BackupHistory.Add(new BackupHistory
            {
                JobId = BackupJobs[0].Id,
                JobName = "Documents Backup",
                StartTime = DateTime.Now.AddHours(-6),
                EndTime = DateTime.Now.AddHours(-5).AddMinutes(-42),
                Status = BackupStatus.Completed,
                FilesCopied = 23,
                SizeCopiedBytes = 157286400,
                BackupType = BackupType.Incremental,
                DestinationPath = @"E:\Backups\Documents"
            });

            BackupHistory.Add(new BackupHistory
            {
                JobId = BackupJobs[2].Id,
                JobName = "Project Files",
                StartTime = DateTime.Now.AddHours(-2),
                EndTime = DateTime.Now.AddHours(-1).AddMinutes(-52),
                Status = BackupStatus.Completed,
                FilesCopied = 156,
                SizeCopiedBytes = 89128960,
                BackupType = BackupType.Mirror,
                DestinationPath = @"E:\Backups\Projects"
            });

            BackupHistory.Add(new BackupHistory
            {
                JobId = BackupJobs[1].Id,
                JobName = "Photos Collection",
                StartTime = DateTime.Now.AddDays(-3),
                EndTime = DateTime.Now.AddDays(-3).AddHours(2).AddMinutes(15),
                Status = BackupStatus.Completed,
                FilesCopied = 8543,
                SizeCopiedBytes = 15032385536,
                BackupType = BackupType.Full,
                DestinationPath = @"E:\Backups\Photos"
            });

            _scheduler.UpdateJobs(BackupJobs.ToList());
        }

        private AppSettings LoadSettings()
        {
            return new AppSettings();
        }
    }

    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _execute;
        private readonly Func<T, bool> _canExecute;

        public RelayCommand(Action<T> execute, Func<T, bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter) => _canExecute == null || _canExecute((T)parameter);
        public void Execute(object parameter) => _execute((T)parameter);
    }

    public static class CommandManager
    {
        public static event EventHandler RequerySuggested;
        public static void RaiseRequerySuggested() => RequerySuggested?.Invoke(null, EventArgs.Empty);
    }
}
