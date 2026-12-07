using System;
using System.Windows;
using System.Windows.Controls;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;

namespace LicenseAdmin.ViewLayer.Views.CustomerView
{
    public partial class CreateCustomer : UserControl
    {
        private readonly CustomerService _customerService;

        public CreateCustomer()
        {
            InitializeComponent();

            _customerService = new CustomerService();

            LoadNextCustomerCode();
        }

        private void LoadNextCustomerCode()
        {
            int nextCustomerCode =
                _customerService.GetNextCustomerCode();

            CustomerCodeTextBox.Text =
                nextCustomerCode.ToString();
        }

        private void SaveButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }

            long? packageNumber = null;

            if (!string.IsNullOrWhiteSpace(
                PackageNumberTextBox.Text))
            {
                long parsedPackageNumber;

                if (long.TryParse(
                    PackageNumberTextBox.Text.Trim(),
                    out parsedPackageNumber))
                {
                    packageNumber =
                        parsedPackageNumber;
                }
            }

            CustomerInfo customer =
                _customerService.Create(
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
                MessageBox.Show(
                    "Customer could not be created.",
                    "Create Customer",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return;
            }

            MessageBox.Show(
                "Customer created successfully.",
                "Create Customer",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            ClearForm();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(
                PackageNumberTextBox.Text))
            {
                MessageBox.Show(
                    "Please enter the package number.",
                    "Create Customer",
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
                    "Create Customer",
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
                    "Create Customer",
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
                    "Create Customer",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                LastNameTextBox.Focus();

                return false;
            }

            return true;
        }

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
        }

        private void CancelButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            ClearForm();
        }
    }
}