using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using SmartBackup.Models;
using SmartBackup.Services;

namespace SmartBackup.Views
{
    public partial class BackupProgressView : UserControl
    {
        private BackupService _backupService;
        private HistoryService _historyService;
        private string _destinationPath;
        private string _currentBackupFolder;
        private string _customerName;
        private string _laptopName;

        public event Action BackupCompleted;

        public BackupProgressView()
        {
            InitializeComponent();
            _backupService = new BackupService();
            _historyService = new HistoryService();
            _backupService.ProgressChanged += OnProgressChanged;
            _backupService.BackupCompleted += OnBackupCompleted;
        }

        public async void StartBackup(BackupJob job, string customerName, string laptopName)
        {
            _customerName = customerName;
            _laptopName = laptopName;

            StartSpinner();

            CompletedPanel.Visibility = Visibility.Collapsed;
            BtnCancel.Visibility = Visibility.Visible;
            BtnCancel.IsEnabled = true;
            StatusBadge.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF7ED"));
            TxtStatus.Text = "Scanning...";
            TxtStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F59E0B"));
            TxtLog.Text = "";
            ProgressBar.Width = 0;
            TxtPercentage.Text = "0%";
            TxtCategory.Text = "Preparing backup...";
            TxtCurrentFile.Text = $"Customer: {customerName} | Device: {laptopName}";
            TxtFileCount.Text = "";
            TxtSpeed.Text = "";
            TxtEta.Text = "Preparing";
            TxtElapsed.Text = "Elapsed: 0s";

            _destinationPath = job.DestinationPath;

            var customerFolder = Sanitize(customerName);
            var laptopFolder = Sanitize(laptopName);
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var backupFolderName = $"{customerFolder}_{laptopFolder}_{timestamp}";

            job.Name = $"{customerName} - {laptopName}";
            _currentBackupFolder = Path.Combine(job.DestinationPath, backupFolderName);

            var diskCheck = await BackupVerifier.CheckDiskSpaceAsync(job.DestinationPath, job.TotalSizeBytes);
            if (!diskCheck.HasEnoughSpace)
            {
                TxtStatus.Text = "No Space";
                TxtStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EF4444"));
                TxtCategory.Text = "Not enough disk space!";
                TxtCurrentFile.Text = $"Need: {diskCheck.RequiredFormatted}  |  Free: {diskCheck.FreeFormatted} on {diskCheck.DriveName}";
                TxtLog.Text += $"[ERROR] Not enough disk space. Need {diskCheck.RequiredFormatted}, have {diskCheck.FreeFormatted}";
                return;
            }

            TxtLog.Text += $"Disk check: {diskCheck.FreeFormatted} available on {diskCheck.DriveName}\n\n";

            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(400));
            fadeIn.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            this.BeginAnimation(OpacityProperty, fadeIn);

            await Task.Yield();

            TxtStatus.Text = "Running";
            TxtCategory.Text = "Starting backup...";
            TxtCurrentFile.Text = "";

            var history = await _backupService.StartBackupAsync(job);
        }

        private void OnProgressChanged(BackupProgress progress)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                var pct = progress.Percentage;
                var maxWidth = 460;
                ProgressBar.Width = Math.Max(0, maxWidth * (pct / 100));

                TxtPercentage.Text = $"{pct:F1}%";
                TxtCategory.Text = progress.CurrentCategory ?? "";
                TxtCurrentFile.Text = progress.CurrentFileName ?? "";
                TxtFileCount.Text = progress.FileProgress;
                TxtSpeed.Text = progress.SpeedFormatted;
                TxtEta.Text = progress.ETA;
                TxtElapsed.Text = $"Elapsed: {progress.Elapsed}";

                if (!string.IsNullOrEmpty(progress.CurrentFileName) && progress.CurrentFileIndex > 0)
                {
                    var logLine = $"[{progress.CurrentCategory}] {progress.CurrentFileName}";
                    if (TxtLog.Text.Length < 4000)
                        TxtLog.Text += logLine + Environment.NewLine;
                }
            }));
        }

        private async void OnBackupCompleted(BackupHistory history)
        {
            StopSpinner();
            ProgressBar.Width = 460;
            TxtPercentage.Text = "100%";
            TxtCategory.Text = "Verifying backup...";
            TxtCurrentFile.Text = "Checking integrity...";
            TxtEta.Text = "Verifying";
            TxtSpeed.Text = "";

            var verifyResult = await BackupVerifier.VerifyBackupAsync(_currentBackupFolder, null);

            Dispatcher.BeginInvoke(new Action(() =>
            {
                ProgressBar.Width = 460;
                TxtPercentage.Text = "100%";

                if (verifyResult.Success)
                {
                    TxtCategory.Text = "Complete & Verified!";
                    TxtLog.Text += $"\n[VERIFY] Passed - {verifyResult.VerifiedFiles}/{verifyResult.TotalFiles} files OK\n";
                }
                else
                {
                    TxtCategory.Text = "Complete (warnings)";
                    TxtLog.Text += $"\n[VERIFY] {verifyResult.Errors.Count} errors, {verifyResult.Warnings.Count} warnings\n";
                }

                TxtCurrentFile.Text = $"{_customerName} - {_laptopName}";
                TxtEta.Text = "Done!";

                StatusBadge.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F0FDF4"));
                TxtStatus.Text = history.Status.ToString();
                TxtStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#22C55E"));

                BtnCancel.Visibility = Visibility.Collapsed;
                CompletedPanel.Visibility = Visibility.Visible;

                TxtSummary.Text = $"Customer: {_customerName}  |  Device: {_laptopName}  |  Files: {history.FilesCopied}  |  Size: {history.SizeCopiedFormatted}  |  Duration: {history.DurationFormatted}  |  Verified: {(verifyResult.Success ? "Yes" : "Warnings")}";

                var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(500));
                fadeIn.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
                CompletedPanel.BeginAnimation(OpacityProperty, fadeIn);

                var bounce = new DoubleAnimation(1, 1.08, TimeSpan.FromMilliseconds(300));
                bounce.AutoReverse = true;
                bounce.EasingFunction = new BounceEase { EasingMode = EasingMode.EaseOut };
                ProgressBar.RenderTransform = new ScaleTransform(1, 1, 0, 0);
                ProgressBar.RenderTransform.BeginAnimation(ScaleTransform.ScaleXProperty, bounce);
            }));

            try
            {
                var record = new BackupRecord
                {
                    Id = Guid.NewGuid().ToString(),
                    CustomerName = _customerName,
                    LaptopName = _laptopName,
                    JobName = history.JobName,
                    BackupPath = _currentBackupFolder,
                    BackupDate = DateTime.Now,
                    Status = history.Status.ToString(),
                    FilesCopied = history.FilesCopied,
                    SizeFormatted = history.SizeCopiedFormatted,
                    Duration = history.DurationFormatted,
                    Categories = history.BackupType.ToString(),
                    BackupType = history.BackupType.ToString()
                };
                _historyService.Save(record);
            }
            catch { }
        }

        private void CancelBackup_Click(object sender, RoutedEventArgs e)
        {
            StopSpinner();
            BtnCancel.IsEnabled = false;
            BtnCancel.Content = "Cancelling...";
            TxtLog.Text += "\n[INFO] Cancelling backup...\n";
            StatusBadge.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF7ED"));
            TxtStatus.Text = "Cancelling";
            TxtStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F59E0B"));
            _backupService.CancelBackup();
        }

        private void OpenBackupFolder_Click(object sender, RoutedEventArgs e)
        {
            var path = _currentBackupFolder;
            if (!string.IsNullOrEmpty(path) && Directory.Exists(path))
                Process.Start("explorer.exe", path);
            else if (!string.IsNullOrEmpty(_destinationPath) && Directory.Exists(_destinationPath))
                Process.Start("explorer.exe", _destinationPath);
        }

        private void BackToDashboard_Click(object sender, RoutedEventArgs e)
        {
            BackupCompleted?.Invoke();
        }

        private System.Windows.Threading.DispatcherTimer _spinnerTimer;

        private void StartSpinner()
        {
            if (_spinnerTimer == null)
            {
                _spinnerTimer = new System.Windows.Threading.DispatcherTimer();
                _spinnerTimer.Interval = TimeSpan.FromMilliseconds(16);
                _spinnerTimer.Tick += (s, e) =>
                {
                    SpinnerRotate.Angle += 3;
                };
            }
            _spinnerTimer.Start();
            SpinnerRing.Visibility = Visibility.Visible;
        }

        private void StopSpinner()
        {
            _spinnerTimer?.Stop();
            SpinnerRing.Visibility = Visibility.Collapsed;
        }

        private string Sanitize(string name)
        {
            if (string.IsNullOrEmpty(name)) return "Unknown";
            var invalid = Path.GetInvalidFileNameChars();
            var result = "";
            foreach (var c in name)
            {
                if (!invalid.Contains(c) && c != ' ')
                    result += c;
                else if (c == ' ')
                    result += "_";
            }
            return string.IsNullOrWhiteSpace(result) ? "Unknown" : result;
        }
    }
}
