// System
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
// Internal
using LicenseAdmin.ViewLayer.Container;
using LicenseAdmin.ViewLayer.Views.Announcement;
using LicenseAdmin.ViewLayer.Views.Customer;
using LicenseAdmin.ViewLayer.Views.Feature;
using LicenseAdmin.ViewLayer.Views.License;
using LicenseAdmin.ViewLayer.Views.Login;
using LicenseAdmin.ViewLayer.Views.Setting;
using LicenseAdmin.ViewLayer.Views.Support;
using LicenseAdmin.ViewLayer.Views.Update;
using LicenseAdmin.ViewLayer.Views.User;
using System;
using System.Windows;

namespace LicenseAdmin.ViewLayer.Views.Main
{
    /// <summary>
    /// صفحه اصلی نرم‌افزار مدیریت لایسنس.
    ///
    /// بعد از ورود موفق باز می‌شود و دو بخش دارد:
    ///   - منوی کناری (سمت راست): دکمه‌هایی برای رفتن به مشتریان، لایسنس‌ها،
    ///     تنظیمات و افزونه‌ها، پیام‌ها و پنل پشتیبان، به‌علاوه نام کاربر،
    ///     «خروج از حساب» و «خروج از برنامه».
    ///   - داشبورد: شش کارت آمار (مشتری‌ها، لایسنس‌ها، پشتیبانی تمام‌شده) و
    ///     دکمه‌های میان‌بر برای ساخت مشتری، لایسنس و پیام.
    ///
    /// هر دکمه فقط وقتی دیده می‌شود که کاربر واردشده دسترسی آن را داشته باشد
    /// (AuthenticationService.HasPermission). مثلاً کاربر «support» فقط دکمه
    /// «پنل پشتیبان» را می‌بیند.
    ///
    /// پنجره تمام‌صفحه است (WindowState = Maximized)؛ چون کادر ویندوز ندارد، اندازه‌اش به
    /// فضای کار صفحه محدود می‌شود تا نوار وظیفه پوشانده نشود. بستن برنامه با «خروج از برنامه» است.
    ///
    /// همه دکمه‌ها به پنجره‌شان وصل‌اند (مشتری، لایسنس، پشتیبان، تنظیمات سرور، افزونه‌ها، پیام‌ها و کاربران)
    /// و هر کدام با ShowDialog باز می‌شود؛ بعد از بستن، آمار داشبورد در صورت نیاز به‌روز می‌شود.
    /// </summary>
    public partial class MainWindow : Window
    {
        #region Fields

        private readonly DashboardService _dashboardService = new DashboardService();

        #endregion


        #region Constructor

        // پنجره را می‌سازد، دسترسی دکمه‌ها را اعمال می‌کند و آمار را می‌خواند
        public MainWindow()
        {
            InitializeComponent();

            // تمام‌صفحه ولی بدون پوشاندن نوار وظیفه
            MaxWidth = SystemParameters.WorkArea.Width;
            MaxHeight = SystemParameters.WorkArea.Height;

            ApplyPermissions();

            Loaded += (s, e) => LoadDashboard();
        }// End Constructor

        #endregion


        #region Initialization

        // نام و نقش کاربر را نشان می‌دهد و دکمه‌هایی را که دسترسی‌شان را ندارد پنهان می‌کند
        private void ApplyPermissions()
        {
            txtUserName.Text = AuthenticationService.CurrentUsername;

            if (AuthenticationService.CurrentRole == "SuperAdmin")
                txtUserRole.Text = "مدیر کل";
            else if (AuthenticationService.CurrentRole == "Admin")
                txtUserRole.Text = "مدیر";
            else
                txtUserRole.Text = "پشتیبان";

            bool canCustomer = AuthenticationService.HasPermission("customer.manage");
            bool canLicense = AuthenticationService.HasPermission("license.manage");
            bool canAnnouncement = AuthenticationService.HasPermission("announcement.manage");

            btnNavCustomers.Visibility = canCustomer ? Visibility.Visible : Visibility.Collapsed;
            btnNavLicenses.Visibility = canLicense ? Visibility.Visible : Visibility.Collapsed;
            btnNavSettings.Visibility = AuthenticationService.HasPermission("settings.manage") ? Visibility.Visible : Visibility.Collapsed;
            btnNavFeatures.Visibility = AuthenticationService.HasPermission("feature.manage") ? Visibility.Visible : Visibility.Collapsed;
            btnNavAnnouncements.Visibility = canAnnouncement ? Visibility.Visible : Visibility.Collapsed;
            btnNavSupport.Visibility = AuthenticationService.HasPermission("support.view") ? Visibility.Visible : Visibility.Collapsed;
            btnNavUsers.Visibility = AuthenticationService.HasPermission("user.manage") ? Visibility.Visible : Visibility.Collapsed;

            btnQuickCustomer.Visibility = canCustomer ? Visibility.Visible : Visibility.Collapsed;
            btnQuickLicense.Visibility = canLicense ? Visibility.Visible : Visibility.Collapsed;
            btnQuickAnnouncement.Visibility = canAnnouncement ? Visibility.Visible : Visibility.Collapsed;

            // آمار فقط برای کسی که به مشتری یا لایسنس دسترسی دارد
            panelDashboard.Visibility = (canCustomer || canLicense) ? Visibility.Visible : Visibility.Collapsed;
        }// End Method

        #endregion


        #region Loading Method

        // آمار داشبورد را از دیتابیس می‌خواند و در کارت‌ها می‌گذارد
        private void LoadDashboard()
        {
            if (panelDashboard.Visibility != Visibility.Visible)
                return;

            try
            {
                DashboardInfo info = _dashboardService.GetDashboardInfo();

                txtTotalCustomers.Text = info.TotalCustomers.ToString();
                txtActiveCustomers.Text = info.ActiveCustomers.ToString();
                txtInactiveCustomers.Text = info.InactiveCustomers.ToString();
                txtActiveLicenses.Text = info.ActiveLicenses.ToString();
                txtInactiveLicenses.Text = info.InactiveLicenses.ToString();
                txtExpiredSupport.Text = info.ExpiredSupportLicenses.ToString();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("خواندن آمار انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Method

        #endregion


        #region Event Handlers

        // لیست مشتریان را باز می‌کند؛ بعد از بستن، آمار داشبورد دوباره خوانده می‌شود
        private void btnNavCustomers_Click(object sender, RoutedEventArgs e)
        {
            CustomerList window = new CustomerList();
            window.Owner = this;
            window.ShowDialog();

            LoadDashboard();
        }// End Event


        // فرم مشتری جدید؛ اگر ذخیره شد آمار داشبورد به‌روز می‌شود
        private void btnQuickCustomer_Click(object sender, RoutedEventArgs e)
        {
            AddOrEditCustomer window = new AddOrEditCustomer();
            window.Owner = this;

            if (window.ShowDialog() == true)
                LoadDashboard();
        }// End Event


        // لیست لایسنس‌ها را باز می‌کند؛ بعد از بستن، آمار داشبورد دوباره خوانده می‌شود
        private void btnNavLicenses_Click(object sender, RoutedEventArgs e)
        {
            LicenseList window = new LicenseList();
            window.Owner = this;
            window.ShowDialog();

            LoadDashboard();
        }// End Event


        // فرم لایسنس جدید؛ اگر ذخیره شد آمار داشبورد به‌روز می‌شود
        private void btnQuickLicense_Click(object sender, RoutedEventArgs e)
        {
            AddOrEditLicense window = new AddOrEditLicense();
            window.Owner = this;

            if (window.ShowDialog() == true)
                LoadDashboard();
        }// End Event


        // تنظیمات سرور را باز می‌کند
        private void btnNavSettings_Click(object sender, RoutedEventArgs e)
        {
            SettingList window = new SettingList();
            window.Owner = this;
            window.ShowDialog();
        }// End Event


        // فهرست افزونه‌ها را باز می‌کند
        private void btnNavFeatures_Click(object sender, RoutedEventArgs e)
        {
            FeatureList window = new FeatureList();
            window.Owner = this;
            window.ShowDialog();
        }// End Event


        // فهرست پیام‌ها و نظرسنجی‌ها را باز می‌کند
        private void btnNavAnnouncements_Click(object sender, RoutedEventArgs e)
        {
            AnnouncementList window = new AnnouncementList();
            window.Owner = this;
            window.ShowDialog();
        }// End Event


        // مدیریت کاربران پنل را باز می‌کند
        private void btnNavUsers_Click(object sender, RoutedEventArgs e)
        {
            UserList window = new UserList();
            window.Owner = this;
            window.ShowDialog();
        }// End Event


        // تغییر رمز کاربری که وارد شده است
        private void btnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            ChangePassword window = new ChangePassword();
            window.Owner = this;
            window.ShowDialog();
        }// End Event


        // پنل پشتیبان را باز می‌کند
        private void btnNavSupport_Click(object sender, RoutedEventArgs e)
        {
            SupportPanel window = new SupportPanel();
            window.Owner = this;
            window.ShowDialog();
        }// End Event


        // فرم پیام جدید برای مشتری‌ها
        private void btnQuickAnnouncement_Click(object sender, RoutedEventArgs e)
        {
            AddOrEditAnnouncement window = new AddOrEditAnnouncement();
            window.Owner = this;
            window.ShowDialog();
        }// End Event


        // بروزرسانی نرم‌افزار (روش بروزرسانی هنوز پیاده‌سازی نشده است)
        private void btnUpdateApp_Click(object sender, RoutedEventArgs e)
        {
            var window = new AppUpdateList();
            window.Owner = this;
            window.ShowDialog();
        }// End Event


        // از حساب خارج می‌شود و پنجره ورود را دوباره باز می‌کند
        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            AuthenticationService.Logout();

            LoginWindow login = new LoginWindow();
            Application.Current.MainWindow = login;
            login.Show();

            Close();
        }// End Event


        // بستن پنجره اصلی آن را کنار ساعت می‌برد؛ در خروج از حساب واقعاً بسته می‌شود
        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            if (Application.Current.MainWindow == this)
            {
                e.Cancel = true;
                Hide();
            }

            base.OnClosing(e);
        }// End Method


        // پنجره را کنار ساعت می‌برد (خروج کامل از منوی آیکن)
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }// End Event

        #endregion

    }// A.End Class
}