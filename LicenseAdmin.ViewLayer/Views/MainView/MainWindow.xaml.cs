// System
using LicenseAdmin.ViewLayer.Views.CustomerView;
// Internal
using LicenseAdmin.ViewLayer.Views.LicenseView;
using System.Windows;


namespace LicenseAdmin.ViewLayer.Views.MainView
{
    /// <summary>
    /// Interaction logic for the main application window.
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            ShowDashboard();
        }

        private void ShowCustomerList()
        {
            MainContent.Content = new CustomerList();
        }

        private void CustomerListButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            ShowCustomerList();
        }

        private void ShowDashboard()
        {
            MainContent.Content = new Dashboard();
        }

        private void ShowCreateLicense()
        {
            MainContent.Content = new CreateLicense();
        }

        private void ShowLicenseList()
        {
            MainContent.Content = new LicenseList();
        }

        private void DashboardButton_Click(object sender, RoutedEventArgs e)
        {
            ShowDashboard();
        }

        private void CreateLicenseButton_Click(object sender, RoutedEventArgs e)
        {
            ShowCreateLicense();
        }

        private void LicenseListButton_Click(object sender, RoutedEventArgs e)
        {
            ShowLicenseList();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }



        private void CreateCustomerButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            MainContent.Content =
                new CreateCustomer();
        }

    }
}