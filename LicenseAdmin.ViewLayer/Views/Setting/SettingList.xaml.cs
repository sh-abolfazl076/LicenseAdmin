// System
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.ViewLayer.Container;

namespace LicenseAdmin.ViewLayer.Views.Setting
{
    /// <summary>
    /// فهرست تنظیمات سرور (جدول RemoteSettings).
    ///
    /// نرم‌افزار حسابداری مشتری این تنظیم‌ها را هنگام چک لایسنس از سرور می‌گیرد
    /// (فاصله چک، مهلت آفلاین، رمز فرم پشتیبان، متن فوتر و درباره ما).
    /// پنجره از MainWindow با ShowDialog باز می‌شود و این کارها را دارد:
    ///   - جستجوی زنده در کلید، مقدار، توضیح و کلید لایسنس ، و فیلتر با چیپ‌ها.
    ///   - میانبرها: Ctrl+N ، Ctrl+F ، F5 ، Delete ، Esc.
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

        // همه‌ی تنظیم‌ها ؛ جستجو و فیلتر روی همین لیست انجام می‌شود
        private List<SettingInfo> _allSettings = new List<SettingInfo>();

        #endregion


        #region Constructor

        public SettingList()
        {
            InitializeComponent();
        }// End Constructor

        #endregion


        #region Filters Methods

        // جستجو و چیپ انتخاب‌شده را روی لیست اعمال می‌کند
        private void ApplyFilter()
        {
            SettingInfo current = gridSettings.SelectedItem as SettingInfo;
            string text = txtSearch.Text.Trim();

            // هش رمز در جستجو نمی‌آید
            List<SettingInfo> visible = _allSettings.Where(s =>
                (Contains(s.SettingKey, text) || Contains(s.Description, text) || Contains(s.LicenseKey, text)
                    || (!s.IsPassword && Contains(s.SettingValue, text)))
                && (rbGlobal.IsChecked != true || s.LicenseId == null)
                && (rbPrivate.IsChecked != true || s.LicenseId != null)
                && (rbMain.IsChecked != true || s.IsMainKey))
                .ToList();

            gridSettings.ItemsSource = visible;

            // ردیف قبلی دوباره انتخاب می‌شود
            if (current != null)
                gridSettings.SelectedItem = visible.FirstOrDefault(s => s.SettingId == current.SettingId);

            txtCount.Text = visible.Count.ToString();
            pnlEmpty.Visibility = visible.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }// End Method

        #endregion


        #region Loading Method

        // همه‌ی تنظیم‌ها را می‌خواند و آمار و جدول را پر می‌کند
        private void LoadSettings()
        {
            try
            {
                _allSettings = _settingService.Search(string.Empty);

                txtTotalCount.Text = _allSettings.Count.ToString();
                txtGlobalCount.Text = _allSettings.Count(s => s.LicenseId == null).ToString();
                txtPrivateCount.Text = _allSettings.Count(s => s.LicenseId != null).ToString();
                txtMainCount.Text = _allSettings.Count(s => s.IsMainKey).ToString();

                ApplyFilter();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("خواندن تنظیمات انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Method

        #endregion


        #region Event Handlers

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadSettings();
        }// End Event


        // میانبرهای صفحه‌کلید
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            bool ctrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;

            if (e.Key == Key.Escape)
            {
                if (txtSearch.Text.Length > 0)
                    txtSearch.Clear();
                else
                    Close();
            }
            else if (e.Key == Key.F5)
                LoadSettings();
            else if (ctrl && e.Key == Key.N)
                btnNew_Click(sender, e);
            else if (ctrl && e.Key == Key.F)
                txtSearch.Focus();
            else if (e.Key == Key.Delete && !txtSearch.IsKeyboardFocused)
                btnDelete_Click(sender, e);
            else
                return;

            e.Handled = true;
        }// End Event


        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }// End Event


        private void btnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            txtSearch.Focus();
        }// End Event


        private void rbFilter_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilter();
        }// End Event


        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadSettings();
        }// End Event


        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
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
                source = VisualTreeHelper.GetParent(source);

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


        #region Helper Methods

        // متن خالی با همه‌چیز جور است ؛ حروف بزرگ و کوچک فرقی ندارد
        private static bool Contains(string value, string text)
        {
            return (value ?? string.Empty).IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
        }// End Method

        #endregion

    }// A.End Class
}