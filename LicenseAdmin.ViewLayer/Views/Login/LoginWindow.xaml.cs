// System
using System;
using System.Windows;
using System.Windows.Input;

// Internal
using LicenseAdmin.ViewLayer.Container;
using LicenseAdmin.ViewLayer.Views.Main;
using LicenseAdmin.ViewLayer.Views.Setting;
using LicenseAdmin.BusinessLayer.Services;

namespace LicenseAdmin.ViewLayer.Views.Login
{
    /// <summary>
    /// © 2025-2026 Abolfazl SH.M - All Rights Reserved | Unauthorized sale or distribution prohibited
    ///
    /// پنجرهٔ ورود به نرم‌افزار مدیریت لایسنس (LicenseAdmin).
    ///
    /// فایل Login.xaml بدون تغییر مانده؛ فقط منطق ورود این فایل عوض شده است:
    /// نام کاربری و رمز به AuthenticationService (لایه Business) داده می‌شوند و آن
    /// با جدول AdminUsers (از راه AdminUserRepo) بررسی‌شان می‌کند. اگر ورود رد شود،
    /// همان دلیلی که AuthenticationService برمی‌گرداند نشان داده می‌شود.
    ///
    /// روند کار:
    ///   1) کاربر نام کاربری و رمز را می‌نویسد و «ورود» یا Enter را می‌زند.
    ///   2) اگر یکی از دو فیلد خالی باشد هشدار می‌دهد.
    ///   3) اگر ورود رد شود، دلیل را نشان می‌دهد و رمز را پاک می‌کند.
    ///   4) اگر درست باشد، MainWindow باز و این پنجره بسته می‌شود.
    ///
    /// چون پنجره کادر ویندوز ندارد: با کشیدن آن جابه‌جا می‌شود و دکمه بستن،
    /// دکمه «خروج» و کلید Esc کل برنامه را می‌بندند.
    /// </summary>
    public partial class LoginWindow : Window
    {
        #region Fields

        // سرویس بررسی نام کاربری و رمز عبور
        private readonly AuthenticationService _authenticationService;

        #endregion

        #region Constructor

        // پنجره را می‌سازد و مکان‌نما را روی نام کاربری می‌گذارد
        public LoginWindow()
        {
            InitializeComponent();

            _authenticationService = new AuthenticationService();

            Loaded += (s, e) => txtUsername.Focus();
        }// End Constructor

        #endregion

        #region Event Handlers

        // با کشیدن پنجره آن را جابه‌جا می‌کند
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }// End Event


        // Enter = ورود ، Esc = خروج از برنامه
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;
                btnLogin_Click(sender, e);
            }
            else if (e.Key == Key.Escape)
            {
                e.Handled = true;
                btnExit_Click(sender, e);
            }
        }// End Event


        // ورودی‌ها را بررسی می‌کند و در صورت درست بودن پنجرهٔ اصلی را باز می‌کند
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            if (username.Length == 0 || password.Length == 0)
            {
                CustomMessageBox.Show("نام کاربری و رمز عبور را وارد کنید.", "اطلاعات ناقص",
                    CustomMessageType.Warning, CustomMessageButtons.OK);
                return;
            }

            string error;

            try
            {
                error = _authenticationService.Login(username, password);
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("ارتباط با دیتابیس برقرار نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
                return;
            }

            if (error != null)
            {
                CustomMessageBox.Show(error, "ورود ناموفق", CustomMessageType.Warning, CustomMessageButtons.OK);

                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            MainWindow mainWindow = new MainWindow();

            // پنجرهٔ اصلی برنامه می‌شود تا با بسته شدن پنجرهٔ ورود، برنامه بسته نشود
            Application.Current.MainWindow = mainWindow;

            mainWindow.Show();
            Close();
        }// End Event


        // فقط بعد از تأیید مدیر کل، فرم اتصال باز می‌شود
        private void btnConnection_Click(object sender, RoutedEventArgs e)
        {
            if (new AdminCheck { Owner = this }.ShowDialog() != true) return;

            new Connection { Owner = this, WindowStartupLocation = WindowStartupLocation.CenterOwner }.ShowDialog();
        }// End Event


        // از کل برنامه خارج می‌شود
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }// End Event

        #endregion

    }// A.End Class
}