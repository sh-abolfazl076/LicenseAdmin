using System;
using System.Windows;
using System.Windows.Controls;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;

namespace LicenseAdmin.ViewLayer.Views.CustomerView
{
    public partial class EditCustomer : UserControl
    {
        private readonly CustomerService _customerService;
        private readonly CustomerInfo _customer;

        public EditCustomer(CustomerInfo customer)
        {
            InitializeComponent();

            _customerService = new CustomerService();
            _customer = customer;

            LoadCustomer();
        }

        private void LoadCustomer()
        {
            if (_customer == null)
            {
                return;
            }

            CustomerCodeTextBox.Text =
                _customer.CustomerCode;

            PackageNumberTextBox.Text =
                _customer.PackageNumber.HasValue
                    ? _customer.PackageNumber.Value.ToString()
                    : string.Empty;

            FirstNameTextBox.Text =
                _customer.FirstName;

            LastNameTextBox.Text =
                _customer.LastName;

            NationalIdTextBox.Text =
                _customer.NationalId;

            PhoneTextBox.Text =
                _customer.Phone;

            MobileTextBox.Text =
                _customer.Mobile;

            EmailTextBox.Text =
                _customer.Email;

            AddressTextBox.Text =
                _customer.Address;

            PostalCodeTextBox.Text =
                _customer.PostalCode;
        }

        private void SaveButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }

            long packageNumber;

            long.TryParse(
                PackageNumberTextBox.Text.Trim(),
                out packageNumber);

            _customerService.Update(
                _customer.CustomerId,
                packageNumber,
                FirstNameTextBox.Text.Trim(),
                LastNameTextBox.Text.Trim(),
                NationalIdTextBox.Text.Trim(),
                PhoneTextBox.Text.Trim(),
                MobileTextBox.Text.Trim(),
                EmailTextBox.Text.Trim(),
                AddressTextBox.Text.Trim(),
                PostalCodeTextBox.Text.Trim());

            MessageBox.Show(
                "Customer updated successfully.",
                "Edit Customer",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            CloseWindow();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(
                PackageNumberTextBox.Text))
            {
                MessageBox.Show(
                    "Please enter the package number.",
                    "Edit Customer",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                PackageNumberTextBox.Focus();

                return false;
            }

            long packageNumber;

            if (!long.TryParse(
                PackageNumberTextBox.Text.Trim(),
                out packageNumber))
            {
                MessageBox.Show(
                    "Package number must be a valid number.",
                    "Edit Customer",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                PackageNumberTextBox.Focus();

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                FirstNameTextBox.Text))
            {
                MessageBox.Show(
                    "Please enter the first name.",
                    "Edit Customer",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                FirstNameTextBox.Focus();

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                LastNameTextBox.Text))
            {
                MessageBox.Show(
                    "Please enter the last name.",
                    "Edit Customer",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                LastNameTextBox.Focus();

                return false;
            }

            return true;
        }

        private void CancelButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            CloseWindow();
        }

        private void CloseWindow()
        {
            Window window =
                Window.GetWindow(this);

            if (window != null)
            {
                window.Close();
            }
        }
    }
}