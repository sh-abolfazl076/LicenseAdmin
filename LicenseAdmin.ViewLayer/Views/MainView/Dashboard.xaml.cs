using System.Windows;
using System.Windows.Controls;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;

namespace LicenseAdmin.ViewLayer.Views.MainView
{
    public partial class Dashboard : UserControl
    {
        private readonly DashboardService _dashboardService;

        public Dashboard()
        {
            InitializeComponent();

            _dashboardService =
                new DashboardService();

            LoadDashboard();
        }

        private void LoadDashboard()
        {
            DashboardInfo dashboard =
                _dashboardService.GetDashboardInfo();

            TotalCustomersTextBlock.Text =
                dashboard.TotalCustomers.ToString();

            ActiveCustomersTextBlock.Text =
                dashboard.ActiveCustomers.ToString();

            InactiveCustomersTextBlock.Text =
                dashboard.InactiveCustomers.ToString();

            ActiveLicensesTextBlock.Text =
                dashboard.ActiveLicenses.ToString();

            InactiveLicensesTextBlock.Text =
                dashboard.InactiveLicenses.ToString();
        }

        private void RefreshButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            LoadDashboard();
        }
    }
}