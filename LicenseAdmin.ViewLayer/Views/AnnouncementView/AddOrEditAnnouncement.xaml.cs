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
using Accounting.DataLayer.Context;

namespace LicenseAdmin.ViewLayer.Views.AnnouncementView
{
    /// <summary>
    /// فرم افزودن یا ویرایش یک پیام یا نظرسنجی.
    ///
    /// یک فرم برای دو کار:
    ///   - new AddOrEditAnnouncement()               -> پیام جدید (شروع = امروز ، فعال ، برای همه).
    ///   - new AddOrEditAnnouncement(announcement)   -> ویرایش پیام موجود.
    ///
    /// نوع «نظرسنجی» کادر گزینه‌ها را نشان می‌دهد (هر گزینه در یک خط).
    /// مخاطب: پیش‌فرض همه مشتری‌هاست؛ «انتخاب مشتری» (CustomerList در حالت انتخاب)
    /// فقط یک مشتری را هدف می‌گیرد و «همه» دوباره به همه برمی‌گرداند.
    /// تاریخ‌ها با DatePicker (میلادی) گرفته می‌شوند و زیر هر کدام معادل شمسی‌اش نشان داده می‌شود.
    ///
    /// قانون‌ها در AnnouncementService.Save بررسی می‌شوند و اگر مشکلی باشد همان متن
    /// نشان داده می‌شود. بعد از ذخیره موفق DialogResult = true می‌شود.
    /// پیام موفقیت نشان داده نمی‌شود؛ فقط مشکل‌ها گفته می‌شوند.
    /// </summary>
    public partial class AddOrEditAnnouncement : Window
    {
        #region Fields

        private readonly AnnouncementService _announcementService = new AnnouncementService();

        // پیام در حال ویرایش (در حالت افزودن null است)
        private readonly AnnouncementInfo _announcement;

        // مشتری هدف (null = همه مشتری‌ها)
        private int? _customerId;

        #endregion


        #region Constructor

        // حالت افزودن
        public AddOrEditAnnouncement()
        {
            InitializeComponent();

            Title = "پیام جدید";
            cmbType.SelectedIndex = 0;
            dpStartDate.SelectedDate = DateTime.Today;
        }// End Constructor


        // حالت ویرایش
        public AddOrEditAnnouncement(AnnouncementInfo announcement)
        {
            InitializeComponent();

            _announcement = announcement;
            _customerId = announcement.CustomerId;
            Title = "ویرایش پیام";

            txtTitle.Text = announcement.Title;
            txtBody.Text = announcement.Body;
            cmbType.SelectedIndex = announcement.AnnouncementType == AppConstant.AnnouncementSurvey ? 1 : 0;
            txtOptions.Text = (announcement.SurveyOptions ?? string.Empty).Replace("|", Environment.NewLine);
            txtCustomer.Text = announcement.CustomerName;
            dpStartDate.SelectedDate = announcement.StartDate;
            dpEndDate.SelectedDate = announcement.EndDate;
            chkActive.IsChecked = announcement.IsActive;
        }// End Constructor

        #endregion


        #region Event Handlers

        // کادر گزینه‌ها فقط برای نظرسنجی دیده می‌شود
        private void cmbType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            panelOptions.Visibility = cmbType.SelectedIndex == 1 ? Visibility.Visible : Visibility.Collapsed;
        }// End Event


        // با تغییر تاریخ، معادل شمسی زیرش نشان داده می‌شود
        private void datePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            txtStartDatePersian.Text = PersianHelper.ToPersian(dpStartDate.SelectedDate);
            txtEndDatePersian.Text = PersianHelper.ToPersian(dpEndDate.SelectedDate);
        }// End Event


        // مشتری هدف را از فهرست مشتری‌های فعال انتخاب می‌کند
        private void btnSelectCustomer_Click(object sender, RoutedEventArgs e)
        {
            CustomerList window = new CustomerList(true);
            window.Owner = this;

            if (window.ShowDialog() == true && window.SelectedCustomer != null)
            {
                _customerId = window.SelectedCustomer.CustomerId;
                txtCustomer.Text = window.SelectedCustomer.FullName;
            }
        }// End Event


        // پیام دوباره برای همه مشتری‌ها می‌شود
        private void btnAllCustomers_Click(object sender, RoutedEventArgs e)
        {
            _customerId = null;
            txtCustomer.Text = "همه مشتری‌ها";
        }// End Event


        // اطلاعات فرم را برمی‌دارد و ذخیره می‌کند
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!dpStartDate.SelectedDate.HasValue)
            {
                CustomMessageBox.Show("تاریخ شروع نمایش را انتخاب کنید.", "هشدار",
                    CustomMessageType.Warning, CustomMessageButtons.OK);
                return;
            }

            AnnouncementInfo info = new AnnouncementInfo
            {
                AnnouncementId = _announcement == null ? 0 : _announcement.AnnouncementId,
                Title = txtTitle.Text.Trim(),
                Body = txtBody.Text.Trim(),
                AnnouncementType = cmbType.SelectedIndex == 1 ? AppConstant.AnnouncementSurvey : AppConstant.AnnouncementMessage,
                SurveyOptions = txtOptions.Text,
                CustomerId = _customerId,
                StartDate = dpStartDate.SelectedDate.Value,
                EndDate = dpEndDate.SelectedDate,
                IsActive = chkActive.IsChecked == true
            };

            try
            {
                // null یعنی ذخیره شد ، وگرنه دلیل ذخیره نشدن
                string error = _announcementService.Save(info);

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