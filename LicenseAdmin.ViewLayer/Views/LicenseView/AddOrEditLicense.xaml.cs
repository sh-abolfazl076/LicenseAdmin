// System
using System;
using System.Windows;
using System.Windows.Controls;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.BusinessLayer.Utilities;
using LicenseAdmin.ViewLayer.Container;
using LicenseAdmin.ViewLayer.Views.CustomerView;

namespace LicenseAdmin.ViewLayer.Views.LicenseView
{
    /// <summary>
    /// فرم افزودن یا ویرایش یک لایسنس (جایگزین CreateLicense و LicenseDetails قدیمی).
    ///
    /// یک فرم برای دو کار:
    ///   - new AddOrEditLicense()         -> لایسنس جدید: مشتری را با «انتخاب مشتری» (پنجره
    ///                                       CustomerList در حالت انتخاب) برمی‌دارد و سریال خودکار می‌سازد.
    ///   - new AddOrEditLicense(license)  -> ویرایش: مشتری و سریال ثابت‌اند و فقط تاریخ‌ها،
    ///                                       سقف دستگاه و پشتیبانی عوض می‌شوند.
    ///
    /// تاریخ‌ها با DatePicker (میلادی) گرفته می‌شوند و زیر هر کدام معادل شمسی‌اش نشان داده می‌شود.
    /// بخش پشتیبانی اختیاری است؛ تاریخ پایان خالی یعنی مشتری پشتیبانی ندارد.
    ///
    /// این فرم فقط فیلدها را می‌خواند و به LicenseService.Save می‌دهد؛ قانون‌ها آنجا بررسی
    /// می‌شوند و اگر مشکلی باشد همان متن نشان داده می‌شود.
    /// بعد از ذخیره موفق DialogResult = true می‌شود. پیام موفقیت نشان داده نمی‌شود.
    /// </summary>
    public partial class AddOrEditLicense : Window
    {
        #region Fields

        private readonly LicenseService _licenseService = new LicenseService();

        // لایسنس در حال ویرایش (در حالت افزودن null است)
        private readonly LicenseInfo _license;

        // مشتری انتخاب‌شده در حالت افزودن
        private CustomerInfo _customer;

        #endregion


        #region Constructor

        // حالت افزودن
        public AddOrEditLicense()
        {
            InitializeComponent();

            Title = "لایسنس جدید";

            txtLicenseKey.Text = LicenseKeyGenerator.Generate();
            dpStartDate.SelectedDate = DateTime.Today;
        }// End Constructor


        // حالت ویرایش
        public AddOrEditLicense(LicenseInfo license)
        {
            InitializeComponent();

            _license = license;
            Title = "ویرایش لایسنس";
            txtSubTitle.Text = "مشتری و سریال قابل تغییر نیستند";

            // مشتری و سریال ثابت‌اند
            txtCustomer.Text = license.CustomerCode + " - " + license.CustomerName;
            txtLicenseKey.Text = license.LicenseKey;
            btnSelectCustomer.Visibility = Visibility.Collapsed;
            btnGenerateKey.Visibility = Visibility.Collapsed;

            dpStartDate.SelectedDate = license.StartDate;
            dpExpirationDate.SelectedDate = license.ExpirationDate;

            chkUnlimited.IsChecked = license.IsUnlimitedDevices;
            txtMaxDevices.Text = license.MaxDevices.HasValue ? license.MaxDevices.Value.ToString() : string.Empty;
            txtTransferLimit.Text = license.TransferLimit.HasValue ? license.TransferLimit.Value.ToString() : string.Empty;

            txtSupportPlan.Text = license.SupportPlanName;
            dpSupportStart.SelectedDate = license.SupportStartDate;
            dpSupportEnd.SelectedDate = license.SupportEndDate;
        }// End Constructor

        #endregion


        #region Event Handlers

        // پنجره انتخاب مشتری (فقط مشتری‌های فعال) را باز می‌کند
        private void btnSelectCustomer_Click(object sender, RoutedEventArgs e)
        {
            CustomerList window = new CustomerList(true);
            window.Owner = this;

            if (window.ShowDialog() == true && window.SelectedCustomer != null)
            {
                _customer = window.SelectedCustomer;
                txtCustomer.Text = _customer.CustomerCode + " - " + _customer.FullName;
            }
        }// End Event


        // سریال تازه می‌سازد (فقط در حالت افزودن)
        private void btnGenerateKey_Click(object sender, RoutedEventArgs e)
        {
            txtLicenseKey.Text = LicenseKeyGenerator.Generate();
        }// End Event


        // با تیک «نامحدود» کادر سقف دستگاه غیرفعال و خالی می‌شود
        private void chkUnlimited_Changed(object sender, RoutedEventArgs e)
        {
            bool unlimited = chkUnlimited.IsChecked == true;

            txtMaxDevices.IsEnabled = !unlimited;

            if (unlimited)
                txtMaxDevices.Clear();
        }// End Event


        // با عوض شدن هر تاریخ، معادل شمسی همه‌ی تاریخ‌ها زیرشان نوشته می‌شود
        private void datePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            txtStartDatePersian.Text = PersianHelper.ToPersian(dpStartDate.SelectedDate);
            txtExpirationDatePersian.Text = PersianHelper.ToPersian(dpExpirationDate.SelectedDate);
            txtSupportStartPersian.Text = PersianHelper.ToPersian(dpSupportStart.SelectedDate);
            txtSupportEndPersian.Text = PersianHelper.ToPersian(dpSupportEnd.SelectedDate);
        }// End Event


        // اطلاعات فرم را برمی‌دارد و ذخیره می‌کند
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // سقف دستگاه و سقف انتقال اگر نوشته شده باشند باید عدد باشند
            int? maxDevices = null;
            int? transferLimit = null;
            int parsed;

            if (chkUnlimited.IsChecked != true && txtMaxDevices.Text.Trim().Length > 0)
            {
                if (!int.TryParse(txtMaxDevices.Text.Trim(), out parsed))
                {
                    CustomMessageBox.Show("سقف دستگاه باید فقط عدد باشد.", "هشدار",
                        CustomMessageType.Warning, CustomMessageButtons.OK);
                    txtMaxDevices.Focus();
                    return;
                }

                maxDevices = parsed;
            }

            if (txtTransferLimit.Text.Trim().Length > 0)
            {
                if (!int.TryParse(txtTransferLimit.Text.Trim(), out parsed))
                {
                    CustomMessageBox.Show("سقف انتقال باید فقط عدد باشد.", "هشدار",
                        CustomMessageType.Warning, CustomMessageButtons.OK);
                    txtTransferLimit.Focus();
                    return;
                }

                transferLimit = parsed;
            }

            LicenseInfo info = new LicenseInfo
            {
                LicenseId = _license == null ? 0 : _license.LicenseId,
                CustomerId = _customer == null ? 0 : _customer.CustomerId,
                LicenseKey = txtLicenseKey.Text.Trim(),
                StartDate = dpStartDate.SelectedDate,
                ExpirationDate = dpExpirationDate.SelectedDate,
                IsUnlimitedDevices = chkUnlimited.IsChecked == true,
                MaxDevices = maxDevices,
                TransferLimit = transferLimit,
                SupportPlanName = txtSupportPlan.Text.Trim(),
                SupportStartDate = dpSupportStart.SelectedDate,
                SupportEndDate = dpSupportEnd.SelectedDate
            };

            try
            {
                // null یعنی ذخیره شد ، وگرنه دلیل ذخیره نشدن
                string error = _licenseService.Save(info);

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