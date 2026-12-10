// System
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.BusinessLayer.Utilities;
using LicenseAdmin.ViewLayer.Container;

namespace LicenseAdmin.ViewLayer.Views.DeviceView
{
    /// <summary>
    /// دستگاه‌های یک لایسنس (جایگزین DeviceList قدیمی که UserControl بود).
    ///
    /// از LicenseList با دکمه «دستگاه‌ها» باز می‌شود: new DeviceList(license).
    /// دستگاه‌ها خودکار ثبت می‌شوند (وقتی مشتری نرم‌افزار حسابداری را با سریال فعال می‌کند)؛
    /// این پنجره فقط نشان می‌دهد و مدیر می‌تواند یک دستگاه را «غیرفعال» کند (تا برای دستگاه
    /// جدید جا باز شود) یا دوباره «فعال» کند. فعال کردن فقط وقتی ممکن است که لایسنس قفل نباشد
    /// و سقف دستگاه پر نشده باشد؛ این قانون‌ها در DeviceService بررسی می‌شوند.
    ///
    /// بالای پنجره نوشته می‌شود: دستگاه‌های فعال از چند دستگاه مجاز.
    /// تاریخ و ساعت‌ها شمسی نشان داده می‌شوند.
    /// </summary>
    public partial class DeviceList : Window
    {
        #region Fields

        private readonly DeviceService _deviceService = new DeviceService();

        // لایسنسی که دستگاه‌هایش نشان داده می‌شود
        private readonly LicenseInfo _license;

        #endregion


        #region Constructor

        // پنجره را برای یک لایسنس می‌سازد و دستگاه‌ها را می‌خواند
        public DeviceList(LicenseInfo license)
        {
            InitializeComponent();

            _license = license;
            txtTitle.Text = "دستگاه‌ها - " + license.CustomerName;

            Loaded += (s, e) => LoadDevices();
        }// End Constructor

        #endregion


        #region Loading Method

        // دستگاه‌های لایسنس را می‌خواند، تاریخ شمسی را پر می‌کند و در گرید می‌گذارد
        private void LoadDevices()
        {
            try
            {
                var devices = _deviceService.GetByLicenseId(_license.LicenseId);

                foreach (DeviceInfo device in devices)
                {
                    device.ActivatedAtText = PersianHelper.ToPersian(device.ActivatedAt, true);
                    device.LastSeenAtText = PersianHelper.ToPersian(device.LastSeenAt, true);
                }

                gridDevices.ItemsSource = devices;

                int activeCount = devices.Count(x => x.IsActive);
                txtSummary.Text = "دستگاه فعال: " + activeCount + " از " + _license.DeviceLimitText;
                txtCount.Text = "تعداد: " + devices.Count;
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("خواندن دستگاه‌ها انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Method

        #endregion


        #region Event Handlers

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadDevices();
        }// End Event


        // با انتخاب ردیف، دکمه فعال می‌شود و متنش درست می‌شود
        private void gridDevices_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DeviceInfo device = gridDevices.SelectedItem as DeviceInfo;

            btnStatus.IsEnabled = device != null;

            if (device != null)
                txtStatusButton.Text = device.IsActive ? "غیرفعال کردن" : "فعال کردن";
        }// End Event


        // دستگاه انتخاب‌شده را فعال یا غیرفعال می‌کند (بعد از تأیید)
        private void btnStatus_Click(object sender, RoutedEventArgs e)
        {
            DeviceInfo device = gridDevices.SelectedItem as DeviceInfo;

            if (device == null)
                return;

            string action = device.IsActive ? "غیرفعال" : "فعال";

            MessageBoxResult answer = CustomMessageBox.Show(
                "دستگاه «" + device.ComputerName + "» " + action + " شود؟",
                "تأیید", CustomMessageType.Question, CustomMessageButtons.YesNo);

            if (answer != MessageBoxResult.Yes)
                return;

            try
            {
                // null یعنی انجام شد ، وگرنه دلیل انجام نشدن
                string error = _deviceService.SetActive(device.DeviceId, !device.IsActive);

                if (error != null)
                {
                    CustomMessageBox.Show(error, "هشدار", CustomMessageType.Warning, CustomMessageButtons.OK);
                    return;
                }

                LoadDevices();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("تغییر وضعیت انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Event

        #endregion

    }// A.End Class
}