using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;

namespace LicenseAdmin.ViewLayer.Views.LicenseView
{
    public partial class LicenseList : UserControl
    {
        private readonly LicenseService _licenseService;

        public LicenseList()
        {
            InitializeComponent();

            _licenseService = new LicenseService();

            LoadLicenses();
        }

        private void LoadLicenses()
        {
            List<LicenseInfo> licenses =
                _licenseService.GetAll();

            LicensesGrid.ItemsSource = licenses;
        }

        private void SearchLicenses()
        {
            string searchText =
                SearchTextBox.Text.Trim();

            List<LicenseInfo> licenses =
                _licenseService.Search(searchText);

            LicensesGrid.ItemsSource = licenses;
        }

        private void SearchButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            SearchLicenses();
        }

        private void RefreshButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            SearchTextBox.Clear();

            LoadLicenses();
        }

        private void SearchTextBox_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                SearchTextBox.Text))
            {
                LoadLicenses();
            }
        }

        private void DetailsButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            LicenseInfo license =
                LicensesGrid.SelectedItem as LicenseInfo;

            if (license == null)
            {
                MessageBox.Show(
                    "Please select a license first.",
                    "License Details",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            LicenseDetails details =
                new LicenseDetails(license);

            Window window = new Window
            {
                Title = "License Details",
                Content = details,
                Width = 800,
                Height = 650,
                WindowStartupLocation =
                    WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.CanResize
            };

            window.ShowDialog();
        }

        private void ChangeStatusButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            LicenseInfo license =
                LicensesGrid.SelectedItem as LicenseInfo;

            if (license == null)
            {
                MessageBox.Show(
                    "Please select a license first.",
                    "License Status",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            string currentStatus =
                license.IsActive
                    ? "Active"
                    : "Inactive";

            string newStatus =
                license.IsActive
                    ? "Inactive"
                    : "Active";

            MessageBoxResult result =
                MessageBox.Show(
                    "Current status: " + currentStatus +
                    "\n\n" +
                    "Change status to " + newStatus + "?",
                    "Change License Status",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            _licenseService.UpdateStatus(
                license.LicenseId,
                !license.IsActive);

            LoadLicenses();

            MessageBox.Show(
                "License status changed successfully.",
                "License Status",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}