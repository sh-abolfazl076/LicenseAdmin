// System
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

// Internal
using Accounting.DataLayer.Context;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.BusinessLayer.Utilities;
using LicenseAdmin.ViewLayer.Container;

namespace LicenseAdmin.ViewLayer.Views.SupportView
{
    /// <summary>
    /// پنل پشتیبان: با «شماره بسته» مشتری وضعیت لایسنس و پشتیبانی او را نشان می‌دهد.
    ///
    /// کاربر support (و هر کاربری که دسترسی support.view دارد) شماره بسته را می‌زند و می‌بیند:
    ///   - اطلاعات مشتری (نام، کد، موبایل، تلفن).
    ///   - یک نتیجه‌گیری رنگی:
    ///       سبز    = لایسنس فعال است و پشتیبانی دارد -> پشتیبانی بدهید.
    ///       نارنجی = لایسنس فعال است ولی پشتیبانی تمام شده یا ندارد -> خودتان تصمیم بگیرید.
    ///       قرمز   = مشتری غیرفعال است، لایسنس ندارد یا لایسنسش فعال نیست
    ///                (قفل‌شده، منقضی، شروع نشده) -> پشتیبانی داده نشود.
    ///   - جدول همه‌ی لایسنس‌های مشتری با اعتبار و وضعیت پشتیبانی هر کدام.
    ///
    /// «لایسنس مرجع» برای نتیجه‌گیری، اولین لایسنس قابل‌استفاده (و اگر نبود جدیدترین لایسنس) است.
    /// این پنجره فقط‌خواندنی است و چیزی را عوض نمی‌کند.
    /// </summary>
    public partial class SupportPanel : Window
    {
        #region Fields

        private readonly CustomerService _customerService = new CustomerService();
        private readonly LicenseService _licenseService = new LicenseService();

        #endregion


        #region Constructor

        // پنجره را می‌سازد و مکان‌نما را روی شماره بسته می‌گذارد
        public SupportPanel()
        {
            InitializeComponent();

            Loaded += (s, e) => txtPackage.Focus();
        }// End Constructor

        #endregion


        #region Loading Method

        // مشتری و لایسنس‌هایش را با شماره بسته می‌خواند و نتیجه را نشان می‌دهد
        private void LoadPackage()
        {
            long packageNumber;

            if (!long.TryParse(txtPackage.Text.Trim(), out packageNumber) || packageNumber <= 0)
            {
                CustomMessageBox.Show("شماره بسته را فقط به‌صورت عدد بنویسید.", "هشدار",
                    CustomMessageType.Warning, CustomMessageButtons.OK);
                txtPackage.Focus();
                return;
            }

            try
            {
                CustomerInfo customer = _customerService.GetByPackageNumber(packageNumber);

                if (customer == null)
                {
                    panelResult.Visibility = Visibility.Collapsed;
                    gridLicenses.ItemsSource = null;

                    CustomMessageBox.Show("مشتری‌ای با این شماره بسته پیدا نشد.", "هشدار",
                        CustomMessageType.Warning, CustomMessageButtons.OK);
                    txtPackage.SelectAll();
                    return;
                }

                var licenses = _licenseService.GetByPackageNumber(packageNumber);

                foreach (LicenseInfo license in licenses)
                {
                    license.StartDateText = PersianHelper.ToPersian(license.StartDate);
                    license.ExpirationDateText = PersianHelper.ToPersian(license.ExpirationDate);
                    license.SupportEndDateText = PersianHelper.ToPersian(license.SupportEndDate);
                }

                txtCustomerName.Text = customer.FullName;
                txtCustomerCode.Text = customer.CustomerCode;
                txtMobile.Text = customer.Mobile;
                txtPhone.Text = customer.Phone;
                gridLicenses.ItemsSource = licenses;

                // لایسنس مرجع: اولین قابل‌استفاده، وگرنه جدیدترین
                LicenseInfo main = licenses.FirstOrDefault(x => x.IsUsable) ?? licenses.FirstOrDefault();

                string verdict;
                string support = string.Empty;
                string level;   // ok / warning / bad

                if (!customer.IsActive)
                {
                    verdict = "مشتری غیرفعال است؛ پشتیبانی داده نشود.";
                    level = "bad";
                }
                else if (main == null)
                {
                    verdict = "این مشتری لایسنس ندارد؛ پشتیبانی داده نشود.";
                    level = "bad";
                }
                else if (!main.IsUsable)
                {
                    verdict = "لایسنس فعال نیست (" + main.ValidityText + ")؛ پشتیبانی داده نشود.";
                    level = "bad";
                }
                else if (main.SupportStatus == AppConstant.SupportActive)
                {
                    verdict = "لایسنس فعال است؛ پشتیبانی داده شود.";
                    support = "پشتیبانی تا " + main.SupportEndDateText;
                    level = "ok";
                }
                else if (main.SupportStatus == AppConstant.SupportExpired)
                {
                    verdict = "لایسنس فعال است ولی پشتیبانی تمام شده است.";
                    support = "پشتیبانی در تاریخ " + main.SupportEndDateText + " تمام شده است.";
                    level = "warning";
                }
                else
                {
                    verdict = "لایسنس فعال است ولی این مشتری طرح پشتیبانی ندارد.";
                    level = "warning";
                }

                if (main != null && !string.IsNullOrWhiteSpace(main.SupportPlanName) && support.Length > 0)
                    support += " (" + main.SupportPlanName + ")";

                // رنگ کادر نتیجه‌گیری
                string brushName = level == "ok" ? "Success" : (level == "warning" ? "Warning" : "Danger");

                bdVerdict.Background = (Brush)FindResource(brushName + "SoftBrush");
                bdVerdict.BorderBrush = (Brush)FindResource(brushName + "Brush");
                txtVerdict.Foreground = (Brush)FindResource(brushName + "Brush");
                txtVerdict.Text = verdict;
                txtSupport.Text = support;
                txtSupport.Visibility = support.Length > 0 ? Visibility.Visible : Visibility.Collapsed;

                panelResult.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("خواندن اطلاعات انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Method

        #endregion


        #region Event Handlers

        // با Enter در کادر شماره بسته، جستجو انجام می‌شود
        private void txtPackage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                LoadPackage();
        }// End Event


        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            LoadPackage();
        }// End Event

        #endregion

    }// A.End Class
}