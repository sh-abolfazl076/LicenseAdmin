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
    /// فرم افزودن یا ویرایش یک مشتری (فایل AddOrEditCustomer.xaml بدون تغییر مانده است).
    ///
    /// یک فرم برای دو کار:
    ///   - new AddOrEditCustomer()          -> مشتری جدید (کد مشتری خودکار نشان داده می‌شود).
    ///   - new AddOrEditCustomer(customer)  -> ویرایش مشتری موجود.
    ///
    /// «شماره بسته» همان کد پشتیبانی مشتری است که پشتیبان در پنل پشتیبان می‌زند.
    /// این فرم فقط متن‌ها را می‌خواند و به CustomerService.Save می‌دهد؛ قانون‌ها
    /// (نام لازم است، شماره بسته یکتا باشد) آنجا بررسی می‌شوند و اگر مشکلی باشد همان
    /// متن را نشان می‌دهیم.
    ///
    /// بعد از ذخیره موفق DialogResult = true می‌شود تا لیست دوباره خوانده شود.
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
                CustomMessageBox.Show("خواندن اطلاعات انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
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

        // اطلاعات فرم را برمی‌دارد و ذخیره می‌کند
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // شماره بسته اختیاری است، ولی اگر نوشته شده باید عدد باشد
            long? packageNumber = null;
            string packageText = txtPackageNumber.Text.Trim();

            if (packageText.Length > 0)
            {
                long parsed;

                if (!long.TryParse(packageText, out parsed))
                {
                    CustomMessageBox.Show("شماره بسته باید فقط عدد باشد.", "هشدار",
                        CustomMessageType.Warning, CustomMessageButtons.OK);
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
                // null یعنی ذخیره شد ، وگرنه دلیل ذخیره نشدن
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
                CustomMessageBox.Show("ذخیره‌سازی انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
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