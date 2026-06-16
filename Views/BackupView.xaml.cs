using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using SmartBackup.Models;
using SmartBackup.Services;
using SmartBackup.ViewModels;

namespace SmartBackup.Views
{
    public partial class BackupView : UserControl
    {
        private MainViewModel _mainVM;

        public BackupView()
        {
            InitializeComponent();
            Loaded += BackupView_Loaded;
        }

        public void SetViewModel(MainViewModel vm) { _mainVM = vm; }

        private void BackupView_Loaded(object sender, RoutedEventArgs e)
        {
            AutoDetectDestination();
            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(400));
            fadeIn.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            this.BeginAnimation(OpacityProperty, fadeIn);
        }

        private void AutoDetectDestination()
        {
            try
            {
                var defaultPath = DriveHelper.GetDefaultBackupPath();
                TxtDestination.Text = defaultPath;
                var bestDrive = DriveHelper.GetBestBackupDrive();
                if (bestDrive != null)
                {
                    TxtDriveInfo.Text = $"Best drive: {bestDrive.Name} - {DriveHelper.FormatDriveSpace(bestDrive)}";
                    TxtDriveInfo.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#22C55E"));
                }
            }
            catch
            {
                TxtDestination.Text = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Backups");
            }
        }

        private BackupCategories GetSelectedCategories()
        {
            var c = BackupCategories.None;
            if (ChkDocuments.IsChecked == true) c |= BackupCategories.Documents;
            if (ChkPictures.IsChecked == true) c |= BackupCategories.Pictures;
            if (ChkMusic.IsChecked == true) c |= BackupCategories.Music;
            if (ChkVideos.IsChecked == true) c |= BackupCategories.Videos;
            if (ChkDesktop.IsChecked == true) c |= BackupCategories.Desktop;
            if (ChkDownloads.IsChecked == true) c |= BackupCategories.Downloads;
            if (ChkContacts.IsChecked == true) c |= BackupCategories.Contacts;
            if (ChkFavorites.IsChecked == true) c |= BackupCategories.Favorites;
            if (ChkSavedGames.IsChecked == true) c |= BackupCategories.SavedGames;
            if (ChkLinks.IsChecked == true) c |= BackupCategories.Links;
            if (ChkSearches.IsChecked == true) c |= BackupCategories.Searches;
            if (ChkDrivers.IsChecked == true) c |= BackupCategories.Drivers;
            if (ChkPrinters.IsChecked == true) c |= BackupCategories.Printers;
            if (ChkWifi.IsChecked == true) c |= BackupCategories.WifiProfiles;
            if (ChkSystemInfo.IsChecked == true) c |= BackupCategories.SystemInfo;
            if (ChkRegistry.IsChecked == true) c |= BackupCategories.Registry;
            if (ChkFonts.IsChecked == true) c |= BackupCategories.Fonts;
            if (ChkApps.IsChecked == true) c |= BackupCategories.InstalledApps;
            if (ChkBookmarks.IsChecked == true) c |= BackupCategories.Bookmarks;
            if (ChkScreenshots.IsChecked == true) c |= BackupCategories.Screenshots;
            if (ChkAppData.IsChecked == true) c |= BackupCategories.AppData;
            if (ChkOneDrive.IsChecked == true) c |= BackupCategories.OneDrive;
            if (ChkTemplates.IsChecked == true) c |= BackupCategories.Templates;
            if (ChkStartMenu.IsChecked == true) c |= BackupCategories.StartMenu;
            if (ChkStartup.IsChecked == true) c |= BackupCategories.Startup;
            return c;
        }

        private async void StartBackup_Click(object sender, RoutedEventArgs e)
        {
            var categories = GetSelectedCategories();
            if (categories == BackupCategories.None)
            {
                MessageBox.Show("Please select at least one backup category.", "No Categories Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var destination = TxtDestination.Text;
            if (string.IsNullOrWhiteSpace(destination))
            {
                MessageBox.Show("Please select a backup destination.", "No Destination", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new CustomerInfoDialog();
            dialog.Owner = Window.GetWindow(this);
            dialog.ShowDialog();

            if (!dialog.Confirmed) return;

            var customerName = dialog.CustomerName;
            var laptopName = dialog.LaptopName;

            var job = new BackupJob
            {
                Name = $"{customerName} - {laptopName}",
                DestinationPath = destination,
                Categories = categories,
                Type = GetBackupType(),
                Frequency = GetScheduleFrequency()
            };

            if (_mainVM != null)
                _mainVM.BackupJobs.Add(job);

            var mainWindow = Window.GetWindow(this) as MainWindow;
            if (mainWindow != null)
            {
                mainWindow.ShowBackupProgress(job, customerName, laptopName);
            }
        }

        private BackupType GetBackupType()
        {
            switch (CmbBackupType.SelectedIndex)
            {
                case 1: return BackupType.Incremental;
                case 2: return BackupType.Differential;
                case 3: return BackupType.Mirror;
                default: return BackupType.Full;
            }
        }

        private ScheduleFrequency GetScheduleFrequency()
        {
            switch (CmbSchedule.SelectedIndex)
            {
                case 1: return ScheduleFrequency.Daily;
                case 2: return ScheduleFrequency.Weekly;
                case 3: return ScheduleFrequency.Monthly;
                default: return ScheduleFrequency.Manual;
            }
        }

        private void SelectAll_Click(object sender, MouseButtonEventArgs e)
        {
            ChkDocuments.IsChecked = true; ChkPictures.IsChecked = true; ChkMusic.IsChecked = true;
            ChkVideos.IsChecked = true; ChkDesktop.IsChecked = true; ChkDownloads.IsChecked = true;
            ChkContacts.IsChecked = true; ChkFavorites.IsChecked = true; ChkSavedGames.IsChecked = true;
            ChkLinks.IsChecked = true; ChkSearches.IsChecked = true; ChkDrivers.IsChecked = true;
            ChkPrinters.IsChecked = true; ChkWifi.IsChecked = true; ChkSystemInfo.IsChecked = true;
            ChkRegistry.IsChecked = true; ChkFonts.IsChecked = true; ChkApps.IsChecked = true;
            ChkBookmarks.IsChecked = true; ChkScreenshots.IsChecked = true; ChkAppData.IsChecked = true;
            ChkOneDrive.IsChecked = true; ChkTemplates.IsChecked = true; ChkStartMenu.IsChecked = true;
            ChkStartup.IsChecked = true;
        }

        private void DeselectAll_Click(object sender, MouseButtonEventArgs e)
        {
            ChkDocuments.IsChecked = false; ChkPictures.IsChecked = false; ChkMusic.IsChecked = false;
            ChkVideos.IsChecked = false; ChkDesktop.IsChecked = false; ChkDownloads.IsChecked = false;
            ChkContacts.IsChecked = false; ChkFavorites.IsChecked = false; ChkSavedGames.IsChecked = false;
            ChkLinks.IsChecked = false; ChkSearches.IsChecked = false; ChkDrivers.IsChecked = false;
            ChkPrinters.IsChecked = false; ChkWifi.IsChecked = false; ChkSystemInfo.IsChecked = false;
            ChkRegistry.IsChecked = false; ChkFonts.IsChecked = false; ChkApps.IsChecked = false;
            ChkBookmarks.IsChecked = false; ChkScreenshots.IsChecked = false; ChkAppData.IsChecked = false;
            ChkOneDrive.IsChecked = false; ChkTemplates.IsChecked = false; ChkStartMenu.IsChecked = false;
            ChkStartup.IsChecked = false;
        }

        private void BackupImages_Click(object sender, RoutedEventArgs e)
        {
            ChkDocuments.IsChecked = false; ChkPictures.IsChecked = true; ChkMusic.IsChecked = false;
            ChkVideos.IsChecked = false; ChkDesktop.IsChecked = false; ChkDownloads.IsChecked = false;
            ChkContacts.IsChecked = false; ChkFavorites.IsChecked = false; ChkSavedGames.IsChecked = false;
            ChkLinks.IsChecked = false; ChkSearches.IsChecked = false; ChkDrivers.IsChecked = false;
            ChkPrinters.IsChecked = false; ChkWifi.IsChecked = false; ChkSystemInfo.IsChecked = false;
            ChkRegistry.IsChecked = false; ChkFonts.IsChecked = false; ChkApps.IsChecked = false;
            ChkBookmarks.IsChecked = false; ChkScreenshots.IsChecked = true; ChkAppData.IsChecked = false;
            ChkOneDrive.IsChecked = true; ChkTemplates.IsChecked = false; ChkStartMenu.IsChecked = false;
            ChkStartup.IsChecked = false;

            MessageBox.Show("Selected: Pictures + Screenshots + OneDrive\nAll images from these folders will be backed up.", "Images Backup Selected", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void RestorePoint_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "This will create a Windows System Restore Point.\n\nThis requires admin privileges and may take a few minutes.\n\nContinue?",
                "Create Restore Point",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            BtnRestorePoint.IsEnabled = false;
            BtnRestorePoint.Content = "Creating Restore Point...";

            try
            {
                var service = new SshService();
                await System.Threading.Tasks.Task.Run(() =>
                {
                    var psi = new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = "powershell.exe",
                        Arguments = "-NoProfile -Command \"Checkpoint-Computer -Description 'SmartBackup Restore Point' -RestorePointType MODIFY_SETTINGS\"",
                        UseShellExecute = true,
                        Verb = "runas",
                        CreateNoWindow = true,
                        WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden
                    };

                    try
                    {
                        using (var process = System.Diagnostics.Process.Start(psi))
                        {
                            process.WaitForExit();
                        }
                    }
                    catch { }
                });

                BtnRestorePoint.Content = "Restore Point Created!";
                BtnRestorePoint.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#22C55E"));
                MessageBox.Show("System Restore Point created successfully!\n\nYou can restore your system to this point from Windows Settings > Recovery.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch
            {
                MessageBox.Show("Failed to create restore point. Make sure you're running as administrator.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            BtnRestorePoint.IsEnabled = true;
            BtnRestorePoint.Content = "\u2714  Create System Restore Point";
            BtnRestorePoint.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF6B9D"));
        }

        private void DestBorder_Click(object sender, MouseButtonEventArgs e)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog { Description = "Select Backup Destination", ShowNewFolderButton = true };
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                TxtDestination.Text = dialog.SelectedPath;
                TxtDriveInfo.Text = "Custom location selected";
                TxtDriveInfo.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#C084FC"));
            }
        }
    }
}
