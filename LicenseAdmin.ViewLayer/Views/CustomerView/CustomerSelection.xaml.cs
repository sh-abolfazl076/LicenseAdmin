// System
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

// Internal
using LicenseAdmin.BusinessLayer.Models;

namespace LicenseAdmin.ViewLayer.Views.CustomerView
{
    /// <summary>
    /// Allows the user to select a customer from a list.
    /// </summary>
    public partial class CustomerSelection : UserControl
    {
        public CustomerInfo SelectedCustomer { get; private set; }

        public CustomerSelection(List<CustomerInfo> customers)
        {
            InitializeComponent();

            CustomersGrid.ItemsSource = customers;
        }

        /// <summary>
        /// Selects the current customer.
        /// </summary>
        private void SelectButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            SelectCustomer();
        }

        /// <summary>
        /// Selects the customer by double-clicking a row.
        /// </summary>
        private void CustomersGrid_MouseDoubleClick(
            object sender,
            MouseButtonEventArgs e)
        {
            SelectCustomer();
        }

        /// <summary>
        /// Returns the selected customer.
        /// </summary>
        private void SelectCustomer()
        {
            CustomerInfo customer =
                CustomersGrid.SelectedItem as CustomerInfo;

            if (customer == null)
            {
                MessageBox.Show(
                    "Please select a customer.",
                    "Customer Selection",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            SelectedCustomer = customer;

            Window window =
                Window.GetWindow(this);

            if (window != null)
            {
                window.DialogResult = true;
            }
        }

        /// <summary>
        /// Closes the selection window without selecting a customer.
        /// </summary>
        private void CancelButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            Window window =
                Window.GetWindow(this);

            if (window != null)
            {
                window.DialogResult = false;
            }
        }
    }
}