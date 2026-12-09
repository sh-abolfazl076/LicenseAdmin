// System
using System;
using System.Windows;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.ViewLayer.Container;

namespace LicenseAdmin.ViewLayer.Views.CustomerView
{
    /// <summary>
    /// فرم افزودن یا ویرایش یک مشتری.
    ///
    /// این فرم جایگزین دو فرم قبلی (CreateCustomer و EditCustomer) است:
    ///   - new AddOrEditCustomer()          -> مشتری جدید (کد مشتری خودکار نشان داده می‌شود).
    ///   - new AddOrEditCustomer(customer)  -> ویرایش مشتری موجود.
    ///
    /// «شماره بسته» همان کد پشتیبانی مشتری است که پشتیبان در پنل پشتیبان می‌زند؛
    /// باید عدد و یکتا باشد. دست‌کم یکی از «نام» یا «نام خانوادگی» لازم است.
    ///
    /// بعد از ذخیره موفق، DialogResult = true می‌شود تا لیست دوباره خوانده شود.
    /// پیام موفقیت نشان داده نمی‌شود؛ فقط مشکل‌ها گفته می‌شوند.
    /// </summary>
    public partial class AddOrEditCustomer : Window
    {
        #region Fields

        private readonly CustomerService _customerService = new CustomerService();

        // مشتری در حال ویرایش (در حالت افزودن null است)
        private readonly CustomerInfo _customer;

        #endregion


        #region Constructor

        // حالت افزودن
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
                CustomMessageBox.ShowError("خواندن اطلاعات انجام نشد." + Environment.NewLine + ex.GetBaseException().Message);
            }
        }// End Constructor


        // حالت ویرایش
        public AddOrEditCustomer(CustomerInfo customer)
        {
            InitializeComponent();

            _customer = customer;
            Title = "ویرایش مشتری";

            txtCode.Text = customer.CustomerCode;
            txtPackageNumber.Text = customer.PackageNumber.HasValue ? customer.PackageNumber.Value.ToString() : string.Empty;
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

        // ورودی‌ها را بررسی می‌کند و مشتری را ذخیره می‌کند
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();

            if (firstName.Length == 0 && lastName.Length == 0)
            {
                CustomMessageBox.ShowWarning("نام یا نام خانوادگی را وارد کنید.");
                txtFirstName.Focus();
                return;
            }

            // شماره بسته اختیاری است، ولی اگر نوشته شده باید عدد باشد
            long? packageNumber = null;
            string packageText = txtPackageNumber.Text.Trim();

            if (packageText.Length > 0)
            {
                long parsed;

                if (!long.TryParse(packageText, out parsed) || parsed <= 0)
                {
                    CustomMessageBox.ShowWarning("شماره بسته باید یک عدد بزرگ‌تر از صفر باشد.");
                    txtPackageNumber.Focus();
                    return;
                }

                packageNumber = parsed;
            }

            string nationalId = txtNationalId.Text.Trim();
            string mobile = txtMobile.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string postalCode = txtPostalCode.Text.Trim();
            string email = txtEmail.Text.Trim();
            string address = txtAddress.Text.Trim();

            try
            {
                if (_customer == null)
                {
                    _customerService.Create(packageNumber, firstName, lastName, nationalId,
                        phone, mobile, email, address, postalCode);
                }
                else
                {
                    _customerService.Update(_customer.CustomerId, packageNumber, firstName, lastName,
                        nationalId, phone, mobile, email, address, postalCode);
                }

                DialogResult = true;
            }
            catch (Exception ex)
            {
                // معمولاً شماره بسته تکراری است
                CustomMessageBox.ShowError("ذخیره‌سازی انجام نشد." + Environment.NewLine + ex.GetBaseException().Message);
            }
        }// End Event


        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }// End Event

        #endregion

    }// A.End Class
}