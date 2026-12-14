// System
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.ViewLayer.Container;

namespace LicenseAdmin.ViewLayer.Views.Announcement
{
    /// <summary>
    /// فهرست پیام‌ها و نظرسنجی‌ها (جدول Announcements).
    ///
    /// مدیر برای همه مشتری‌ها یا یک مشتری پیام یا نظرسنجی می‌سازد؛ نرم‌افزار حسابداری
    /// بعد از ورود، پیام‌های فعال و نخوانده را نشان می‌دهد. پنجره از MainWindow با
    /// ShowDialog باز می‌شود و این کارها را دارد:
    ///   - جستجو (با Enter یا دکمه «جستجو») در عنوان و متن پیام.
    ///   - «پیام جدید»: AddOrEditAnnouncement را بدون ورودی باز می‌کند.
    ///   - «ویرایش» یا دوبار کلیک روی ردیف: همان فرم را با پیام انتخاب‌شده باز می‌کند.
    ///   - «غیرفعال/فعال کردن»: نمایش پیام را قطع یا وصل می‌کند (قبلش تأیید می‌گیرد).
    ///   - «نتیجه»: تعداد دیده‌شده و برای نظرسنجی شمارش هر گزینه را نشان می‌دهد.
    ///
    /// سه دکمه آخر فقط وقتی فعال‌اند که یک ردیف انتخاب شده باشد.
    /// ستون‌های رنگی (چیپ): «نوع» (پیام آبی / نظرسنجی بنفش) ، «نمایش» (تعداد نمایش در روز یا «قفل برنامه»
    /// به رنگ قرمز) و «وضعیت»: فعال (سبز) / غیرفعال (خاکستری) / هنوز شروع نشده (زرد) / تمام‌شده (قرمز).
    ///
    /// چیدمان: خود پنجره چپ‌به‌راست و محتوای داخلش راست‌به‌چپ است (قانون فرم‌های LicenseAdmin).
    /// </summary>
    public partial class AnnouncementList : Window
    {
        #region Fields

        private readonly AnnouncementService _announcementService = new AnnouncementService();

        #endregion


        #region Constructor

        public AnnouncementList()
        {
            InitializeComponent();

            Loaded += (s, e) => LoadAnnouncements();
        }// End Constructor

        #endregion


        #region Loading Method

        // پیام‌ها را با متن جستجو می‌خواند (متن خالی = همه) و در گرید می‌گذارد
        private void LoadAnnouncements()
        {
            try
            {
                var announcements = _announcementService.Search(txtSearch.Text);

                gridAnnouncements.ItemsSource = announcements;
                txtCount.Text = "تعداد: " + announcements.Count;
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("خواندن پیام‌ها انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Method

        #endregion


        #region Event Handlers

        // با Enter در کادر جستجو، جستجو انجام می‌شود
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                LoadAnnouncements();
        }// End Event


        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            LoadAnnouncements();
        }// End Event


        // جستجو را پاک می‌کند و همه را دوباره می‌خواند
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            LoadAnnouncements();
        }// End Event


        // فرم پیام جدید؛ اگر ذخیره شد لیست دوباره خوانده می‌شود
        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            AddOrEditAnnouncement window = new AddOrEditAnnouncement();
            window.Owner = this;

            if (window.ShowDialog() == true)
                LoadAnnouncements();
        }// End Event


        // فرم ویرایش برای پیام انتخاب‌شده
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            AnnouncementInfo announcement = gridAnnouncements.SelectedItem as AnnouncementInfo;

            if (announcement == null)
                return;

            AddOrEditAnnouncement window = new AddOrEditAnnouncement(announcement);
            window.Owner = this;

            if (window.ShowDialog() == true)
                LoadAnnouncements();
        }// End Event


        // دوبار کلیک روی ردیف = ویرایش (فقط اگر روی یک ردیف کلیک شده باشد)
        private void gridAnnouncements_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject source = e.OriginalSource as DependencyObject;

            while (source != null && !(source is DataGridRow))
                source = System.Windows.Media.VisualTreeHelper.GetParent(source);

            if (source == null)
                return;

            btnEdit_Click(sender, e);
        }// End Event


        // با انتخاب ردیف، دکمه‌ها فعال می‌شوند و متن دکمه وضعیت درست می‌شود
        private void gridAnnouncements_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AnnouncementInfo announcement = gridAnnouncements.SelectedItem as AnnouncementInfo;

            btnEdit.IsEnabled = announcement != null;
            btnStatus.IsEnabled = announcement != null;
            btnResults.IsEnabled = announcement != null;

            if (announcement != null)
                txtStatusButton.Text = announcement.IsActive ? "غیرفعال کردن" : "فعال کردن";
        }// End Event


        // وضعیت پیام را عوض می‌کند (فعال ↔ غیرفعال) بعد از تأیید
        private void btnStatus_Click(object sender, RoutedEventArgs e)
        {
            AnnouncementInfo announcement = gridAnnouncements.SelectedItem as AnnouncementInfo;

            if (announcement == null)
                return;

            string action = announcement.IsActive ? "غیرفعال" : "فعال";

            MessageBoxResult answer = CustomMessageBox.Show(
                "پیام «" + announcement.Title + "» " + action + " شود؟",
                "تأیید", CustomMessageType.Question, CustomMessageButtons.YesNo);

            if (answer != MessageBoxResult.Yes)
                return;

            try
            {
                _announcementService.UpdateStatus(announcement.AnnouncementId, !announcement.IsActive);
                LoadAnnouncements();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("تغییر وضعیت انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Event


        // نتیجه پیام: تعداد دیده‌شده و برای نظرسنجی شمارش هر گزینه
        private void btnResults_Click(object sender, RoutedEventArgs e)
        {
            AnnouncementInfo announcement = gridAnnouncements.SelectedItem as AnnouncementInfo;

            if (announcement == null)
                return;

            try
            {
                CustomMessageBox.Show(_announcementService.GetResultsText(announcement.AnnouncementId),
                    announcement.Title, CustomMessageType.Information, CustomMessageButtons.OK);
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("خواندن نتیجه انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Event

        #endregion

    }// A.End Class
}