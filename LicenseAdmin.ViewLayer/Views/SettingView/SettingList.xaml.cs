// System
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.ViewLayer.Container;

namespace LicenseAdmin.ViewLayer.Views.SettingView
{
    /// <summary>
    /// فهرست تنظیمات سرور (جدول RemoteSettings).
    ///
    /// نرم‌افزار حسابداری مشتری این تنظیم‌ها را هنگام چک لایسنس از سرور می‌گیرد
    /// (فاصله چک، مهلت آفلاین، رمز فرم پشتیبان، متن فوتر و درباره ما).
    /// پنجره از MainWindow با ShowDialog باز می‌شود و این کارها را دارد:
    ///   - جستجو (با Enter یا دکمه «جستجو») در کلید، مقدار، توضیح و کلید لایسنس.
    ///   - «تنظیم جدید»: AddOrEditSetting را بدون ورودی باز می‌کند.
    ///   - «ویرایش» یا دوبار کلیک روی ردیف: AddOrEditSetting را با تنظیم انتخاب‌شده باز می‌کند.
    ///   - «حذف»: بعد از تأیید؛ کلیدهای اصلی همگانی حذف نمی‌شوند.
    ///
    /// دو دکمه ویرایش و حذف فقط وقتی فعال‌اند که یک ردیف انتخاب شده باشد.
    /// مقدار هش رمز پشتیبان هیچ‌جا نشان داده نمی‌شود.
    /// </summary>
    public partial class SettingList : Window
    {
        #region Fields

        private readonly SettingService _settingService = new SettingService();

        #endregion


        #region Constructor

        public SettingList()
        {
            InitializeComponent();

            Loaded += (s, e) => LoadSettings();
        }// End Constructor

        #endregion


        #region Loading Method

        // تنظیم‌ها را با متن جستجو می‌خواند (متن خالی = همه) و در گرید می‌گذارد
        private void LoadSettings()
        {
            try
            {
                var settings = _settingService.Search(txtSearch.Text);

                gridSettings.ItemsSource = settings;
                txtCount.Text = "تعداد: " + settings.Count;
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("خواندن تنظیمات انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Method

        #endregion


        #region Event Handlers

        // با Enter در کادر جستجو، جستجو انجام می‌شود
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                LoadSettings();
        }// End Event


        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            LoadSettings();
        }// End Event


        // جستجو را پاک می‌کند و همه را دوباره می‌خواند
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            LoadSettings();
        }// End Event


        // فرم تنظیم جدید؛ اگر ذخیره شد لیست دوباره خوانده می‌شود
        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            AddOrEditSetting window = new AddOrEditSetting();
            window.Owner = this;

            if (window.ShowDialog() == true)
                LoadSettings();
        }// End Event


        // فرم ویرایش برای تنظیم انتخاب‌شده
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            SettingInfo setting = gridSettings.SelectedItem as SettingInfo;

            if (setting == null)
                return;

            AddOrEditSetting window = new AddOrEditSetting(setting);
            window.Owner = this;

            if (window.ShowDialog() == true)
                LoadSettings();
        }// End Event


        // دوبار کلیک روی ردیف = ویرایش (فقط اگر روی یک ردیف کلیک شده باشد)
        private void gridSettings_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject source = e.OriginalSource as DependencyObject;

            while (source != null && !(source is DataGridRow))
                source = System.Windows.Media.VisualTreeHelper.GetParent(source);

            if (source == null)
                return;

            btnEdit_Click(sender, e);
        }// End Event


        // با انتخاب ردیف، دکمه‌ها فعال می‌شوند
        private void gridSettings_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool hasRow = gridSettings.SelectedItem != null;

            btnEdit.IsEnabled = hasRow;
            btnDelete.IsEnabled = hasRow;
        }// End Event


        // تنظیم انتخاب‌شده را بعد از تأیید حذف می‌کند
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            SettingInfo setting = gridSettings.SelectedItem as SettingInfo;

            if (setting == null)
                return;

            MessageBoxResult answer = CustomMessageBox.Show(
                "تنظیم «" + setting.SettingKey + "» (" + setting.ScopeText + ") حذف شود؟",
                "تأیید", CustomMessageType.Question, CustomMessageButtons.YesNo);

            if (answer != MessageBoxResult.Yes)
                return;

            try
            {
                string error = _settingService.Delete(setting);

                if (error != null)
                {
                    CustomMessageBox.Show(error, "هشدار", CustomMessageType.Warning, CustomMessageButtons.OK);
                    return;
                }

                LoadSettings();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("حذف انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Event

        #endregion

    }// A.End Class
}