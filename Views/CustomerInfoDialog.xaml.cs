using System.Windows;

namespace SmartBackup.Views
{
    public partial class CustomerInfoDialog : Window
    {
        public string CustomerName { get; private set; }
        public string LaptopName { get; private set; }
        public bool Confirmed { get; private set; }

        public CustomerInfoDialog()
        {
            InitializeComponent();
            TxtCustomerName.Focus();
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtCustomerName.Text))
            {
                TxtCustomerName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtLaptopName.Text))
            {
                TxtLaptopName.Focus();
                return;
            }

            CustomerName = TxtCustomerName.Text.Trim();
            LaptopName = TxtLaptopName.Text.Trim();
            Confirmed = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Confirmed = false;
            Close();
        }
    }
}
