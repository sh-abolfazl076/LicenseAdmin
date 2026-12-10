// System
using System;
using System.Windows;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.BusinessLayer.Utilities;
using LicenseAdmin.ViewLayer.Container;

namespace LicenseAdmin.ViewLayer.Views.LicenseView
{
    /// <summary>
    /// تاریخچه یک لایسنس در دو تب (جایگزین ActivationHistory و LicenseSyncLog قدیمی):
    ///   - تاریخچه فعال‌سازی: هر بار که دستگاهی فعال یا غیرفعال شده (جدول ActivationHistory).
    ///   - لاگ اتصال: ارتباط‌های نرم‌افزار مشتری با سرور (جدول LicenseSyncLogs).
    ///
    /// از LicenseList با دکمه «تاریخچه» باز می‌شود: new LicenseHistory(license).
    /// فقط‌خواندنی است و جدیدترین ردیف‌ها اول می‌آیند؛ تاریخ و ساعت‌ها شمسی‌اند.
    /// </summary>
    public partial class LicenseHistory : Window
    {
        #region Fields

        private readonly ActivationHistoryService _historyService = new ActivationHistoryService();
        private readonly LicenseSyncLogService _syncLogService = new LicenseSyncLogService();

        #endregion


        #region Constructor

        // پنجره را برای یک لایسنس می‌سازد و هر دو لیست را می‌خواند
        public LicenseHistory(LicenseInfo license)
        {
            InitializeComponent();

            txtSummary.Text = license.CustomerName + " - " + license.LicenseKey;

            Loaded += (s, e) => LoadData(license.LicenseId);
        }// End Constructor

        #endregion


        #region Loading Method

        // تاریخچه و لاگ اتصال لایسنس را می‌خواند و تاریخ شمسی را پر می‌کند
        private void LoadData(int licenseId)
        {
            try
            {
                var history = _historyService.GetByLicenseId(licenseId);

                foreach (ActivationHistoryInfo item in history)
                    item.CreatedAtText = PersianHelper.ToPersian(item.CreatedAt, true);

                var logs = _syncLogService.GetByLicenseId(licenseId);

                foreach (LicenseSyncLogInfo item in logs)
                    item.CreatedAtText = PersianHelper.ToPersian(item.CreatedAt, true);

                gridHistory.ItemsSource = history;
                gridLogs.ItemsSource = logs;
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("خواندن تاریخچه انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Method

        #endregion

    }// A.End Class
}