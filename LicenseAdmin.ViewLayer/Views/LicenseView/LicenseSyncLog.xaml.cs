// System
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;

namespace LicenseAdmin.ViewLayer.Views.LicenseView
{
    /// <summary>
    /// © 2025-2026 Abolfazl SH.M - All Rights Reserved
    ///
    /// صفحه گزارش همگام‌سازی لایسنس
    /// تاریخچه درخواست‌های همگام‌سازی مربوط به یک لایسنس را نمایش می‌دهد.
    /// </summary>
    public partial class LicenseSyncLog : UserControl
    {
        #region Fields

        // سرویس دریافت گزارش‌های همگام‌سازی
        private readonly LicenseSyncLogService _licenseSyncLogService;

        // شناسه لایسنس فعلی
        private readonly int _licenseId;

        #endregion


        #region Constructor

        // کنترل را می‌سازد و گزارش‌های مربوط به لایسنس را بارگذاری می‌کند.
        public LicenseSyncLog(int licenseId)
        {
            InitializeComponent();

            _licenseId = licenseId;
            _licenseSyncLogService = new LicenseSyncLogService();

            LoadLogs();
        }

        #endregion


        #region Event Handlers

        // با کلیک روی دکمه بروزرسانی، گزارش‌ها دوباره خوانده می‌شوند.
        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadLogs();
        }

        #endregion


        #region Helper Methods

        // گزارش‌های همگام‌سازی لایسنس را از سرویس می‌گیرد و در جدول نمایش می‌دهد.
        private void LoadLogs()
        {
            List<LicenseSyncLogInfo> logs =
                _licenseSyncLogService.GetByLicenseId(_licenseId);

            SyncLogsGrid.ItemsSource = logs;
        }

        #endregion
    }
}