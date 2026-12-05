using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.BusinessLayer.Utilities;
using LicenseAdmin.ViewLayer.Views.CustomerView;

namespace LicenseAdmin.ViewLayer.Views.LicenseView
{
    public partial class CreateLicense : UserControl
    {
        private readonly CustomerService _customerService;
        private readonly LicenseService _licenseService;

        private CustomerInfo _selectedCustomer;

        public CreateLicense()
        {
            InitializeComponent();

            _customerService =
                new CustomerService();

            _licenseService =
                new LicenseService();

            StartDatePicker.SelectedDate =
                DateTime.Today;

            GenerateLicenseKey();
        }

        private void SearchCustomerButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            string searchText =
                CustomerSearchTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(
                searchText))
            {
                MessageBox.Show(
                    "Please enter a customer code, package number, first name, or last name.",
                    "Customer Search",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Search only active customers.
            List<CustomerInfo> customers =
                _customerService.SearchActive(
                    searchText);

            if (customers.Count == 0)
            {
                MessageBox.Show(
                    "No active customer was found.",
                    "Customer Search",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                ClearSelectedCustomer();

                return;
            }

            if (customers.Count == 1)
            {
                SetSelectedCustomer(
                    customers[0]);

                return;
            }

            CustomerSelection selection =
                new CustomerSelection(
                    customers);

            Window window = new Window
            {
                Title =
                    "Select Customer",

                Content =
                    selection,

                Width =
                    850,

                Height =
                    500,

                WindowStartupLocation =
                    WindowStartupLocation.CenterScreen,

                ResizeMode =
                    ResizeMode.CanResize
            };

            bool? result =
                window.ShowDialog();

            if (result == true &&
                selection.SelectedCustomer != null)
            {
                SetSelectedCustomer(
                    selection.SelectedCustomer);
            }
        }

        private void SetSelectedCustomer(
            CustomerInfo customer)
        {
            if (customer == null)
            {
                return;
            }

            _selectedCustomer =
                customer;

            CustomerSearchTextBox.Text =
                customer.FullName;

            CustomerCodeTextBox.Text =
                customer.CustomerCode;

            PackageNumberTextBox.Text =
                customer.PackageNumber.HasValue
                    ? customer.PackageNumber.Value.ToString()
                    : string.Empty;

            CustomerNameTextBox.Text =
                customer.FullName;
        }

        private void ClearSelectedCustomer()
        {
            _selectedCustomer = null;

            CustomerSearchTextBox.Clear();
            CustomerCodeTextBox.Clear();
            PackageNumberTextBox.Clear();
            CustomerNameTextBox.Clear();
        }

        private void GenerateLicenseKeyButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            GenerateLicenseKey();
        }

        private void GenerateLicenseKey()
        {
            LicenseKeyTextBox.Text =
                LicenseKeyGenerator.Generate();
        }

        private void UnlimitedDevicesCheckBox_Changed(
            object sender,
            RoutedEventArgs e)
        {
            if (MaxDevicesTextBox == null)
            {
                return;
            }

            MaxDevicesTextBox.IsEnabled =
                !UnlimitedDevicesCheckBox.IsChecked
                    .GetValueOrDefault();

            if (UnlimitedDevicesCheckBox.IsChecked == true)
            {
                MaxDevicesTextBox.Clear();
            }
        }

        private void CreateLicenseButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }

            DateTime? startDate =
                StartDatePicker.SelectedDate;

            DateTime? expirationDate =
                ExpirationDatePicker.SelectedDate;

            bool isUnlimitedDevices =
                UnlimitedDevicesCheckBox.IsChecked == true;

            int? maxDevices = null;

            if (!isUnlimitedDevices)
            {
                int parsedMaxDevices;

                if (int.TryParse(
                    MaxDevicesTextBox.Text.Trim(),
                    out parsedMaxDevices))
                {
                    maxDevices =
                        parsedMaxDevices;
                }
            }

            int? transferLimit = null;

            if (!string.IsNullOrWhiteSpace(
                TransferLimitTextBox.Text))
            {
                int parsedTransferLimit;

                if (int.TryParse(
                    TransferLimitTextBox.Text.Trim(),
                    out parsedTransferLimit))
                {
                    transferLimit =
                        parsedTransferLimit;
                }
            }

            LicenseInfo license =
                _licenseService.CreateLicense(
                    _selectedCustomer.CustomerId,
                    LicenseKeyTextBox.Text.Trim(),
                    startDate,
                    expirationDate,
                    maxDevices,
                    isUnlimitedDevices,
                    transferLimit);

            if (license == null)
            {
                MessageBox.Show(
                    "License could not be created. The customer may be inactive or the license key may already exist.",
                    "Create License",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return;
            }

            MessageBox.Show(
                "License created successfully.",
                "Create License",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            ClearForm();
        }

        private bool ValidateInput()
        {
            if (_selectedCustomer == null)
            {
                MessageBox.Show(
                    "Please select a customer first.",
                    "Create License",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                LicenseKeyTextBox.Text))
            {
                MessageBox.Show(
                    "Please generate a license key.",
                    "Create License",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return false;
            }

            if (!StartDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show(
                    "Please select a start date.",
                    "Create License",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                StartDatePicker.Focus();

                return false;
            }

            if (!ExpirationDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show(
                    "Please select an expiration date.",
                    "Create License",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                ExpirationDatePicker.Focus();

                return false;
            }

            DateTime startDate =
                StartDatePicker.SelectedDate.Value;

            DateTime expirationDate =
                ExpirationDatePicker.SelectedDate.Value;

            if (expirationDate < startDate)
            {
                MessageBox.Show(
                    "Expiration date cannot be earlier than the start date.",
                    "Create License",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                ExpirationDatePicker.Focus();

                return false;
            }

            if (UnlimitedDevicesCheckBox.IsChecked != true)
            {
                if (string.IsNullOrWhiteSpace(
                    MaxDevicesTextBox.Text))
                {
                    MessageBox.Show(
                        "Please enter the maximum number of devices.",
                        "Create License",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    MaxDevicesTextBox.Focus();

                    return false;
                }

                int maxDevices;

                if (!int.TryParse(
                    MaxDevicesTextBox.Text.Trim(),
                    out maxDevices) ||
                    maxDevices <= 0)
                {
                    MessageBox.Show(
                        "Maximum devices must be a valid number greater than zero.",
                        "Create License",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    MaxDevicesTextBox.Focus();

                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(
                TransferLimitTextBox.Text))
            {
                int transferLimit;

                if (!int.TryParse(
                    TransferLimitTextBox.Text.Trim(),
                    out transferLimit) ||
                    transferLimit < 0)
                {
                    MessageBox.Show(
                        "Transfer limit must be a valid number.",
                        "Create License",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    TransferLimitTextBox.Focus();

                    return false;
                }
            }

            return true;
        }

        private void ClearForm()
        {
            _selectedCustomer = null;

            CustomerSearchTextBox.Clear();
            CustomerCodeTextBox.Clear();
            PackageNumberTextBox.Clear();
            CustomerNameTextBox.Clear();

            GenerateLicenseKey();

            StartDatePicker.SelectedDate =
                DateTime.Today;

            ExpirationDatePicker.SelectedDate =
                null;

            MaxDevicesTextBox.Clear();

            UnlimitedDevicesCheckBox.IsChecked =
                false;

            TransferLimitTextBox.Clear();

            CustomerSearchTextBox.Focus();
        }
    }
}