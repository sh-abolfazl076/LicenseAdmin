using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;

namespace LicenseAdmin.ViewLayer.Views.ActivationView
{
    public partial class ActivationHistory : UserControl
    {
        private readonly ActivationHistoryService
            _activationHistoryService;

        private readonly int _licenseId;

        public ActivationHistory(
            int licenseId)
        {
            InitializeComponent();

            _licenseId =
                licenseId;

            _activationHistoryService =
                new ActivationHistoryService();

            LoadHistory();
        }

        private void LoadHistory()
        {
            List<ActivationHistoryInfo> history =
                _activationHistoryService
                    .GetByLicenseId(
                        _licenseId);

            HistoryGrid.ItemsSource =
                history;
        }

        private void RefreshButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            LoadHistory();
        }
    }
}