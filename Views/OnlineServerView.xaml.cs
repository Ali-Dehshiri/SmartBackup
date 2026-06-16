using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using SmartBackup.Services;

namespace SmartBackup.Views
{
    public partial class OnlineServerView : UserControl
    {
        private SshService _sshService;
        private string _selectedSourceFolder;

        public OnlineServerView()
        {
            InitializeComponent();
            _sshService = new SshService();
            Loaded += OnlineServerView_Loaded;
        }

        private void OnlineServerView_Loaded(object sender, RoutedEventArgs e)
        {
            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(400));
            fadeIn.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            this.BeginAnimation(OpacityProperty, fadeIn);
        }

        private async void Connect_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtHost.Text))
            {
                MessageBox.Show("Please enter server IP/hostname.", "Missing Info", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtUsername.Text))
            {
                MessageBox.Show("Please enter username.", "Missing Info", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtPassword.Password))
            {
                MessageBox.Show("Please enter password.", "Missing Info", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            BtnConnect.Content = "Connecting...";
            BtnConnect.IsEnabled = false;
            TxtConnStatus.Text = "Connecting...";
            StatusBadge.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF7ED"));
            TxtConnStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F59E0B"));

            int port = 22;
            int.TryParse(TxtPort.Text, out port);

            var connected = await _sshService.ConnectAsync(TxtHost.Text, port, TxtUsername.Text, TxtPassword.Password);

            if (connected)
            {
                TxtConnStatus.Text = "Connected";
                StatusBadge.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F0FDF4"));
                TxtConnStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#22C55E"));
                BtnConnect.Content = "Disconnect";
                BtnConnect.IsEnabled = true;
                BtnUpload.IsEnabled = true;

                var info = await _sshService.GetServerInfoAsync();
                TxtServerInfo.Text = info;

                await RefreshServerFilesAsync();
            }
            else
            {
                TxtConnStatus.Text = "Failed";
                StatusBadge.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FEF2F2"));
                TxtConnStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EF4444"));
                BtnConnect.Content = "Connect to Server";
                BtnConnect.IsEnabled = true;
                TxtServerInfo.Text = "Connection failed. Check credentials and server.";
            }
        }

        private void SourceBorder_Click(object sender, MouseButtonEventArgs e)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog
            {
                Description = "Select Backup Folder to Upload",
                ShowNewFolderButton = false
            };

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                _selectedSourceFolder = dialog.SelectedPath;
                TxtSourceFolder.Text = Path.GetFileName(_selectedSourceFolder);
                TxtSourceFolder.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4A1942"));
            }
        }

        private async void Upload_Click(object sender, RoutedEventArgs e)
        {
            if (!_sshService.IsConnected)
            {
                MessageBox.Show("Please connect to server first.", "Not Connected", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(_selectedSourceFolder) || !Directory.Exists(_selectedSourceFolder))
            {
                MessageBox.Show("Please select a valid backup folder.", "No Folder", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtUploadCustomer.Text) || string.IsNullOrWhiteSpace(TxtUploadDevice.Text))
            {
                MessageBox.Show("Please enter customer and device names.", "Missing Info", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            BtnUpload.IsEnabled = false;
            ProgressBorder.Visibility = Visibility.Visible;

            try
            {
                var remotePath = await _sshService.ZipAndUploadAsync(
                    _selectedSourceFolder,
                    TxtUploadCustomer.Text,
                    TxtUploadDevice.Text,
                    msg =>
                    {
                        Dispatcher.Invoke(() =>
                        {
                            TxtProgress.Text = msg;
                            ProgressBar.Width = 300;
                        });
                    });

                ProgressBar.Width = 300;
                TxtProgress.Text = $"Upload complete! Saved to: {remotePath}";

                StatusBadge.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F0FDF4"));
                TxtConnStatus.Text = "Upload OK";
                TxtConnStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#22C55E"));

                await RefreshServerFilesAsync();
            }
            catch (Exception ex)
            {
                TxtProgress.Text = $"Error: {ex.Message}";
                StatusBadge.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FEF2F2"));
                TxtConnStatus.Text = "Upload Failed";
                TxtConnStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EF4444"));
            }

            BtnUpload.IsEnabled = true;
        }

        private async void RefreshServer_Click(object sender, RoutedEventArgs e)
        {
            if (_sshService.IsConnected)
                await RefreshServerFilesAsync();
        }

        private async System.Threading.Tasks.Task RefreshServerFilesAsync()
        {
            ServerFilesPanel.Children.Clear();
            TxtNoFiles.Visibility = Visibility.Collapsed;

            var backupDir = await _sshService.GetBackupDirAsync();
            if (string.IsNullOrEmpty(backupDir))
            {
                ServerFilesPanel.Children.Add(new TextBlock
                {
                    Text = "Cannot access backup directory",
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EF4444")),
                    FontSize = 11
                });
                return;
            }

            var files = await _sshService.ListBackupsAsync(backupDir);

            if (files.Count == 0)
            {
                TxtNoFiles.Visibility = Visibility.Visible;
                return;
            }

            foreach (var file in files)
            {
                var card = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FDF2F8")),
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(10),
                    Margin = new Thickness(0, 0, 0, 6)
                };

                var grid = new Grid();
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(60) });

                var infoStack = new StackPanel();
                infoStack.Children.Add(new TextBlock
                {
                    Text = file.Name,
                    FontSize = 11,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4A1942")),
                    TextTrimming = TextTrimming.CharacterEllipsis
                });
                infoStack.Children.Add(new TextBlock
                {
                    Text = $"{file.SizeFormatted} - {file.ModifiedTime:MMM dd, HH:mm}",
                    FontSize = 10,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#C4B5FD"))
                });
                System.Windows.Controls.Grid.SetColumn(infoStack, 0);

                var sizeText = new TextBlock
                {
                    Text = file.SizeFormatted,
                    FontSize = 10,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4A1942")),
                    VerticalAlignment = VerticalAlignment.Center
                };
                System.Windows.Controls.Grid.SetColumn(sizeText, 1);

                if (!file.IsDirectory)
                {
                    var deleteBtn = new Button
                    {
                        Content = "Delete",
                        FontSize = 9,
                        Padding = new Thickness(6, 3, 6, 3),
                        Foreground = Brushes.White,
                        Cursor = Cursors.Hand,
                        BorderThickness = new Thickness(0),
                        Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EF4444"))
                    };
                    var remotePath = $"{backupDir}/{file.Name}";
                    deleteBtn.Click += async (s, ev) =>
                    {
                        if (MessageBox.Show($"Delete {file.Name}?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                        {
                            await _sshService.DeleteBackupAsync(remotePath);
                            await RefreshServerFilesAsync();
                        }
                    };
                    System.Windows.Controls.Grid.SetColumn(deleteBtn, 2);
                    grid.Children.Add(deleteBtn);
                }

                grid.Children.Add(infoStack);
                grid.Children.Add(sizeText);

                card.Child = grid;
                ServerFilesPanel.Children.Add(card);
            }
        }
    }
}
