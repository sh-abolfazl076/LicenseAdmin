// System
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.BusinessLayer.Utilities;
using LicenseAdmin.ViewLayer.Container;
using LicenseAdmin.ViewLayer.Views.Device;
using LicenseAdmin.ViewLayer.Views.Feature;

namespace LicenseAdmin.ViewLayer.Views.License
{
    /// <summary>
    /// فهرست لایسنس‌ها (جایگزین LicenseList قدیمی که UserControl بود).
    ///
    /// یک پنجره است که از MainWindow با ShowDialog باز می‌شود و این کارها را دارد:
    ///   - جستجو (با Enter یا دکمه «جستجو») در سریال، کد مشتری، شماره بسته و نام مشتری.
    ///   - «لایسنس جدید»: AddOrEditLicense را بدون ورودی باز می‌کند.
    ///   - «ویرایش» یا دوبار کلیک روی ردیف: AddOrEditLicense را با لایسنس انتخاب‌شده باز می‌کند.
    ///   - «کپی سریال»: سریال لایسنس انتخاب‌شده را برای دادن به مشتری کپی می‌کند.
    ///   - «قفل/فعال کردن»: وضعیت لایسنس را عوض می‌کند (قبلش تأیید می‌گیرد).
    ///     لایسنس قفل‌شده در چک بعدیِ نرم‌افزار حسابداری دیگر باز نمی‌شود.
    ///
    /// تاریخ‌ها در دیتابیس میلادی‌اند و اینجا با PersianHelper شمسی نشان داده می‌شوند.
    ///   - «دستگاه‌ها»: پنجره DeviceList (دستگاه‌های این لایسنس و غیرفعال/فعال کردن آن‌ها).
    ///   - «تاریخچه»: پنجره LicenseHistory (تاریخچه فعال‌سازی و لاگ اتصال).
    /// </summary>
    public partial class LicenseList : Window
    {
        #region Fields

        private readonly LicenseService _licenseService = new LicenseService();

        #endregion


        #region Constructor

        // پنجره را می‌سازد و لیست را می‌خواند
        public LicenseList()
        {
            InitializeComponent();

            // دکمه افزونه‌ها فقط برای کسی که دسترسی «افزونه‌ها» دارد
            btnFeatures.Visibility = AuthenticationService.HasPermission("feature.manage") ? Visibility.Visible : Visibility.Collapsed;

            Loaded += (s, e) => LoadLicenses();
        }// End Constructor

        #endregion


        #region Loading Method

        // لایسنس‌ها را با متن جستجو می‌خواند (متن خالی = همه)، تاریخ شمسی را پر می‌کند و در گرید می‌گذارد
        private void LoadLicenses()
        {
            try
            {
                var licenses = _licenseService.Search(txtSearch.Text);

                foreach (LicenseInfo license in licenses)
                {
                    license.StartDateText = PersianHelper.ToPersian(license.StartDate);
                    license.ExpirationDateText = PersianHelper.ToPersian(license.ExpirationDate);
                    license.SupportEndDateText = PersianHelper.ToPersian(license.SupportEndDate);
                }

                gridLicenses.ItemsSource = licenses;
                txtCount.Text = "تعداد: " + licenses.Count;
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("خواندن لایسنس‌ها انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Method

        #endregion


        #region Event Handlers

        // با Enter در کادر جستجو، جستجو انجام می‌شود
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                LoadLicenses();
        }// End Event


        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            LoadLicenses();
        }// End Event


        // جستجو را پاک می‌کند و همه را دوباره می‌خواند
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            LoadLicenses();
        }// End Event


        // فرم لایسنس جدید؛ اگر ذخیره شد لیست دوباره خوانده می‌شود
        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            AddOrEditLicense window = new AddOrEditLicense();
            window.Owner = this;

            if (window.ShowDialog() == true)
                LoadLicenses();
        }// End Event


        // فرم ویرایش برای لایسنس انتخاب‌شده
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            LicenseInfo license = gridLicenses.SelectedItem as LicenseInfo;

            if (license == null)
                return;

            AddOrEditLicense window = new AddOrEditLicense(license);
            window.Owner = this;

            if (window.ShowDialog() == true)
                LoadLicenses();
        }// End Event


        // دوبار کلیک روی ردیف = ویرایش (فقط اگر روی یک ردیف کلیک شده باشد)
        private void gridLicenses_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject source = e.OriginalSource as DependencyObject;

            while (source != null && !(source is DataGridRow))
                source = System.Windows.Media.VisualTreeHelper.GetParent(source);

            if (source != null)
                btnEdit_Click(sender, e);
        }// End Event


        // با انتخاب ردیف، دکمه‌ها فعال می‌شوند و متن دکمه وضعیت درست می‌شود
        private void gridLicenses_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LicenseInfo license = gridLicenses.SelectedItem as LicenseInfo;

            btnEdit.IsEnabled = license != null;
            btnCopy.IsEnabled = license != null;
            btnDevices.IsEnabled = license != null;
            btnFeatures.IsEnabled = license != null;
            btnHistory.IsEnabled = license != null;
            btnStatus.IsEnabled = license != null;
            btnDelete.IsEnabled = license != null;

            if (license != null)
                txtStatusButton.Text = license.IsActive ? "قفل کردن" : "فعال کردن";
        }// End Event

        // پنجره دستگاه‌های لایسنس انتخاب‌شده
        private void btnDevices_Click(object sender, RoutedEventArgs e)
        {
            LicenseInfo license = gridLicenses.SelectedItem as LicenseInfo;

            if (license == null)
                return;

            DeviceList window = new DeviceList(license);
            window.Owner = this;
            window.ShowDialog();
        }// End Event


        // پنجره افزونه‌های لایسنس انتخاب‌شده
        private void btnFeatures_Click(object sender, RoutedEventArgs e)
        {
            LicenseInfo license = gridLicenses.SelectedItem as LicenseInfo;

            if (license == null)
                return;

            LicenseFeatureList window = new LicenseFeatureList(license);
            window.Owner = this;
            window.ShowDialog();
        }// End Event


        // پنجره تاریخچه فعال‌سازی و لاگ اتصال لایسنس انتخاب‌شده
        private void btnHistory_Click(object sender, RoutedEventArgs e)
        {
            LicenseInfo license = gridLicenses.SelectedItem as LicenseInfo;

            if (license == null)
                return;

            LicenseHistory window = new LicenseHistory(license);
            window.Owner = this;
            window.ShowDialog();
        }// End Event


        // سریال لایسنس انتخاب‌شده را کپی می‌کند
        private void btnCopy_Click(object sender, RoutedEventArgs e)
        {
            LicenseInfo license = gridLicenses.SelectedItem as LicenseInfo;

            if (license == null)
                return;

            try
            {
                Clipboard.SetText(license.LicenseKey);
            }
            catch (Exception ex)
            {
                // گاهی برنامه دیگری کلیپ‌بورد را گرفته است
                CustomMessageBox.Show("کپی انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Event


        // لایسنس را قفل یا فعال می‌کند بعد از تأیید
        private void btnStatus_Click(object sender, RoutedEventArgs e)
        {
            LicenseInfo license = gridLicenses.SelectedItem as LicenseInfo;

            if (license == null)
                return;

            string question = license.IsActive
                ? "لایسنس «" + license.CustomerName + "» قفل شود؟ نرم‌افزار مشتری در چک بعدی دیگر باز نمی‌شود."
                : "لایسنس «" + license.CustomerName + "» دوباره فعال شود؟";

            MessageBoxResult answer = CustomMessageBox.Show(question, "تأیید",
                CustomMessageType.Question, CustomMessageButtons.YesNo);

            if (answer != MessageBoxResult.Yes)
                return;

            try
            {
                _licenseService.UpdateStatus(license.LicenseId, !license.IsActive);
                LoadLicenses();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("تغییر وضعیت انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Event

        // لایسنس را بعد از تأیید کامل حذف می‌کند (دستگاه‌ها، تاریخچه، لاگ و تنظیمات آن هم پاک می‌شوند)
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            LicenseInfo license = gridLicenses.SelectedItem as LicenseInfo;

            if (license == null)
                return;

            string question = "لایسنس «" + license.CustomerName + "» با همهٔ دستگاه‌ها، تاریخچه و تنظیمات آن برای همیشه حذف می‌شود و قابل بازگشت نیست."
                + Environment.NewLine + Environment.NewLine + "ادامه می‌دهید؟";

            MessageBoxResult answer = CustomMessageBox.Show(question, "حذف لایسنس",
                CustomMessageType.Warning, CustomMessageButtons.YesNo);

            if (answer != MessageBoxResult.Yes)
                return;

            try
            {
                _licenseService.Delete(license.LicenseId);
                LoadLicenses();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("حذف لایسنس انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Event

        #endregion

    }// A.End Class
}