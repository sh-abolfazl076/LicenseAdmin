// System
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;

namespace LicenseAdmin.ViewLayer.Views.ActivationView
{
    /// <summary>
    /// © 2025-2026 Abolfazl SH.M - All Rights Reserved
    ///
    /// صفحه تاریخچه فعال‌سازی
    /// سوابق فعال‌سازی و غیرفعال‌سازی مربوط به یک لایسنس را نمایش می‌دهد.
    /// </summary>
    public partial class ActivationHistory : UserControl
    {
        #region Fields

        // سرویس دریافت تاریخچه فعال‌سازی
        private readonly ActivationHistoryService _activationHistoryService;

        // شناسه لایسنس فعلی
        private readonly int _licenseId;

        #endregion


        #region Constructor

        // کنترل را می‌سازد و تاریخچه مربوط به لایسنس را بارگذاری می‌کند.
        public ActivationHistory(int licenseId)
        {
            InitializeComponent();

            _licenseId = licenseId;
            _activationHistoryService = new ActivationHistoryService();

            LoadHistory();
        }

        #endregion


        #region Event Handlers

        // با کلیک روی دکمه بروزرسانی، تاریخچه دوباره خوانده می‌شود.
        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadHistory();
        }

        #endregion


        #region Helper Methods

        // تاریخچه فعال‌سازی لایسنس را از سرویس می‌گیرد و در جدول نمایش می‌دهد.
        private void LoadHistory()
        {
            List<ActivationHistoryInfo> history =
                _activationHistoryService.GetByLicenseId(_licenseId);

            HistoryGrid.ItemsSource = history;
        }

        #endregion
    }
}