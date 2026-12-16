// System
using System;
using System.Windows;
using System.Windows.Controls;

// Internal
using Accounting.DataLayer.Context;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.BusinessLayer.Utilities;
using LicenseAdmin.ViewLayer.Container;
using LicenseAdmin.ViewLayer.Views.Customer;

namespace LicenseAdmin.ViewLayer.Views.Announcement
{
    /// <summary>
    /// فرم افزودن یا ویرایش یک پیام یا نظرسنجی.
    ///
    /// یک فرم برای دو کار:
    ///   - new AddOrEditAnnouncement()               -> پیام جدید (شروع = امروز ، فعال ، برای همه ، روزی 1 بار).
    ///   - new AddOrEditAnnouncement(announcement)   -> ویرایش پیام موجود.
    ///
    /// نوع «نظرسنجی» کادر گزینه‌ها را نشان می‌دهد (هر گزینه در یک خط).
    /// مخاطب: پیش‌فرض همه مشتری‌هاست؛ «انتخاب مشتری» (CustomerList در حالت انتخاب)
    /// فقط یک مشتری را هدف می‌گیرد و «همه» دوباره به همه برمی‌گرداند.
    /// تاریخ‌ها با PersianDateBox (تقویم شمسی) گرفته می‌شوند؛ مقدارشان میلادی است.
    /// فرم دو سربرگ دارد: «محتوای پیام» و «مخاطب و نمایش»؛ خطای ذخیره سربرگ مربوط را باز می‌کند.
    ///
    /// نحوه نمایش در برنامه مشتری:
    ///   - تعداد نمایش در روز (1 تا 10): با هر بار باز شدن برنامه تا همین تعداد نشان داده می‌شود.
    ///   - قفل برنامه: کاربر فقط دکمه «خروج از برنامه» را می‌بیند. فقط برای پیام ساده است؛
    ///     با انتخاب نظرسنجی غیرفعال می‌شود و با تیک خوردنش تعداد نمایش در روز غیرفعال می‌شود
    ///     (پیام قفل‌شده همیشه نشان داده می‌شود).
    ///
    /// قانون‌ها در AnnouncementService.Save بررسی می‌شوند و اگر مشکلی باشد همان متن
    /// نشان داده می‌شود. بعد از ذخیره موفق DialogResult = true می‌شود.
    /// پیام موفقیت نشان داده نمی‌شود؛ فقط مشکل‌ها گفته می‌شوند.
    ///
    /// چیدمان: خود پنجره چپ‌به‌راست و محتوای داخلش راست‌به‌چپ است (قانون فرم‌های LicenseAdmin).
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
            FillDailyShowCount();

            Title = "پیام جدید";
            cmbType.SelectedIndex = 0;
            cmbDailyShowCount.SelectedIndex = AppConstant.AnnouncementDefaultDailyShowCount - 1;
            dpStartDate.SelectedDate = DateTime.Today;
        }// End Constructor


        // حالت ویرایش
        public AddOrEditAnnouncement(AnnouncementInfo announcement)
        {
            InitializeComponent();
            FillDailyShowCount();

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

            // اگر عدد ذخیره‌شده از بازه بیرون بود (دستی در دیتابیس) به نزدیک‌ترین مقدار می‌رود
            int count = Math.Max(1, Math.Min(announcement.DailyShowCount, AppConstant.AnnouncementMaxDailyShowCount));
            cmbDailyShowCount.SelectedIndex = count - 1;
            chkLocked.IsChecked = announcement.IsLocked;
        }// End Constructor

        #endregion


        #region Initialization

        // گزینه‌های «تعداد نمایش در روز»: 1 تا بیشترین مقدار
        private void FillDailyShowCount()
        {
            for (int i = 1; i <= AppConstant.AnnouncementMaxDailyShowCount; i++)
                cmbDailyShowCount.Items.Add(i + " بار در روز");
        }// End Method

        #endregion


        #region Event Handlers

        // کادر گزینه‌ها فقط برای نظرسنجی دیده می‌شود؛ نظرسنجی قفل نمی‌شود
        private void cmbType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool isSurvey = cmbType.SelectedIndex == 1;

            panelOptions.Visibility = isSurvey ? Visibility.Visible : Visibility.Collapsed;

            if (chkLocked == null)
                return;

            if (isSurvey)
                chkLocked.IsChecked = false;

            chkLocked.IsEnabled = !isSurvey;
        }// End Event


        // با قفل شدن برنامه، تعداد نمایش در روز بی‌معنی است (پیام همیشه نشان داده می‌شود)
        private void chkLocked_Changed(object sender, RoutedEventArgs e)
        {
            if (cmbDailyShowCount == null)
                return;

            cmbDailyShowCount.IsEnabled = chkLocked.IsChecked != true;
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
                tabMain.SelectedIndex = 1;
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
                IsActive = chkActive.IsChecked == true,
                DailyShowCount = cmbDailyShowCount.SelectedIndex + 1,
                IsLocked = chkLocked.IsChecked == true
            };

            try
            {
                // null یعنی ذخیره شد ، وگرنه دلیل ذخیره نشدن
                string error = _announcementService.Save(info);

                if (error != null)
                {
                    // عنوان و گزینه‌ها در سربرگ اول‌اند ؛ مخاطب و تاریخ در سربرگ دوم ؛ تعداد نمایش و قفل در سربرگ سوم
                    if (error.Contains("عنوان") || error.Contains("گزینه"))
                        tabMain.SelectedIndex = 0;
                    else if (error.Contains("تاریخ") || error.Contains("مشتری"))
                        tabMain.SelectedIndex = 1;
                    else if (error.Contains("تعداد") || error.Contains("قفل"))
                        tabMain.SelectedIndex = 2;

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