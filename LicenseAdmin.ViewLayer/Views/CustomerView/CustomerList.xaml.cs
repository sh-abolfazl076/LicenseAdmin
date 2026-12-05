using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;

namespace LicenseAdmin.ViewLayer.Views.CustomerView
{
    public partial class CustomerList : UserControl
    {
        private readonly CustomerService _customerService;

        public CustomerList()
        {
            InitializeComponent();

            _customerService = new CustomerService();

            LoadCustomers();
        }

        private void LoadCustomers()
        {
            List<CustomerInfo> customers =
                _customerService.GetAll();

            CustomersGrid.ItemsSource = customers;
        }

        private void SearchCustomers()
        {
            string searchText =
                SearchTextBox.Text.Trim();

            List<CustomerInfo> customers =
                _customerService.Search(searchText);

            CustomersGrid.ItemsSource = customers;
        }

        private void SearchButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            SearchCustomers();
        }

        private void RefreshButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            SearchTextBox.Clear();

            LoadCustomers();
        }

        private void SearchTextBox_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                SearchTextBox.Text))
            {
                LoadCustomers();
            }
        }

        private void DetailsButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            CustomerInfo customer =
                CustomersGrid.SelectedItem as CustomerInfo;

            if (customer == null)
            {
                MessageBox.Show(
                    "Please select a customer first.",
                    "Customer Details",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            CustomerDetails details =
                new CustomerDetails(customer);

            Window window = new Window
            {
                Title = "Customer Details",
                Content = details,
                Width = 800,
                Height = 700,
                WindowStartupLocation =
                    WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.CanResize
            };

            window.ShowDialog();
        }

        private void EditButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            CustomerInfo customer =
                CustomersGrid.SelectedItem as CustomerInfo;

            if (customer == null)
            {
                MessageBox.Show(
                    "Please select a customer first.",
                    "Edit Customer",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            EditCustomer editCustomer =
                new EditCustomer(customer);

            Window window = new Window
            {
                Title = "Edit Customer",
                Content = editCustomer,
                Width = 700,
                Height = 700,
                WindowStartupLocation =
                    WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.CanResize
            };

            window.ShowDialog();

            LoadCustomers();
        }

        private void ChangeStatusButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            CustomerInfo customer =
                CustomersGrid.SelectedItem as CustomerInfo;

            if (customer == null)
            {
                MessageBox.Show(
                    "Please select a customer first.",
                    "Customer Status",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            string currentStatus =
                customer.IsActive
                    ? "Active"
                    : "Inactive";

            string newStatus =
                customer.IsActive
                    ? "Inactive"
                    : "Active";

            MessageBoxResult result =
                MessageBox.Show(
                    "Current status: " + currentStatus +
                    "\n\n" +
                    "Change status to " + newStatus + "?",
                    "Change Customer Status",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            _customerService.UpdateStatus(
                customer.CustomerId,
                !customer.IsActive);

            LoadCustomers();

            MessageBox.Show(
                "Customer status changed successfully.",
                "Customer Status",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}