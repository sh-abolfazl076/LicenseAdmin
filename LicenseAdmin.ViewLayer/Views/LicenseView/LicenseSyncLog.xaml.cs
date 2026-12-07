using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;

namespace LicenseAdmin.ViewLayer.Views.LicenseView
{
    public partial class LicenseSyncLog : UserControl
    {
        private readonly LicenseSyncLogService
            _licenseSyncLogService;

        private readonly int _licenseId;

        public LicenseSyncLog(
            int licenseId)
        {
            InitializeComponent();

            _licenseId =
                licenseId;

            _licenseSyncLogService =
                new LicenseSyncLogService();

            LoadLogs();
        }

        private void LoadLogs()
        {
            List<LicenseSyncLogInfo> logs =
                _licenseSyncLogService
                    .GetByLicenseId(
                        _licenseId);

            SyncLogsGrid.ItemsSource =
                logs;
        }

        private void RefreshButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            LoadLogs();
        }
    }
}