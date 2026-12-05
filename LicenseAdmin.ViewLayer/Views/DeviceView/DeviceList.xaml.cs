using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;

namespace LicenseAdmin.ViewLayer.Views.DeviceView
{
    public partial class DeviceList : UserControl
    {
        private readonly DeviceService _deviceService;

        private readonly int _licenseId;

        public DeviceList(
            int licenseId)
        {
            InitializeComponent();

            _licenseId =
                licenseId;

            _deviceService =
                new DeviceService();

            LoadDevices();
        }

        private int _deviceId;

        private void LoadDevices()
        {
            List<DeviceInfo> devices =
                _deviceService.GetByLicenseId(
                    _licenseId);

            DevicesGrid.ItemsSource =
                devices;
        }

        private void RefreshButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            LoadDevices();
        }

        private void DetailsButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            DeviceInfo device =
                DevicesGrid.SelectedItem
                as DeviceInfo;

            if (device == null)
            {
                MessageBox.Show(
                    "Please select a device first.",
                    "Device Details",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            MessageBox.Show(
                "Device ID: " +
                device.DeviceId +
                "\n\n" +
                "Fingerprint: " +
                device.DeviceFingerprint +
                "\n\n" +
                "Computer Name: " +
                device.ComputerName +
                "\n\n" +
                "Operating System: " +
                device.OperatingSystem +
                "\n\n" +
                "Client Version: " +
                device.ClientVersion +
                "\n\n" +
                "Status: " +
                device.Status +
                "\n\n" +
                "Activated At: " +
                device.ActivatedAt.ToString(
                    "yyyy-MM-dd HH:mm") +
                "\n\n" +
                "Last Seen: " +
                (device.LastSeenAt.HasValue
                    ? device.LastSeenAt.Value.ToString(
                        "yyyy-MM-dd HH:mm")
                    : string.Empty) +
                "\n\n" +
                "Last Sync: " +
                (device.LastSyncAt.HasValue
                    ? device.LastSyncAt.Value.ToString(
                        "yyyy-MM-dd HH:mm")
                    : string.Empty),
                "Device Details",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void ChangeStatusButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            DeviceInfo device =
                DevicesGrid.SelectedItem
                as DeviceInfo;

            if (device == null)
            {
                MessageBox.Show(
                    "Please select a device first.",
                    "Device Status",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            string currentStatus =
                device.IsActive
                    ? "Active"
                    : "Inactive";

            string newStatus =
                device.IsActive
                    ? "Inactive"
                    : "Active";

            MessageBoxResult result =
                MessageBox.Show(
                    "Current status: " +
                    currentStatus +
                    "\n\n" +
                    "Change status to " +
                    newStatus +
                    "?",
                    "Change Device Status",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

            if (result !=
                MessageBoxResult.Yes)
            {
                return;
            }

            _deviceService.UpdateStatus(
                device.DeviceId,
                !device.IsActive);

            LoadDevices();

            MessageBox.Show(
                "Device status changed successfully.",
                "Device Status",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}