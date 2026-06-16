using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SmartBackup.Services;

namespace SmartBackup.Views
{
    public partial class SettingsView : UserControl
    {
        private string _settingsFile;

        public SettingsView()
        {
            InitializeComponent();
            _settingsFile = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SmartBackup", "settings.txt");
            Loaded += SettingsView_Loaded;
        }

        private void SettingsView_Loaded(object sender, RoutedEventArgs e)
        {
            LoadSettings();
            LoadDriveInfo();
        }

        private void LoadSettings()
        {
            try
            {
                if (File.Exists(_settingsFile))
                {
                    var lines = File.ReadAllLines(_settingsFile);
                    foreach (var line in lines)
                    {
                        var parts = line.Split('=');
                        if (parts.Length != 2) continue;
                        var key = parts[0].Trim();
                        var value = parts[1].Trim();

                        switch (key)
                        {
                            case "DefaultPath": TxtDefaultPath.Text = value; break;
                            case "Notifications": ChkNotifications.IsChecked = value == "True"; break;
                            case "StartWindows": ChkStartWindows.IsChecked = value == "True"; break;
                            case "MinimizeToTray": ChkTray.IsChecked = value == "True"; break;
                            case "Compression": ChkCompression.IsChecked = value == "True"; break;
                            case "Retention":
                                switch (value)
                                {
                                    case "7": CmbRetention.SelectedIndex = 0; break;
                                    case "14": CmbRetention.SelectedIndex = 1; break;
                                    case "30": CmbRetention.SelectedIndex = 2; break;
                                    case "90": CmbRetention.SelectedIndex = 3; break;
                                    case "Forever": CmbRetention.SelectedIndex = 4; break;
                                }
                                break;
                        }
                    }
                }
                else
                {
                    TxtDefaultPath.Text = DriveHelper.GetDefaultBackupPath();
                }
            }
            catch
            {
                TxtDefaultPath.Text = DriveHelper.GetDefaultBackupPath();
            }
        }

        private void SaveSettings()
        {
            try
            {
                var dir = Path.GetDirectoryName(_settingsFile);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                var retention = "30";
                switch (CmbRetention.SelectedIndex)
                {
                    case 0: retention = "7"; break;
                    case 1: retention = "14"; break;
                    case 2: retention = "30"; break;
                    case 3: retention = "90"; break;
                    case 4: retention = "Forever"; break;
                }

                var lines = new[]
                {
                    $"DefaultPath={TxtDefaultPath.Text}",
                    $"Notifications={ChkNotifications.IsChecked}",
                    $"StartWindows={ChkStartWindows.IsChecked}",
                    $"MinimizeToTray={ChkTray.IsChecked}",
                    $"Compression={ChkCompression.IsChecked}",
                    $"Retention={retention}"
                };

                File.WriteAllLines(_settingsFile, lines);
            }
            catch { }
        }

        private void LoadDriveInfo()
        {
            DrivesPanel.Children.Clear();

            try
            {
                var drives = DriveHelper.GetAllDrives();
                foreach (var drive in drives)
                {
                    var isBackupDrive = drive.Name.Equals(
                        Path.GetPathRoot(DriveHelper.GetDefaultBackupPath()),
                        StringComparison.OrdinalIgnoreCase);

                    var grid = new Grid { Margin = new Thickness(0, 0, 0, 10) };
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) });

                    var infoStack = new StackPanel();
                    var driveLabel = new TextBlock
                    {
                        Text = isBackupDrive ? $"{drive.Name} (Backup Drive)" : drive.Name,
                        FontSize = 13,
                        FontWeight = FontWeights.SemiBold,
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(isBackupDrive ? "#22C55E" : "#4A1942"))
                    };

                    var spaceText = DriveHelper.FormatDriveSpace(drive);
                    var spaceLabel = new TextBlock
                    {
                        Text = spaceText,
                        FontSize = 11,
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#C4B5FD")),
                        Margin = new Thickness(0, 2, 0, 0)
                    };

                    var barBorder = new Border
                    {
                        Height = 6,
                        CornerRadius = new CornerRadius(3),
                        Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F3E8FF")),
                        Margin = new Thickness(0, 6, 0, 0)
                    };

                    var usedPercent = 1.0 - ((double)drive.AvailableFreeSpace / drive.TotalSize);
                    var barFill = new Border
                    {
                        Height = 6,
                        CornerRadius = new CornerRadius(3),
                        HorizontalAlignment = HorizontalAlignment.Left
                    };

                    var fillColor = usedPercent > 0.9 ? "#EF4444" : usedPercent > 0.7 ? "#F59E0B" : "#22C55E";
                    barFill.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(fillColor));

                    barBorder.SizeChanged += (s, e) =>
                    {
                        barFill.Width = barBorder.ActualWidth * usedPercent;
                    };

                    barBorder.Child = barFill;

                    infoStack.Children.Add(driveLabel);
                    infoStack.Children.Add(spaceLabel);
                    infoStack.Children.Add(barBorder);
                    Grid.SetColumn(infoStack, 0);

                    var sizeText = new TextBlock
                    {
                        Text = $"{drive.TotalSize / 1073741824.0:F0} GB",
                        FontSize = 12,
                        FontWeight = FontWeights.SemiBold,
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4A1942")),
                        VerticalAlignment = VerticalAlignment.Center
                    };
                    Grid.SetColumn(sizeText, 1);

                    grid.Children.Add(infoStack);
                    grid.Children.Add(sizeText);

                    DrivesPanel.Children.Add(grid);
                }
            }
            catch (Exception ex)
            {
                DrivesPanel.Children.Add(new TextBlock
                {
                    Text = $"Error loading drives: {ex.Message}",
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EF4444")),
                    FontSize = 11
                });
            }
        }

        private void ChangeDefaultPath_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog
            {
                Description = "Select Default Backup Location",
                ShowNewFolderButton = true
            };
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                TxtDefaultPath.Text = dialog.SelectedPath;
                SaveSettings();
            }
        }

        private void OpenBackupFolder_Click(object sender, RoutedEventArgs e)
        {
            var path = TxtDefaultPath.Text;
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);
            Process.Start("explorer.exe", path);
        }

        private void OpenLogFolder_Click(object sender, RoutedEventArgs e)
        {
            var logDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SmartBackup");
            if (!Directory.Exists(logDir))
                Directory.CreateDirectory(logDir);
            Process.Start("explorer.exe", logDir);
        }

        private void ClearHistory_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "This will clear all backup history records. Backup files will NOT be deleted.\n\nContinue?",
                "Clear History",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var logDir = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "SmartBackup");
                    if (Directory.Exists(logDir))
                        Directory.Delete(logDir, true);
                    MessageBox.Show("History cleared.", "Done", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
