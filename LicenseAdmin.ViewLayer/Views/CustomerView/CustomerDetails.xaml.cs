// System
using System;
using System.Windows.Controls;

// Internal
using LicenseAdmin.BusinessLayer.Models;

namespace LicenseAdmin.ViewLayer.Views.CustomerView
{
    /// <summary>
    /// Displays detailed information about a selected customer.
    /// </summary>
    public partial class CustomerDetails : UserControl
    {
        public CustomerDetails(CustomerInfo customer)
        {
            InitializeComponent();

            LoadCustomer(customer);
        }

        /// <summary>
        /// Displays the selected customer's information.
        /// </summary>
        private void LoadCustomer(CustomerInfo customer)
        {
            if (customer == null)
            {
                return;
            }

            CustomerCodeTextBox.Text =
                customer.CustomerCode;

            PackageNumberTextBox.Text =
                customer.PackageNumber.HasValue
                    ? customer.PackageNumber.Value.ToString()
                    : string.Empty;

            FirstNameTextBox.Text =
                customer.FirstName;

            LastNameTextBox.Text =
                customer.LastName;

            NationalIdTextBox.Text =
                customer.NationalId;

            PhoneTextBox.Text =
                customer.Phone;

            MobileTextBox.Text =
                customer.Mobile;

            EmailTextBox.Text =
                customer.Email;

            AddressTextBox.Text =
                customer.Address;

            PostalCodeTextBox.Text =
                customer.PostalCode;

            StatusTextBox.Text =
                customer.IsActive
                    ? "Active"
                    : "Inactive";

            CreatedAtTextBox.Text =
                customer.CreatedAt.ToString("yyyy-MM-dd HH:mm");

            UpdatedAtTextBox.Text =
                customer.UpdatedAt.HasValue
                    ? customer.UpdatedAt.Value.ToString("yyyy-MM-dd HH:mm")
                    : string.Empty;
        }
    }
}