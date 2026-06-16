using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using SmartBackup.Models;
using SmartBackup.Services;
using SmartBackup.ViewModels;

namespace SmartBackup.Views
{
    public partial class MainWindow : Window
    {
        private MainViewModel _viewModel;
        private string _lastBackupPath;

        public MainWindow()
        {
            InitializeComponent();

            LanguageService.LoadLanguagePreference();
            UpdateLanguageUI();

            _viewModel = new MainViewModel();
            DataContext = _viewModel;

            BackupViewControl.SetViewModel(_viewModel);
            BackupProgressControl.BackupCompleted += OnBackupProgressCompleted;
            HistoryViewControl.LoadHistory();

            _viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(_viewModel.CurrentStatusMessage))
                {
                    Dispatcher.Invoke(() =>
                    {
                        TxtStatusMessage.Text = _viewModel.CurrentStatusMessage ?? "Ready to backup";
                    });
                }
            };

            NavigateTo("dashboard");
            AnimateWindowIn();
        }

        private void AnimateWindowIn()
        {
            this.Opacity = 0;
            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(600));
            fadeIn.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            this.BeginAnimation(OpacityProperty, fadeIn);
        }

        public void ShowBackupProgress(BackupJob job, string customerName, string laptopName)
        {
            _lastBackupPath = job.DestinationPath;

            DashboardViewControl.Visibility = Visibility.Collapsed;
            BackupViewControl.Visibility = Visibility.Collapsed;
            RestoreViewControl.Visibility = Visibility.Collapsed;
            HistoryViewControl.Visibility = Visibility.Collapsed;
            SettingsViewControl.Visibility = Visibility.Collapsed;
            SidebarBorder.Visibility = Visibility.Collapsed;
            HeaderBorder.Visibility = Visibility.Collapsed;

            BackupProgressControl.Visibility = Visibility.Visible;

            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(400));
            fadeIn.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            BackupProgressControl.BeginAnimation(OpacityProperty, fadeIn);

            BackupProgressControl.StartBackup(job, customerName, laptopName);
        }

        private void OnBackupProgressCompleted()
        {
            Dispatcher.Invoke(() =>
            {
                BackupProgressControl.Visibility = Visibility.Collapsed;
                SidebarBorder.Visibility = Visibility.Visible;
                HeaderBorder.Visibility = Visibility.Visible;

                NavigateTo("dashboard");

                var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(400));
                fadeIn.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
                DashboardViewControl.BeginAnimation(OpacityProperty, fadeIn);

                if (!string.IsNullOrEmpty(_lastBackupPath) && System.IO.Directory.Exists(_lastBackupPath))
                {
                    var folders = System.IO.Directory.GetDirectories(_lastBackupPath);
                    if (folders.Length > 0)
                    {
                        var latestFolder = folders[folders.Length - 1];
                        Process.Start("explorer.exe", latestFolder);
                    }
                    else
                    {
                        Process.Start("explorer.exe", _lastBackupPath);
                    }
                }
            });
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
                WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
            else
                DragMove();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
        private void MaximizeButton_Click(object sender, RoutedEventArgs e) => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();

        private void NavigateTo(string view)
        {
            DashboardViewControl.Visibility = Visibility.Collapsed;
            BackupViewControl.Visibility = Visibility.Collapsed;
            BackupProgressControl.Visibility = Visibility.Collapsed;
            OnlineServerControl.Visibility = Visibility.Collapsed;
            RestoreViewControl.Visibility = Visibility.Collapsed;
            HistoryViewControl.Visibility = Visibility.Collapsed;
            SettingsViewControl.Visibility = Visibility.Collapsed;
            AboutViewControl.Visibility = Visibility.Collapsed;
            HelpViewControl.Visibility = Visibility.Collapsed;

            ResetNavStyles();

            var activeNav = NavDashboard;
            string title = LanguageService.T("Dashboard");
            string subtitle = LanguageService.T("Overview of your backups and system health");

            switch (view)
            {
                case "dashboard":
                    DashboardViewControl.Visibility = Visibility.Visible;
                    activeNav = NavDashboard;
                    DashboardViewControl.Refresh();
                    break;
                case "backups":
                    BackupViewControl.Visibility = Visibility.Visible;
                    activeNav = NavBackups;
                    title = LanguageService.T("Backups");
                    subtitle = LanguageService.T("Configure and run your backups");
                    break;
                case "restore":
                    RestoreViewControl.Visibility = Visibility.Visible;
                    activeNav = NavRestore;
                    RestoreViewControl.Refresh();
                    title = LanguageService.T("Restore");
                    subtitle = LanguageService.T("Recover files from your backups");
                    break;
                case "history":
                    HistoryViewControl.Visibility = Visibility.Visible;
                    activeNav = NavHistory;
                    HistoryViewControl.LoadHistory();
                    title = LanguageService.T("History");
                    subtitle = LanguageService.T("View all backup activities");
                    break;
                case "settings":
                    SettingsViewControl.Visibility = Visibility.Visible;
                    activeNav = NavSettings;
                    title = LanguageService.T("Settings");
                    subtitle = LanguageService.T("Configure your preferences");
                    break;
                case "online":
                    OnlineServerControl.Visibility = Visibility.Visible;
                    activeNav = NavOnline;
                    title = LanguageService.T("Online Server");
                    subtitle = LanguageService.T("Backup to remote Linux VPS");
                    break;
                case "about":
                    AboutViewControl.Visibility = Visibility.Visible;
                    activeNav = NavAbout;
                    title = LanguageService.T("About");
                    subtitle = "SmartBackup v1.0.0";
                    break;
                case "help":
                    HelpViewControl.Visibility = Visibility.Visible;
                    activeNav = NavHelp;
                    title = "Help Guide";
                    subtitle = "How to use SmartBackup";
                    break;
            }

            TxtPageTitle.Text = title;
            TxtPageSubtitle.Text = subtitle;

            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(300));
            fadeIn.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            var activeView = DashboardViewControl.Visibility == Visibility.Visible ? (FrameworkElement)DashboardViewControl :
                BackupViewControl.Visibility == Visibility.Visible ? BackupViewControl :
                OnlineServerControl.Visibility == Visibility.Visible ? OnlineServerControl :
                RestoreViewControl.Visibility == Visibility.Visible ? RestoreViewControl :
                HistoryViewControl.Visibility == Visibility.Visible ? HistoryViewControl :
                AboutViewControl.Visibility == Visibility.Visible ? AboutViewControl :
                HelpViewControl.Visibility == Visibility.Visible ? HelpViewControl :
                (FrameworkElement)SettingsViewControl;
            activeView.BeginAnimation(OpacityProperty, fadeIn);

            activeNav.Background = (Brush)FindResource("PrimaryGradient");
            foreach (var child in ((System.Windows.Controls.StackPanel)activeNav.Child).Children)
                if (child is System.Windows.Controls.TextBlock tb && tb.Text != "3")
                    tb.Foreground = Brushes.White;
        }

        private void ResetNavStyles()
        {
            var navItems = new[] { NavDashboard, NavBackups, NavRestore, NavHistory, NavSettings, NavAbout };
            foreach (var nav in navItems)
            {
                nav.Background = Brushes.Transparent;
                foreach (var child in ((System.Windows.Controls.StackPanel)nav.Child).Children)
                    if (child is System.Windows.Controls.TextBlock tb && tb.Text != "3")
                        tb.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#9CA3AF"));
            }

            NavOnline.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF1F2"));
            NavOnline.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF6B9D"));
            foreach (var child in ((System.Windows.Controls.StackPanel)NavOnline.Child).Children)
                if (child is System.Windows.Controls.TextBlock tb)
                    tb.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF6B9D"));

            NavHelp.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F5F3FF"));
            NavHelp.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#C084FC"));
            foreach (var child in ((System.Windows.Controls.StackPanel)NavHelp.Child).Children)
                if (child is System.Windows.Controls.TextBlock tb)
                    tb.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#C084FC"));
        }

        private void NavDashboard_Click(object sender, MouseButtonEventArgs e) => NavigateTo("dashboard");
        private void NavBackups_Click(object sender, MouseButtonEventArgs e) => NavigateTo("backups");
        private void NavRestore_Click(object sender, MouseButtonEventArgs e) => NavigateTo("restore");
        private void NavHistory_Click(object sender, MouseButtonEventArgs e) => NavigateTo("history");
        private void NavSettings_Click(object sender, MouseButtonEventArgs e) => NavigateTo("settings");
        private void NavOnline_Click(object sender, MouseButtonEventArgs e) => NavigateTo("online");
        private void NavAbout_Click(object sender, MouseButtonEventArgs e) => NavigateTo("about");
        private void NavHelp_Click(object sender, MouseButtonEventArgs e) => NavigateTo("help");

        private void BtnNewBackup_Click(object sender, RoutedEventArgs e)
        {
            NavigateTo("backups");
        }

        private void LangToggle_Click(object sender, RoutedEventArgs e)
        {
            LanguageService.ToggleLanguage();
            UpdateLanguageUI();
            NavigateTo("dashboard");
        }

        private void UpdateLanguageUI()
        {
            var isRtl = LanguageService.IsRtl;
            this.FlowDirection = isRtl ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

            TxtLangIcon.Text = LanguageService.CurrentLanguage == Services.AppLanguage.English ? "FA" : "EN";

            TxtPageTitle.Text = LanguageService.T("Dashboard");
            TxtPageSubtitle.Text = LanguageService.T("Overview of your backups and system health");

            UpdateNavText(NavDashboard, "\uE80F", "Dashboard");
            UpdateNavText(NavBackups, "\uE74F", "Backups");
            UpdateNavText(NavRestore, "\uE777", "Restore");
            UpdateNavText(NavHistory, "\uE81C", "History");
            UpdateNavText(NavSettings, "\uE713", "Settings");
            UpdateNavText(NavOnline, "\uE968", "Online Server");
            UpdateNavText(NavAbout, "\uE946", "About");

            TxtStatusMessage.Text = LanguageService.T("Ready to backup");
        }

        private void UpdateNavText(System.Windows.Controls.Border nav, string icon, string textKey)
        {
            if (nav == null) return;
            var sp = nav.Child as System.Windows.Controls.StackPanel;
            if (sp == null || sp.Children.Count < 2) return;

            if (sp.Children[0] is System.Windows.Controls.TextBlock iconTb)
                iconTb.Text = icon;
            if (sp.Children[1] is System.Windows.Controls.TextBlock textTb)
                textTb.Text = LanguageService.T(textKey);
        }
    }
}
