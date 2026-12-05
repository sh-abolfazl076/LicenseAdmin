// System
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

// Internal
using LicenseAdmin.ViewLayer.Views.CustomerView;
using LicenseAdmin.ViewLayer.Views.LicenseView;

namespace LicenseAdmin.ViewLayer.Views.MainView
{
    /// <summary>
    /// © 2025-2026 Abolfazl SH.M - All Rights Reserved | Unauthorized sale or distribution prohibited
    ///
    /// پنجرهٔ اصلی نرم‌افزار مدیریت لایسنس (LicenseAdmin).
    ///
    /// این پنجره بعد از ورود موفق کاربر باز می‌شود و مرکز کنترل کل برنامه است.
    /// ظاهر آن با پنجرهٔ ورود هماهنگ است: بدون کادر ویندوز، گوشه‌های گرد،
    /// سایدبار آبی در سمت چپ و ناحیهٔ محتوا در سمت راست.
    ///
    /// مسئولیت این کلاس:
    ///   - مدیریت ناوبری بین صفحات مختلف (داشبورد، لایسنس، مشتری)
    ///   - نمایش صفحهٔ انتخاب‌شده داخل ContentControl
    ///   - به‌روزرسانی عنوان صفحه و وضعیت فعال دکمه‌های منو
    ///   - مدیریت جابه‌جایی، کوچک‌کردن و بستن پنجره
    ///
    /// صفحات واقعی (Dashboard، CreateLicense و ...) به‌صورت جداگانه
    /// در پروژه‌های View مربوطه تعریف شده‌اند و اینجا فقط بارگذاری می‌شوند.
    ///
    /// نقشهٔ کلاس (Regions):
    ///   Fields         -> دکمه‌های ناوبری فعلی
    ///   Constructor    -> آماده‌سازی اولیه و نمایش داشبورد
    ///   Event Handlers -> رویدادهای ناوبری، کلیدها و دکمه‌های پنجره
    ///   Helper Methods -> تعویض صفحه و به‌روزرسانی ظاهر منو
    /// </summary>
    public partial class MainWindow : Window
    {
        #region Fields

        // دکمه‌ای که در حال حاضر فعال است (برای مدیریت استایل)
        private Button _activeNavButton;

        #endregion


        #region Constructor

        // پنجره را می‌سازد، داشبورد را به‌صورت پیش‌فرض نمایش می‌دهد
        // و دکمهٔ داشبورد را به‌عنوان آیتم فعال تنظیم می‌کند.
        public MainWindow()
        {
            InitializeComponent();

            _activeNavButton = btnDashboard;
            ShowDashboard();
        }// End Constructor

        #endregion


        #region Event Handlers

        // با کشیدن هدر یا ناحیهٔ خالی، پنجره جابه‌جا می‌شود (چون کادر ویندوز ندارد).
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }// End Event


        // Esc = بستن پنجره (خروج از برنامه)
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                Close();
            }
        }// End Event


        // نمایش داشبورد
        private void DashboardButton_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNavButton(btnDashboard);
            ShowDashboard();
        }// End Event


        // نمایش فرم ایجاد لایسنس
        private void CreateLicenseButton_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNavButton(btnCreateLicense);
            ShowCreateLicense();
        }// End Event


        // نمایش لیست لایسنس‌ها
        private void LicenseListButton_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNavButton(btnLicenseList);
            ShowLicenseList();
        }// End Event


        // نمایش فرم ایجاد مشتری
        private void CreateCustomerButton_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNavButton(btnCreateCustomer);
            ShowCreateCustomer();
        }// End Event


        // نمایش لیست مشتریان
        private void CustomerListButton_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNavButton(btnCustomerList);
            ShowCustomerList();
        }// End Event


        // خروج از برنامه
        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }// End Event


        // کوچک کردن پنجره
        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }// End Event


        // بستن پنجره
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }// End Event

        #endregion


        #region Helper Methods

        // صفحهٔ داشبورد را بارگذاری می‌کند.
        private void ShowDashboard()
        {
            MainContent.Content = new Dashboard();
            txtPageTitle.Text = "داشبورد";
        }// End Method


        // فرم ایجاد لایسنس را بارگذاری می‌کند.
        private void ShowCreateLicense()
        {
            MainContent.Content = new CreateLicense();
            txtPageTitle.Text = "ایجاد لایسنس";
        }// End Method


        // لیست لایسنس‌ها را بارگذاری می‌کند.
        private void ShowLicenseList()
        {
            MainContent.Content = new LicenseList();
            txtPageTitle.Text = "لیست لایسنس‌ها";
        }// End Method


        // فرم ایجاد مشتری را بارگذاری می‌کند.
        private void ShowCreateCustomer()
        {
            MainContent.Content = new CreateCustomer();
            txtPageTitle.Text = "ایجاد مشتری";
        }// End Method


        // لیست مشتریان را بارگذاری می‌کند.
        private void ShowCustomerList()
        {
            MainContent.Content = new CustomerList();
            txtPageTitle.Text = "لیست مشتریان";
        }// End Method


        // دکمهٔ فعال منو را تغییر می‌دهد و ظاهر قبلی را پاک می‌کند.
        private void SetActiveNavButton(Button button)
        {
            if (_activeNavButton != null)
                _activeNavButton.Tag = null;

            _activeNavButton = button;
            _activeNavButton.Tag = "Active";
        }// End Method

        #endregion

    }// A.End Class
}