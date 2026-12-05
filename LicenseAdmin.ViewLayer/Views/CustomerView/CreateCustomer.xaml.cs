// System
using System.Windows;
using System.Windows.Controls;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;

namespace LicenseAdmin.ViewLayer.Views.CustomerView
{
    /// <summary>
    /// © 2025-2026 Abolfazl SH.M - All Rights Reserved
    ///
    /// صفحه ایجاد مشتری جدید
    /// اطلاعات مشتری را دریافت و از طریق CustomerService ذخیره می‌کند.
    /// </summary>
    public partial class CreateCustomer : UserControl
    {
        #region Fields

        // سرویس مدیریت مشتریان
        private readonly CustomerService _customerService;

        #endregion


        #region Constructor

        // کنترل را می‌سازد و کد مشتری بعدی را بارگذاری می‌کند.
        public CreateCustomer()
        {
            InitializeComponent();

            _customerService = new CustomerService();
            LoadNextCustomerCode();
        }

        #endregion


        #region Event Handlers

        // ذخیره مشتری جدید بعد از اعتبارسنجی
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            long? packageNumber = null;

            if (!string.IsNullOrWhiteSpace(PackageNumberTextBox.Text))
            {
                long parsedPackageNumber;
                if (long.TryParse(PackageNumberTextBox.Text.Trim(), out parsedPackageNumber))
                    packageNumber = parsedPackageNumber;
            }

            CustomerInfo customer = _customerService.Create(
                packageNumber,
                FirstNameTextBox.Text.Trim(),
                LastNameTextBox.Text.Trim(),
                NationalIdTextBox.Text.Trim(),
                PhoneTextBox.Text.Trim(),
                MobileTextBox.Text.Trim(),
                EmailTextBox.Text.Trim(),
                AddressTextBox.Text.Trim(),
                PostalCodeTextBox.Text.Trim());

            if (customer == null)
            {
                ShowWarning("مشتری ایجاد نشد. لطفاً اطلاعات را بررسی کنید.", "ایجاد مشتری");
                return;
            }

            MessageBox.Show(
                Window.GetWindow(this),
                "مشتری با موفقیت ایجاد شد.",
                "ایجاد مشتری",
                MessageBoxButton.OK,
                MessageBoxImage.Information,
                MessageBoxResult.OK,
                MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);

            ClearForm();
        }

        // پاک کردن فرم
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        #endregion


        #region Helper Methods

        // کد مشتری بعدی را از سرویس می‌گیرد و نمایش می‌دهد.
        private void LoadNextCustomerCode()
        {
            int nextCustomerCode = _customerService.GetNextCustomerCode();
            CustomerCodeTextBox.Text = nextCustomerCode.ToString();
        }

        // ورودی‌های ضروری را اعتبارسنجی می‌کند.
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(PackageNumberTextBox.Text))
            {
                ShowWarning("شماره پکیج را وارد کنید.", "ایجاد مشتری");
                PackageNumberTextBox.Focus();
                return false;
            }

            long packageNumber;
            if (!long.TryParse(PackageNumberTextBox.Text.Trim(), out packageNumber))
            {
                ShowWarning("شماره پکیج باید عدد معتبر باشد.", "ایجاد مشتری");
                PackageNumberTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
            {
                ShowWarning("نام را وارد کنید.", "ایجاد مشتری");
                FirstNameTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                ShowWarning("نام خانوادگی را وارد کنید.", "ایجاد مشتری");
                LastNameTextBox.Focus();
                return false;
            }

            return true;
        }

        // فرم را پاک می‌کند و کد مشتری جدید را بارگذاری می‌کند.
        private void ClearForm()
        {
            PackageNumberTextBox.Clear();
            FirstNameTextBox.Clear();
            LastNameTextBox.Clear();
            NationalIdTextBox.Clear();
            PhoneTextBox.Clear();
            MobileTextBox.Clear();
            EmailTextBox.Clear();
            AddressTextBox.Clear();
            PostalCodeTextBox.Clear();

            LoadNextCustomerCode();
            PackageNumberTextBox.Focus();
        }

        // پیام هشدار راست‌چین نمایش می‌دهد.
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