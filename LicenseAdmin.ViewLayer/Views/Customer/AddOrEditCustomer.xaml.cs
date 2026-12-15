// System
using System;
using System.Windows;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.ViewLayer.Container;

namespace LicenseAdmin.ViewLayer.Views.Customer
{
    /// <summary>
    /// فرم فشرده افزودن و ویرایش مشتری.
    /// </summary>
    public partial class AddOrEditCustomer : Window
    {
        #region Fields

        private readonly CustomerService _customerService = new CustomerService();
        private readonly CustomerInfo _customer;

        #endregion

        #region Constructors

        // فرم مشتری جدید را آماده می‌کند.
        public AddOrEditCustomer()
        {
            InitializeComponent();
            Title = "مشتری جدید";

            try
            {
                txtCode.Text = _customerService.GetNextCustomerCode().ToString();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("دریافت کد مشتری انجام نشد:" + Environment.NewLine +
                    ex.GetBaseException().Message, "خطا",
                    CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Constructor

        // فرم را با اطلاعات مشتری موجود پر می‌کند.
        public AddOrEditCustomer(CustomerInfo customer)
        {
            InitializeComponent();
            _customer = customer;
            Title = "ویرایش مشتری";

            txtCode.Text = customer.CustomerCode;
            txtPackageNumber.Text = customer.PackageNumber.HasValue
                ? customer.PackageNumber.Value.ToString() : string.Empty;
            txtFirstName.Text = customer.FirstName;
            txtLastName.Text = customer.LastName;
            txtNationalId.Text = customer.NationalId;
            txtMobile.Text = customer.Mobile;
            txtPhone.Text = customer.Phone;
            txtEmail.Text = customer.Email;
            txtPostalCode.Text = customer.PostalCode;
            txtAddress.Text = customer.Address;
        }// End Constructor

        #endregion

        #region Event Handlers

        // اطلاعات ورودی را اعتبارسنجی و ذخیره می‌کند.
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            long? packageNumber = null;
            string packageText = txtPackageNumber.Text.Trim();

            if (packageText.Length > 0)
            {
                long parsed;
                if (!long.TryParse(packageText, out parsed))
                {
                    CustomMessageBox.Show("شماره بسته باید فقط شامل عدد باشد.",
                        "هشدار", CustomMessageType.Warning, CustomMessageButtons.OK);
                    txtPackageNumber.Focus();
                    return;
                }

                packageNumber = parsed;
            }

            CustomerInfo info = new CustomerInfo
            {
                CustomerId = _customer == null ? 0 : _customer.CustomerId,
                PackageNumber = packageNumber,
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                NationalId = txtNationalId.Text.Trim(),
                Mobile = txtMobile.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                PostalCode = txtPostalCode.Text.Trim(),
                Address = txtAddress.Text.Trim()
            };

            try
            {
                string error = _customerService.Save(info);

                if (error != null)
                {
                    CustomMessageBox.Show(error, "هشدار",
                        CustomMessageType.Warning, CustomMessageButtons.OK);
                    return;
                }

                DialogResult = true;
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("ذخیره‌سازی انجام نشد:" + Environment.NewLine +
                    ex.GetBaseException().Message, "خطا",
                    CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Event

        // فرم را بدون ذخیره می‌بندد.
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }// End Event

        #endregion
    }// A.End Class
}