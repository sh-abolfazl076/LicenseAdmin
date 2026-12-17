// System
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MaterialDesignThemes.Wpf;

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
    ///   - جستجوی زنده در عنوان و متن پیام ، و فیلتر با چیپ‌ها.
    ///   - میانبرها: Ctrl+N ، Ctrl+F ، F5 ، Esc.
    ///   - «پیام جدید»: AddOrEditAnnouncement را بدون ورودی باز می‌کند.
    ///   - «ویرایش» یا دوبار کلیک روی ردیف: همان فرم را با پیام انتخاب‌شده باز می‌کند.
    ///   - «غیرفعال/فعال کردن»: نمایش پیام را قطع یا وصل می‌کند (قبلش تأیید می‌گیرد).
    ///   - «نتیجه»: تعداد دیده‌شده و برای نظرسنجی شمارش هر گزینه را نشان می‌دهد.
    ///   - «حذف» (یا کلید Delete): پیام یا نظرسنجی را همراه با جواب‌هایش برای همیشه پاک می‌کند (قبلش تأیید می‌گیرد).
    ///
    /// چهار دکمه آخر فقط وقتی فعال‌اند که یک ردیف انتخاب شده باشد.
    /// ستون‌های رنگی (چیپ): «نوع» (پیام آبی / نظرسنجی بنفش) ، «نمایش» (تعداد نمایش در روز یا «قفل برنامه»
    /// به رنگ قرمز) و «وضعیت»: فعال (سبز) / غیرفعال (خاکستری) / هنوز شروع نشده (زرد) / تمام‌شده (قرمز).
    ///
    /// چیدمان: خود پنجره چپ‌به‌راست و محتوای داخلش راست‌به‌چپ است (قانون فرم‌های LicenseAdmin).
    /// </summary>
    public partial class AnnouncementList : Window
    {
        #region Fields

        private readonly AnnouncementService _announcementService = new AnnouncementService();

        // همه‌ی پیام‌ها ؛ جستجو و فیلتر روی همین لیست انجام می‌شود
        private List<AnnouncementInfo> _allAnnouncements = new List<AnnouncementInfo>();

        #endregion


        #region Constructor

        public AnnouncementList()
        {
            InitializeComponent();
        }// End Constructor

        #endregion


        #region Filters Methods

        // جستجو و چیپ انتخاب‌شده را روی لیست اعمال می‌کند
        private void ApplyFilter()
        {
            AnnouncementInfo current = gridAnnouncements.SelectedItem as AnnouncementInfo;
            string text = txtSearch.Text.Trim();

            List<AnnouncementInfo> visible = _allAnnouncements.Where(a =>
                (Contains(a.Title, text) || Contains(a.Body, text))
                && (rbShowing.IsChecked != true || a.IsShowing)
                && (rbInactive.IsChecked != true || !a.IsActive)
                && (rbUpcoming.IsChecked != true || a.StatusText == "هنوز شروع نشده")
                && (rbEnded.IsChecked != true || a.StatusText == "تمام‌شده")
                && (rbSurvey.IsChecked != true || a.TypeText == "نظرسنجی"))
                .ToList();

            gridAnnouncements.ItemsSource = visible;

            // ردیف قبلی دوباره انتخاب می‌شود
            if (current != null)
                gridAnnouncements.SelectedItem = visible.FirstOrDefault(a => a.AnnouncementId == current.AnnouncementId);

            txtCount.Text = visible.Count.ToString();
            pnlEmpty.Visibility = visible.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }// End Method

        #endregion


        #region Loading Method

        // همه‌ی پیام‌ها را می‌خواند و آمار و جدول را پر می‌کند
        private void LoadAnnouncements()
        {
            try
            {
                _allAnnouncements = _announcementService.Search(string.Empty);

                txtTotalCount.Text = _allAnnouncements.Count.ToString();
                txtShowingCount.Text = _allAnnouncements.Count(a => a.IsShowing).ToString();
                txtSurveyCount.Text = _allAnnouncements.Count(a => a.TypeText == "نظرسنجی").ToString();
                txtLockCount.Text = _allAnnouncements.Count(a => a.IsLocked).ToString();

                ApplyFilter();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("خواندن پیام‌ها انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Method

        #endregion


        #region Event Handlers

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadAnnouncements();
        }// End Event


        // میانبرهای صفحه‌کلید
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            bool ctrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;

            if (e.Key == Key.Escape)
            {
                if (txtSearch.Text.Length > 0)
                    txtSearch.Clear();
                else
                    Close();
            }
            else if (e.Key == Key.F5)
                LoadAnnouncements();
            else if (e.Key == Key.Delete && gridAnnouncements.IsKeyboardFocusWithin)
                btnDelete_Click(sender, e);
            else if (ctrl && e.Key == Key.N)
                btnNew_Click(sender, e);
            else if (ctrl && e.Key == Key.F)
                txtSearch.Focus();
            else
                return;

            e.Handled = true;
        }// End Event


        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }// End Event


        private void btnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            txtSearch.Focus();
        }// End Event


        private void rbFilter_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilter();
        }// End Event


        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadAnnouncements();
        }// End Event


        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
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
                source = VisualTreeHelper.GetParent(source);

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
            btnDelete.IsEnabled = announcement != null;

            bool activate = announcement != null && !announcement.IsActive;
            txtStatusButton.Text = activate ? "فعال کردن" : "غیرفعال کردن";
            iconStatus.Kind = activate ? PackIconKind.LockOpenOutline : PackIconKind.LockOutline;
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


        // پیام انتخاب‌شده را بعد از تأیید همراه با جواب‌هایش حذف می‌کند
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            AnnouncementInfo announcement = gridAnnouncements.SelectedItem as AnnouncementInfo;

            if (announcement == null)
                return;

            string question = "«" + announcement.Title + "» برای همیشه حذف شود؟";

            if (announcement.AnswerCount > 0)
                question += Environment.NewLine + Environment.NewLine
                    + "این پیام " + announcement.AnswerCount + " جواب یا «دیده شد» ثبت‌شده دارد که همراهش پاک می‌شود.";

            question += Environment.NewLine + "اگر فقط می‌خواهید نمایش آن قطع شود، «غیرفعال کردن» را بزنید.";

            MessageBoxResult answer = CustomMessageBox.Show(question,
                "تأیید حذف", CustomMessageType.Warning, CustomMessageButtons.YesNo);

            if (answer != MessageBoxResult.Yes)
                return;

            try
            {
                string problem = _announcementService.Delete(announcement.AnnouncementId);

                if (problem != null)
                    CustomMessageBox.Show(problem, "حذف انجام نشد", CustomMessageType.Warning, CustomMessageButtons.OK);

                LoadAnnouncements();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("حذف انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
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


        #region Helper Methods

        // متن خالی با همه‌چیز جور است ؛ حروف بزرگ و کوچک فرقی ندارد
        private static bool Contains(string value, string text)
        {
            return (value ?? string.Empty).IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
        }// End Method

        #endregion

    }// A.End Class
}