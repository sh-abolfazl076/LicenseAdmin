// System
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.BusinessLayer.Utilities;
using LicenseAdmin.ViewLayer.Views.CustomerView;

namespace LicenseAdmin.ViewLayer.Views.LicenseView
{
    /// <summary>
    /// © 2025-2026 Abolfazl SH.M - All Rights Reserved
    /// صفحه ایجاد لایسنس جدید
    /// </summary>
    public partial class CreateLicense : UserControl
    {
        #region Fields

        private readonly CustomerService _customerService;
        private readonly LicenseService _licenseService;
        private CustomerInfo _selectedCustomer;

        #endregion


        #region Constructor

        public CreateLicense()
        {
            InitializeComponent();

            _customerService = new CustomerService();
            _licenseService = new LicenseService();

            StartDatePicker.SelectedDate = DateTime.Today;
            GenerateLicenseKey();
        }

        #endregion


        #region Event Handlers

        private void SearchCustomerButton_Click(object sender, RoutedEventArgs e)
        {
            string searchText = CustomerSearchTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                ShowWarning("کد مشتری، شماره پکیج یا نام را وارد کنید.", "جستجوی مشتری");
                return;
            }

            List<CustomerInfo> customers = _customerService.SearchActive(searchText);

            if (customers.Count == 0)
            {
                ShowWarning("هیچ مشتری فعالی یافت نشد.", "جستجوی مشتری");
                ClearSelectedCustomer();
                return;
            }

            if (customers.Count == 1)
            {
                SetSelectedCustomer(customers[0]);
                return;
            }

            CustomerSelection selection = new CustomerSelection(customers);

            Window window = new Window
            {
                Title = "انتخاب مشتری",
                Content = selection,
                Width = 850,
                Height = 500,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.CanResize,
                FlowDirection = FlowDirection.RightToLeft
            };

            bool? result = window.ShowDialog();

            if (result == true && selection.SelectedCustomer != null)
            {
                SetSelectedCustomer(selection.SelectedCustomer);
            }
        }

        private void GenerateLicenseKeyButton_Click(object sender, RoutedEventArgs e)
        {
            GenerateLicenseKey();
        }

        private void UnlimitedDevicesCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            if (MaxDevicesTextBox == null) return;

            MaxDevicesTextBox.IsEnabled = !UnlimitedDevicesCheckBox.IsChecked.GetValueOrDefault();

            if (UnlimitedDevicesCheckBox.IsChecked == true)
                MaxDevicesTextBox.Clear();
        }

        private void CreateLicenseButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput()) return;

            DateTime? startDate = StartDatePicker.SelectedDate;
            DateTime? expirationDate = ExpirationDatePicker.SelectedDate;
            bool isUnlimitedDevices = UnlimitedDevicesCheckBox.IsChecked == true;

            int? maxDevices = null;
            if (!isUnlimitedDevices)
            {
                int parsed;
                if (int.TryParse(MaxDevicesTextBox.Text.Trim(), out parsed))
                    maxDevices = parsed;
            }

            int? transferLimit = null;
            if (!string.IsNullOrWhiteSpace(TransferLimitTextBox.Text))
            {
                int parsed;
                if (int.TryParse(TransferLimitTextBox.Text.Trim(), out parsed))
                    transferLimit = parsed;
            }

            LicenseInfo license = _licenseService.CreateLicense(
                _selectedCustomer.CustomerId,
                LicenseKeyTextBox.Text.Trim(),
                startDate,
                expirationDate,
                maxDevices,
                isUnlimitedDevices,
                transferLimit);

            if (license == null)
            {
                ShowWarning("لایسنس ایجاد نشد. ممکن است مشتری غیرفعال باشد یا سریال تکراری باشد.", "ایجاد لایسنس");
                return;
            }

            MessageBox.Show(
                Window.GetWindow(this),
                "لایسنس با موفقیت ایجاد شد.",
                "ایجاد لایسنس",
                MessageBoxButton.OK,
                MessageBoxImage.Information,
                MessageBoxResult.OK,
                MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);

            ClearForm();
        }

        #endregion


        #region Helper Methods

        private void SetSelectedCustomer(CustomerInfo customer)
        {
            if (customer == null) return;

            _selectedCustomer = customer;
            CustomerSearchTextBox.Text = customer.FullName;
            CustomerCodeTextBox.Text = customer.CustomerCode;
            PackageNumberTextBox.Text = customer.PackageNumber.HasValue
                ? customer.PackageNumber.Value.ToString()
                : string.Empty;
            CustomerNameTextBox.Text = customer.FullName;
        }

        private void ClearSelectedCustomer()
        {
            _selectedCustomer = null;
            CustomerSearchTextBox.Clear();
            CustomerCodeTextBox.Clear();
            PackageNumberTextBox.Clear();
            CustomerNameTextBox.Clear();
        }

        private void GenerateLicenseKey()
        {
            LicenseKeyTextBox.Text = LicenseKeyGenerator.Generate();
        }

        private bool ValidateInput()
        {
            if (_selectedCustomer == null)
            {
                ShowWarning("ابتدا یک مشتری انتخاب کنید.", "ایجاد لایسنس");
                return false;
            }

            if (string.IsNullOrWhiteSpace(LicenseKeyTextBox.Text))
            {
                ShowWarning("سریال لایسنس را تولید کنید.", "ایجاد لایسنس");
                return false;
            }

            if (!StartDatePicker.SelectedDate.HasValue)
            {
                ShowWarning("تاریخ شروع را انتخاب کنید.", "ایجاد لایسنس");
                StartDatePicker.Focus();
                return false;
            }

            if (!ExpirationDatePicker.SelectedDate.HasValue)
            {
                ShowWarning("تاریخ انقضا را انتخاب کنید.", "ایجاد لایسنس");
                ExpirationDatePicker.Focus();
                return false;
            }

            if (ExpirationDatePicker.SelectedDate.Value < StartDatePicker.SelectedDate.Value)
            {
                ShowWarning("تاریخ انقضا نمی‌تواند قبل از تاریخ شروع باشد.", "ایجاد لایسنس");
                ExpirationDatePicker.Focus();
                return false;
            }

            if (UnlimitedDevicesCheckBox.IsChecked != true)
            {
                if (string.IsNullOrWhiteSpace(MaxDevicesTextBox.Text))
                {
                    ShowWarning("حداکثر تعداد دستگاه را وارد کنید.", "ایجاد لایسنس");
                    MaxDevicesTextBox.Focus();
                    return false;
                }

                int maxDevices;
                if (!int.TryParse(MaxDevicesTextBox.Text.Trim(), out maxDevices) || maxDevices <= 0)
                {
                    ShowWarning("حداکثر دستگاه باید عدد معتبر بزرگ‌تر از صفر باشد.", "ایجاد لایسنس");
                    MaxDevicesTextBox.Focus();
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(TransferLimitTextBox.Text))
            {
                int transferLimit;
                if (!int.TryParse(TransferLimitTextBox.Text.Trim(), out transferLimit) || transferLimit < 0)
                {
                    ShowWarning("سقف انتقال باید عدد معتبر باشد.", "ایجاد لایسنس");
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
            StartDatePicker.SelectedDate = DateTime.Today;
            ExpirationDatePicker.SelectedDate = null;
            MaxDevicesTextBox.Clear();
            UnlimitedDevicesCheckBox.IsChecked = false;
            TransferLimitTextBox.Clear();
            CustomerSearchTextBox.Focus();
        }

        private void ShowWarning(string message, string title)
        {
            MessageBox.Show(
                Window.GetWindow(this),
                message,
                title,
                MessageBoxButton.OK,
                MessageBoxImage.Warning,
                MessageBoxResult.OK,
                MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
        }

        #endregion
    }
}