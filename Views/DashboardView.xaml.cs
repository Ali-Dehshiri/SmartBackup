using System.Windows.Controls;

namespace SmartBackup.Views
{
    public partial class DashboardView : UserControl
    {
        public DashboardView()
        {
            InitializeComponent();
        }

        public void Refresh()
        {
            if (DataContext is ViewModels.DashboardViewModel vm)
                vm.Refresh();
        }
    }
}
