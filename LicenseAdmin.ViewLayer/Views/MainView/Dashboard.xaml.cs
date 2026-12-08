// System
using System.Windows;
using System.Windows.Controls;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;

namespace LicenseAdmin.ViewLayer.Views.MainView
{
    /// <summary>
    /// © 2025-2026 Abolfazl SH.M - All Rights Reserved | Unauthorized sale or distribution prohibited
    ///
    /// صفحهٔ داشبورد نرم‌افزار مدیریت لایسنس.
    ///
    /// این UserControl اولین صفحه‌ای است که بعد از ورود موفق نمایش داده می‌شود.
    /// وظیفهٔ آن نمایش خلاصه‌ای از وضعیت کلی سیستم است:
    ///   - تعداد کل مشتریان
    ///   - تعداد مشتریان فعال و غیرفعال
    ///   - تعداد لایسنس‌های فعال و غیرفعال
    ///
    /// داده‌ها از طریق DashboardService در لایهٔ Business دریافت می‌شوند.
    /// این کلاس فقط مسئول نمایش است و منطق تجاری داخل آن قرار ندارد.
    ///
    /// نقشهٔ کلاس (Regions):
    ///   Fields         -> سرویس داشبورد
    ///   Constructor    -> آماده‌سازی و بارگذاری اولیه
    ///   Event Handlers -> رویداد دکمهٔ بروزرسانی
    ///   Helper Methods -> بارگذاری و نمایش اطلاعات
    /// </summary>
    public partial class Dashboard : UserControl
    {
        #region Fields

        // سرویس دریافت اطلاعات آماری داشبورد
        private readonly DashboardService _dashboardService;

        #endregion


        #region Constructor

        // کنترل را می‌سازد، سرویس را آماده می‌کند و اطلاعات را بارگذاری می‌کند.
        public Dashboard()
        {
            InitializeComponent();

            _dashboardService = new DashboardService();

            LoadDashboard();
        }// End Constructor

        #endregion


        #region Event Handlers

        // با کلیک روی دکمهٔ بروزرسانی، اطلاعات دوباره از سرویس خوانده می‌شود.
        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadDashboard();
        }// End Event

        #endregion


        #region Helper Methods

        // اطلاعات آماری را از سرویس می‌گیرد و روی کارت‌ها نمایش می‌دهد.
        private void LoadDashboard()
        {
            DashboardInfo dashboard = _dashboardService.GetDashboardInfo();

            TotalCustomersTextBlock.Text = dashboard.TotalCustomers.ToString();
            ActiveCustomersTextBlock.Text = dashboard.ActiveCustomers.ToString();
            InactiveCustomersTextBlock.Text = dashboard.InactiveCustomers.ToString();
            ActiveLicensesTextBlock.Text = dashboard.ActiveLicenses.ToString();
            InactiveLicensesTextBlock.Text = dashboard.InactiveLicenses.ToString();
        }// End Method

        #endregion

    }// A.End Class
}