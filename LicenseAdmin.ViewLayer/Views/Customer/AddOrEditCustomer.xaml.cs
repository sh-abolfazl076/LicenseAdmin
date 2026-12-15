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
    /// فرم افزودن و ویرایش مشتری؛ یک فرم برای هر دو کار.
    ///
    ///   new AddOrEditCustomer()          -> مشتری جدید (کد بعدی خودکار در کادر کد نشان داده می‌شود).
    ///   new AddOrEditCustomer(customer)  -> ویرایش همان مشتری (کد و وضعیت در این فرم عوض نمی‌شوند).
    ///
    /// ذخیره با CustomerService.Save انجام می‌شود (قانون‌ها آنجاست). اگر Save متنی برگرداند
    /// همان نشان داده می‌شود و فرم باز می‌ماند؛ وگرنه DialogResult = true و فرم بسته می‌شود
    /// تا لیست دوباره خوانده شود. طول کادرها (MaxLength) با ستون‌های جدول Customers یکی است.
    /// پنجره چپ‌به‌راست است و محتوای آن راست‌به‌چپ (در XAML).
    /// </summary>
    public partial class AddOrEditCustomer : Window
    {
        #region Fields

        private readonly CustomerService _customerService = new CustomerService();

        // مشتری در حال ویرایش؛ در حالت افزودن null است
        private readonly CustomerInfo _customer;

        #endregion


        #region Constructor

        // مشتری جدید
        public AddOrEditCustomer() : this(null)
        {
        }// End Constructor


        // ویرایش مشتری (customer = null یعنی افزودن)
        public AddOrEditCustomer(CustomerInfo customer)
        {
            InitializeComponent();

            _customer = customer;

            if (customer == null)
            {
                Title = "مشتری جدید";
                txtFormTitle.Text = "مشتری جدید";
                txtCode.Text = _customerService.GetNextCustomerCode().ToString();
            }
            else
            {
                Title = "ویرایش مشتری";
                txtFormTitle.Text = "ویرایش مشتری";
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
            }

            // مکان‌نما از اولین کادر قابل نوشتن شروع می‌شود
            Loaded += (s, e) => txtFirstName.Focus();
        }// End Constructor

        #endregion


        #region Event Handlers

        // اطلاعات فرم را می‌خواند و با CustomerService ذخیره می‌کند
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // شماره بسته اختیاری است؛ اگر نوشته شده باید عدد درست باشد
            long? packageNumber = null;
            string packageText = txtPackageNumber.Text.Trim();

            if (packageText.Length > 0)
            {
                long number;

                if (!long.TryParse(packageText, out number))
                {
                    CustomMessageBox.Show("شماره بسته باید فقط عدد باشد.", "هشدار",
                        CustomMessageType.Warning, CustomMessageButtons.OK);
                    txtPackageNumber.Focus();
                    return;
                }

                packageNumber = number;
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
                    CustomMessageBox.Show(error, "هشدار", CustomMessageType.Warning, CustomMessageButtons.OK);
                    return;
                }

                DialogResult = true;
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("ذخیره انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Event


        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }// End Event

        #endregion

    }// A.End Class
}