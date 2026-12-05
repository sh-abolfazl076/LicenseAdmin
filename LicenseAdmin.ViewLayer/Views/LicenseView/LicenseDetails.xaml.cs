using System.Windows;
using System.Windows.Controls;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.ViewLayer.Views.DeviceView;
using LicenseAdmin.ViewLayer.Views.ActivationView;

namespace LicenseAdmin.ViewLayer.Views.LicenseView
{
    public partial class LicenseDetails : UserControl
    {
        private readonly LicenseInfo _license;

        public LicenseDetails(
            LicenseInfo license)
        {
            InitializeComponent();

            _license =
                license;

            LoadLicense(license);
        }

        private void SyncLogButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_license == null)
            {
                return;
            }

            LicenseSyncLog syncLog =
                new LicenseSyncLog(
                    _license.LicenseId);

            Window window =
                new Window
                {
                    Title =
                        "License Sync Log",

                    Content =
                        syncLog,

                    Width =
                        1000,

                    Height =
                        600,

                    WindowStartupLocation =
                        WindowStartupLocation.CenterScreen,

                    ResizeMode =
                        ResizeMode.CanResize
                };

            window.ShowDialog();
        }


        private void LoadLicense(
            LicenseInfo license)
        {
            if (license == null)
            {
                return;
            }

            LicenseIdTextBox.Text =
                license.LicenseId.ToString();

            LicenseKeyTextBox.Text =
                license.LicenseKey;

            StatusTextBox.Text =
                license.IsActive
                    ? "Active"
                    : "Inactive";

            CustomerCodeTextBox.Text =
                license.CustomerCode;

            PackageNumberTextBox.Text =
                license.PackageNumber.HasValue
                    ? license.PackageNumber.Value.ToString()
                    : string.Empty;

            CustomerNameTextBox.Text =
                license.CustomerName;

            StartDateTextBox.Text =
                license.StartDate.HasValue
                    ? license.StartDate.Value.ToString(
                        "yyyy-MM-dd")
                    : string.Empty;

            ExpirationDateTextBox.Text =
                license.ExpirationDate.HasValue
                    ? license.ExpirationDate.Value.ToString(
                        "yyyy-MM-dd")
                    : string.Empty;

            DeviceLimitTextBox.Text =
                license.IsUnlimitedDevices
                    ? "Unlimited"
                    : "Limited";

            MaxDevicesTextBox.Text =
                license.IsUnlimitedDevices
                    ? "Unlimited"
                    : license.MaxDevices.HasValue
                        ? license.MaxDevices.Value.ToString()
                        : string.Empty;

            TransferLimitTextBox.Text =
                license.TransferLimit.HasValue
                    ? license.TransferLimit.Value.ToString()
                    : string.Empty;

            IssuedAtTextBox.Text =
                license.IssuedAt.ToString(
                    "yyyy-MM-dd HH:mm");

            CreatedAtTextBox.Text =
                license.CreatedAt.ToString(
                    "yyyy-MM-dd HH:mm");
        }

        private void DevicesButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_license == null)
            {
                return;
            }

            DeviceList deviceList =
                new DeviceList(
                    _license.LicenseId);

            Window window =
                new Window
                {
                    Title =
                        "License Devices",

                    Content =
                        deviceList,

                    Width =
                        1200,

                    Height =
                        600,

                    WindowStartupLocation =
                        WindowStartupLocation.CenterScreen,

                    ResizeMode =
                        ResizeMode.CanResize
                };

            window.ShowDialog();
        }


        private void ActivationHistoryButton_Click(
    object sender,
    RoutedEventArgs e)
        {
            if (_license == null)
            {
                return;
            }

            ActivationHistory history =
                new ActivationHistory(
                    _license.LicenseId);

            Window window =
                new Window
                {
                    Title =
                        "Activation History",

                    Content =
                        history,

                    Width =
                        1100,

                    Height =
                        600,

                    WindowStartupLocation =
                        WindowStartupLocation.CenterScreen,

                    ResizeMode =
                        ResizeMode.CanResize
                };

            window.ShowDialog();
        }


    }
}