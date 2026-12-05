// System
using System.Windows;
using System.Windows.Input;

// Internal
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.ViewLayer.Views.MainView;

namespace LicenseAdmin.ViewLayer.Views.LoginView
{
    /// <summary>
    /// © 2025-2026 Abolfazl SH.M - All Rights Reserved | Unauthorized sale or distribution prohibited
    ///
    /// پنجرهٔ ورود به نرم‌افزار مدیریت لایسنس (LicenseAdmin).
    ///
    /// این پنجره اولین صفحه‌ای است که بعد از اجرای برنامه نمایش داده می‌شود. ظاهر آن
    /// مثل پنجرهٔ ورود نرم‌افزار حسابداری است: بدون کادر ویندوز، با گوشه‌های گرد،
    /// پنل برند در سمت چپ و فرم ورود در سمت راست.
    ///
    /// مسئولیت این کلاس فقط گرفتن نام کاربری و رمز عبور و نمایش نتیجه است.
    /// بررسی نام کاربری و رمز در این کلاس انجام نمی‌شود و به
    /// AuthenticationService در BusinessLayer سپرده شده است (معماری سه‌لایه).
    ///
    /// روند کار:
    ///   1) کاربر نام کاربری و رمز را وارد می‌کند و دکمهٔ «ورود» یا Enter را می‌زند.
    ///   2) اگر یکی از دو فیلد خالی باشد، پیام هشدار نمایش داده می‌شود.
    ///   3) اگر اطلاعات اشتباه باشد، پیام خطا نمایش داده می‌شود، رمز پاک می‌شود
    ///      و مکان‌نما به فیلد رمز برمی‌گردد.
    ///   4) اگر اطلاعات درست باشد، پنجرهٔ اصلی (MainWindow) باز و این پنجره بسته می‌شود.
    ///
    /// چون پنجره کادر ویندوز ندارد:
    ///   - با کشیدن هرجای خالی پنجره، می‌شود آن را جابه‌جا کرد.
    ///   - دکمهٔ بستن بالای فرم و دکمهٔ «خروج» و کلید Esc کل برنامه را می‌بندند.
    ///
    /// نقشهٔ کلاس (Regions):
    ///   Fields         -> سرویس احراز هویت
    ///   Constructor    -> ساخت پنجره
    ///   Event Handlers -> جابه‌جایی پنجره، کلیدها، ورود و خروج
    ///   Helper Methods -> نمایش پیام هشدار
    /// </summary>
    public partial class Login : Window
    {
        #region Fields

        // سرویس بررسی نام کاربری و رمز عبور
        private readonly AuthenticationService _authenticationService;

        #endregion


        #region Constructor

        // پنجره را می‌سازد، سرویس احراز هویت را آماده می‌کند و مکان‌نما را روی نام کاربری می‌گذارد.
        public Login()
        {
            InitializeComponent();

            _authenticationService = new AuthenticationService();

            Loaded += (s, e) => txtUsername.Focus();
        }// End Constructor

        #endregion


        #region Event Handlers

        // با کشیدن پنجره (چون کادر ویندوز ندارد) آن را جابه‌جا می‌کند.
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }// End Event


        // Enter = ورود، Esc = خروج از برنامه.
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


        // ورودی‌ها را بررسی می‌کند؛ در صورت درست بودن، پنجرهٔ اصلی را باز می‌کند.
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            if (username.Length == 0 || password.Length == 0)
            {
                ShowWarning("نام کاربری و رمز عبور را وارد کنید.", "اطلاعات ناقص");
                return;
            }

            if (!_authenticationService.Login(username, password))
            {
                ShowWarning("نام کاربری یا رمز عبور صحیح نیست.", "ورود ناموفق");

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


        // از کل برنامه خارج می‌شود (دکمهٔ بستن، دکمهٔ خروج و کلید Esc).
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }// End Event

        #endregion


        #region Helper Methods

        // پیام هشدار راست‌چین نمایش می‌دهد (در دو جای فرم استفاده می‌شود).
        private void ShowWarning(string message, string title)
        {
            MessageBox.Show(
                this,
                message,
                title,
                MessageBoxButton.OK,
                MessageBoxImage.Warning,
                MessageBoxResult.OK,
                MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
        }// End Method

        #endregion

    }// A.End Class
}