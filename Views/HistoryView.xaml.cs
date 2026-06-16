using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SmartBackup.Services;

namespace SmartBackup.Views
{
    public partial class HistoryView : UserControl
    {
        private HistoryService _historyService;

        public HistoryView()
        {
            InitializeComponent();
            _historyService = new HistoryService();
            Loaded += HistoryView_Loaded;
        }

        private void HistoryView_Loaded(object sender, RoutedEventArgs e)
        {
            LoadHistory();
        }

        public void LoadHistory()
        {
            HistoryList.Children.Clear();
            TxtNoHistory.Visibility = Visibility.Collapsed;

            var records = _historyService.GetAll();

            if (records.Count == 0)
            {
                TxtNoHistory.Visibility = Visibility.Visible;
                return;
            }

            foreach (var record in records)
            {
                var bgColor = HistoryList.Children.Count % 2 == 0 ? "#FDF2F8" : "#F5F3FF";
                var card = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(bgColor)),
                    CornerRadius = new CornerRadius(10),
                    Padding = new Thickness(14),
                    Margin = new Thickness(0, 0, 0, 4)
                };

                var grid = new Grid();
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new System.Windows.GridLength(1, System.Windows.GridUnitType.Star) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new System.Windows.GridLength(80) });
                grid.ColumnDefinitions.Add(new System.Windows.Controls.ColumnDefinition { Width = new System.Windows.GridLength(70) });
                grid.ColumnDefinitions.Add(new System.Windows.Controls.ColumnDefinition { Width = new System.Windows.GridLength(80) });
                grid.ColumnDefinitions.Add(new System.Windows.Controls.ColumnDefinition { Width = new System.Windows.GridLength(90) });

                var nameStack = new StackPanel();
                nameStack.Children.Add(new TextBlock
                {
                    Text = record.DisplayName,
                    FontSize = 13,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4A1942"))
                });
                nameStack.Children.Add(new TextBlock
                {
                    Text = record.BackupDate.ToString("MMM dd, yyyy HH:mm"),
                    FontSize = 10,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#C4B5FD"))
                });
                System.Windows.Controls.Grid.SetColumn(nameStack, 0);

                var typeBorder = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F5F3FF")),
                    CornerRadius = new CornerRadius(6),
                    Padding = new Thickness(6, 3, 6, 3),
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Center
                };
                typeBorder.Child = new TextBlock
                {
                    Text = record.BackupType,
                    FontSize = 10,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#C084FC"))
                };
                System.Windows.Controls.Grid.SetColumn(typeBorder, 1);

                var filesText = new TextBlock
                {
                    Text = record.FilesCopied.ToString(),
                    FontSize = 11,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4A1942")),
                    VerticalAlignment = VerticalAlignment.Center
                };
                System.Windows.Controls.Grid.SetColumn(filesText, 2);

                var sizeText = new TextBlock
                {
                    Text = record.SizeFormatted,
                    FontSize = 11,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4A1942")),
                    VerticalAlignment = VerticalAlignment.Center
                };
                System.Windows.Controls.Grid.SetColumn(sizeText, 3);

                var statusColor = record.Status == "Completed" ? "#22C55E" : record.Status == "Failed" ? "#EF4444" : "#F59E0B";
                var statusBg = record.Status == "Completed" ? "#F0FDF4" : record.Status == "Failed" ? "#FEF2F2" : "#FFF7ED";
                var statusBorder = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(statusBg)),
                    CornerRadius = new CornerRadius(6),
                    Padding = new Thickness(8, 4, 8, 4),
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Center
                };
                statusBorder.Child = new TextBlock
                {
                    Text = record.Status,
                    FontSize = 10,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(statusColor))
                };
                System.Windows.Controls.Grid.SetColumn(statusBorder, 4);

                grid.Children.Add(nameStack);
                grid.Children.Add(typeBorder);
                grid.Children.Add(filesText);
                grid.Children.Add(sizeText);
                grid.Children.Add(statusBorder);

                card.Child = grid;
                HistoryList.Children.Add(card);
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadHistory();
        }
    }
}
