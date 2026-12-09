// System
using System;
using System.Windows;
using System.Windows.Input;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.ViewLayer.Container;
using LicenseAdmin.ViewLayer.Views.LoginView;

namespace LicenseAdmin.ViewLayer.Views.MainView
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
    /// توجه: پنجره‌های مشتری، لایسنس، تنظیمات، پیام و پشتیبان در مراحل بعد داده
    /// می‌شوند. تا آن موقع دکمه‌هایشان فقط پیام «در مرحله بعد اضافه می‌شود» نشان
    /// می‌دهند (متد ShowNotReady). با رسیدن هر پنجره، همان خط عوض می‌شود.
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
            btnNavAnnouncements.Visibility = canAnnouncement ? Visibility.Visible : Visibility.Collapsed;
            btnNavSupport.Visibility = AuthenticationService.HasPermission("support.view") ? Visibility.Visible : Visibility.Collapsed;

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

        // با کشیدن پنجره آن را جابه‌جا می‌کند
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }// End Event


        private void btnNavDashboard_Click(object sender, RoutedEventArgs e)
        {
            LoadDashboard();
        }// End Event


        private void btnNavCustomers_Click(object sender, RoutedEventArgs e)
        {
            ShowNotReady(); // مرحله بعد: CustomerList
        }// End Event


        private void btnNavLicenses_Click(object sender, RoutedEventArgs e)
        {
            ShowNotReady(); // مرحله بعد: LicenseList
        }// End Event


        private void btnNavSettings_Click(object sender, RoutedEventArgs e)
        {
            ShowNotReady(); // مرحله بعد: SettingList
        }// End Event


        private void btnNavAnnouncements_Click(object sender, RoutedEventArgs e)
        {
            ShowNotReady(); // مرحله بعد: AnnouncementList
        }// End Event


        private void btnNavSupport_Click(object sender, RoutedEventArgs e)
        {
            ShowNotReady(); // مرحله بعد: SupportPanel
        }// End Event


        private void btnQuickCustomer_Click(object sender, RoutedEventArgs e)
        {
            ShowNotReady(); // مرحله بعد: AddOrEditCustomer
        }// End Event


        private void btnQuickLicense_Click(object sender, RoutedEventArgs e)
        {
            ShowNotReady(); // مرحله بعد: AddOrEditLicense
        }// End Event


        private void btnQuickAnnouncement_Click(object sender, RoutedEventArgs e)
        {
            ShowNotReady(); // مرحله بعد: AddOrEditAnnouncement
        }// End Event


        // از حساب خارج می‌شود و پنجره ورود را دوباره باز می‌کند
        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            AuthenticationService.Logout();

            Login login = new Login();
            Application.Current.MainWindow = login;
            login.Show();

            Close();
        }// End Event


        // از کل برنامه خارج می‌شود
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }// End Event

        #endregion


        #region Helper Methods

        // جایگزین موقت دکمه‌هایی که پنجره‌شان هنوز داده نشده است
        private void ShowNotReady()
        {
            CustomMessageBox.Show("این بخش در مرحله بعد اضافه می‌شود.", "اطلاعات",
                CustomMessageType.Information, CustomMessageButtons.OK);
        }// End Method

        #endregion

    }// A.End Class
}