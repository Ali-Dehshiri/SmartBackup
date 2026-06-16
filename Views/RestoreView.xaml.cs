using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using SmartBackup.Models;
using SmartBackup.Services;

namespace SmartBackup.Views
{
    public partial class RestoreView : UserControl
    {
        private BackupService _backupService;
        private string _selectedBackupPath;
        private string _restoreDestination;

        public RestoreView()
        {
            InitializeComponent();
            _backupService = new BackupService();
            Loaded += RestoreView_Loaded;
        }

        private void RestoreView_Loaded(object sender, RoutedEventArgs e)
        {
            Refresh();
        }

        public void Refresh()
        {
            LoadFromDefaultPath();
        }

        private void LoadFromDefaultPath()
        {
            try
            {
                var defaultPath = DriveHelper.GetDefaultBackupPath();
                LoadBackupsFromPath(defaultPath);
            }
            catch { }
        }

        private void LoadBackupsFromPath(string path)
        {
            BackupListPanel.Children.Clear();
            TxtNoBackups.Visibility = Visibility.Collapsed;

            var backups = _backupService.GetAvailableBackups(path);

            if (backups.Count == 0)
            {
                TxtNoBackups.Visibility = Visibility.Visible;
                TxtStatus.Text = "";
                return;
            }

            TxtStatus.Text = $"Found {backups.Count} backup(s) in {path}";

            foreach (var backup in backups)
            {
                var card = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FDF2F8")),
                    CornerRadius = new CornerRadius(12),
                    Padding = new Thickness(14),
                    Margin = new Thickness(0, 0, 0, 8),
                    Cursor = Cursors.Hand
                };

                var grid = new Grid();
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) });

                var iconBorder = new Border
                {
                    Width = 40,
                    Height = 40,
                    CornerRadius = new CornerRadius(20),
                    VerticalAlignment = VerticalAlignment.Center
                };
                iconBorder.Background = new LinearGradientBrush(
                    (Color)ColorConverter.ConvertFromString("#22C55E"),
                    (Color)ColorConverter.ConvertFromString("#16A34A"),
                    0);

                var iconText = new TextBlock
                {
                    Text = "\uE74E",
                    FontFamily = new FontFamily("Segoe MDL2 Assets"),
                    FontSize = 16,
                    Foreground = Brushes.White,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                iconBorder.Child = iconText;
                Grid.SetColumn(iconBorder, 0);

                var infoStack = new StackPanel { Margin = new Thickness(14, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
                var nameText = new TextBlock
                {
                    Text = backup.Name,
                    FontSize = 13,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4A1942"))
                };
                var detailText = new TextBlock
                {
                    Text = $"{backup.FileCount} files - {backup.TotalSizeFormatted} - {backup.CreatedTime:MMM dd, yyyy HH:mm}",
                    FontSize = 11,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#C4B5FD")),
                    Margin = new Thickness(0, 2, 0, 0)
                };
                infoStack.Children.Add(nameText);
                infoStack.Children.Add(detailText);
                Grid.SetColumn(infoStack, 1);

                var selectBtn = new Button
                {
                    Content = "Select",
                    FontSize = 11,
                    Padding = new Thickness(12, 6, 12, 6),
                    Foreground = Brushes.White,
                    VerticalAlignment = VerticalAlignment.Center,
                    Cursor = Cursors.Hand,
                    BorderThickness = new Thickness(0)
                };
                selectBtn.Style = (Style)FindResource("PrimaryButton");
                var backupPath = backup.Path;
                selectBtn.Click += (s, e) => SelectBackup(backupPath, backup.Name);
                Grid.SetColumn(selectBtn, 2);

                grid.Children.Add(iconBorder);
                grid.Children.Add(infoStack);
                grid.Children.Add(selectBtn);

                card.Child = grid;
                BackupListPanel.Children.Add(card);
            }
        }

        private void SelectBackup(string path, string name)
        {
            _selectedBackupPath = path;
            TxtBackupSource.Text = name;
            TxtBackupSource.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4A1942"));

            var logFile = Path.Combine(path, "BackupLog.txt");
            if (File.Exists(logFile))
            {
                var lines = File.ReadAllLines(logFile);
                var lastLines = lines.Skip(Math.Max(0, lines.Length - 8)).ToArray();
                TxtRestoreLog.Text = string.Join(Environment.NewLine, lastLines);
            }

            BackupListPanel.Children.Clear();
            var backup = _backupService.GetAvailableBackups(Path.GetDirectoryName(path)).FirstOrDefault(b => b.Path == path);
            if (backup != null)
            {
                var card = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F0FDF4")),
                    CornerRadius = new CornerRadius(12),
                    Padding = new Thickness(14),
                    Margin = new Thickness(0, 0, 0, 8),
                    BorderThickness = new Thickness(2),
                    BorderBrush = new LinearGradientBrush(
                        (Color)ColorConverter.ConvertFromString("#FF6B9D"),
                        (Color)ColorConverter.ConvertFromString("#C084FC"),
                        0)
                };

                var nameText = new TextBlock
                {
                    Text = "\u2713  " + backup.Name,
                    FontSize = 13,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#22C55E"))
                };
                var detailText = new TextBlock
                {
                    Text = $"{backup.FileCount} files - {backup.TotalSizeFormatted}",
                    FontSize = 11,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4A1942")),
                    Margin = new Thickness(0, 4, 0, 0)
                };

                var sp = new StackPanel();
                sp.Children.Add(nameText);
                sp.Children.Add(detailText);
                card.Child = sp;
                BackupListPanel.Children.Add(card);
            }

            TxtStatus.Text = $"Selected: {name}";
            TxtStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#22C55E"));
        }

        private void BrowseBackup_Click(object sender, MouseButtonEventArgs e)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog
            {
                Description = "Select Backup Folder to Restore From",
                ShowNewFolderButton = false
            };

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                LoadBackupsFromPath(dialog.SelectedPath);
            }
        }

        private void BrowseRestoreDest_Click(object sender, MouseButtonEventArgs e)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog
            {
                Description = "Select Restore Destination",
                ShowNewFolderButton = true
            };

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                _restoreDestination = dialog.SelectedPath;
                TxtRestoreDest.Text = _restoreDestination;
                TxtRestoreDest.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4A1942"));
            }
        }

        private void Restore_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedBackupPath))
            {
                TxtRestoreLog.Text = "[WARNING] Please select a backup first.";
                return;
            }

            if (string.IsNullOrEmpty(_restoreDestination))
            {
                TxtRestoreLog.Text = "[WARNING] Please select a restore destination.";
                return;
            }

            TxtRestoreLog.Text = "Restoring...\n";
            TxtRestoreLog.Text += $"Source: {_selectedBackupPath}\n";
            TxtRestoreLog.Text += $"Destination: {_restoreDestination}\n";
            TxtRestoreLog.Text += "─────────────────────────\n";

            try
            {
                var result = _backupService.RestoreBackup(_selectedBackupPath, _restoreDestination);

                TxtRestoreLog.Text += $"Status: {(result.Success ? "Completed" : "Failed")}\n";
                TxtRestoreLog.Text += $"Files restored: {result.RestoredFiles}\n";
                TxtRestoreLog.Text += $"Files failed: {result.FailedFiles}\n";

                if (result.Success)
                    TxtRestoreLog.Text += $"\nRestored to: {result.RestorePath}";
                else
                    TxtRestoreLog.Text += $"\nError: {result.ErrorMessage}";
            }
            catch (Exception ex)
            {
                TxtRestoreLog.Text += $"[ERROR] {ex.Message}";
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(_selectedBackupPath) && Directory.Exists(_selectedBackupPath))
                LoadBackupsFromPath(Path.GetDirectoryName(_selectedBackupPath));
            else
                LoadFromDefaultPath();
        }
    }
}
