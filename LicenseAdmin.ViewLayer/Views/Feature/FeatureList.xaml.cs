// System
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MaterialDesignThemes.Wpf;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.ViewLayer.Container;

namespace LicenseAdmin.ViewLayer.Views.Feature
{
    /// <summary>
    /// فهرست افزونه‌ها (جدول Features) مثل BARCODE یا SMS.
    ///
    /// افزونه‌ها اینجا تعریف می‌شوند و بعد از پنجره «لایسنس‌ها ← افزونه‌ها» به هر لایسنس داده می‌شوند.
    /// پنجره از MainWindow با ShowDialog باز می‌شود و این کارها را دارد:
    ///   - جستجوی زنده در کد، نام و توضیح ، و فیلتر با چیپ‌ها.
    ///   - میانبرها: Ctrl+N ، Ctrl+F ، F5 ، Esc.
    ///   - «افزونه جدید»: AddOrEditFeature را بدون ورودی باز می‌کند.
    ///   - «ویرایش» یا دوبار کلیک روی ردیف: نام، توضیح و وضعیت را عوض می‌کند (کد ثابت است).
    ///   - «غیرفعال/فعال کردن»: افزونه‌ی غیرفعال به لایسنس داده نمی‌شود و به کلاینت هم نمی‌رسد.
    ///
    /// افزونه حذف نمی‌شود، فقط غیرفعال می‌شود تا سابقه‌ی لایسنس‌ها از بین نرود.
    /// </summary>
    public partial class FeatureList : Window
    {
        #region Fields

        private readonly FeatureService _featureService = new FeatureService();

        // همه‌ی افزونه‌ها ؛ جستجو و فیلتر روی همین لیست انجام می‌شود
        private List<FeatureInfo> _allFeatures = new List<FeatureInfo>();

        #endregion


        #region Constructor

        public FeatureList()
        {
            InitializeComponent();
        }// End Constructor

        #endregion


        #region Filters Methods

        // جستجو و چیپ انتخاب‌شده را روی لیست اعمال می‌کند
        private void ApplyFilter()
        {
            FeatureInfo current = gridFeatures.SelectedItem as FeatureInfo;
            string text = txtSearch.Text.Trim();

            List<FeatureInfo> visible = _allFeatures.Where(f =>
                (Contains(f.Code, text) || Contains(f.Name, text) || Contains(f.Description, text))
                && (rbActive.IsChecked != true || f.IsActive)
                && (rbInactive.IsChecked != true || !f.IsActive))
                .ToList();

            gridFeatures.ItemsSource = visible;

            // ردیف قبلی دوباره انتخاب می‌شود
            if (current != null)
                gridFeatures.SelectedItem = visible.FirstOrDefault(f => f.FeatureId == current.FeatureId);

            txtCount.Text = visible.Count.ToString();
            pnlEmpty.Visibility = visible.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }// End Method

        #endregion


        #region Loading Method

        // همه‌ی افزونه‌ها را می‌خواند و آمار و جدول را پر می‌کند
        private void LoadFeatures()
        {
            try
            {
                _allFeatures = _featureService.Search(string.Empty);

                txtTotalCount.Text = _allFeatures.Count.ToString();
                txtActiveCount.Text = _allFeatures.Count(f => f.IsActive).ToString();
                txtInactiveCount.Text = _allFeatures.Count(f => !f.IsActive).ToString();

                ApplyFilter();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("خواندن افزونه‌ها انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Method

        #endregion


        #region Event Handlers

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadFeatures();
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
                LoadFeatures();
            else if (ctrl && e.Key == Key.N)
                btnNew_Click(sender, e);
            else if (ctrl && e.Key == Key.F)
                txtSearch.Focus();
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
            LoadFeatures();
        }// End Event


        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }// End Event


        // فرم افزونه جدید؛ اگر ذخیره شد لیست دوباره خوانده می‌شود
        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            AddOrEditFeature window = new AddOrEditFeature();
            window.Owner = this;

            if (window.ShowDialog() == true)
                LoadFeatures();
        }// End Event


        // فرم ویرایش برای افزونه انتخاب‌شده
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            FeatureInfo feature = gridFeatures.SelectedItem as FeatureInfo;

            if (feature == null)
                return;

            AddOrEditFeature window = new AddOrEditFeature(feature);
            window.Owner = this;

            if (window.ShowDialog() == true)
                LoadFeatures();
        }// End Event


        // دوبار کلیک روی ردیف = ویرایش (فقط اگر روی یک ردیف کلیک شده باشد)
        private void gridFeatures_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject source = e.OriginalSource as DependencyObject;

            while (source != null && !(source is DataGridRow))
                source = VisualTreeHelper.GetParent(source);

            if (source == null)
                return;

            btnEdit_Click(sender, e);
        }// End Event


        // با انتخاب ردیف، دکمه‌ها فعال می‌شوند و متن دکمه وضعیت درست می‌شود
        private void gridFeatures_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FeatureInfo feature = gridFeatures.SelectedItem as FeatureInfo;

            btnEdit.IsEnabled = feature != null;
            btnStatus.IsEnabled = feature != null;

            bool activate = feature != null && !feature.IsActive;
            txtStatusButton.Text = activate ? "فعال کردن" : "غیرفعال کردن";
            iconStatus.Kind = activate ? PackIconKind.LockOpenOutline : PackIconKind.LockOutline;
        }// End Event


        // وضعیت افزونه را عوض می‌کند (فعال ↔ غیرفعال) بعد از تأیید
        private void btnStatus_Click(object sender, RoutedEventArgs e)
        {
            FeatureInfo feature = gridFeatures.SelectedItem as FeatureInfo;

            if (feature == null)
                return;

            string action = feature.IsActive ? "غیرفعال" : "فعال";

            MessageBoxResult answer = CustomMessageBox.Show(
                "افزونه «" + feature.Name + "» " + action + " شود؟",
                "تأیید", CustomMessageType.Question, CustomMessageButtons.YesNo);

            if (answer != MessageBoxResult.Yes)
                return;

            try
            {
                _featureService.UpdateStatus(feature.FeatureId, !feature.IsActive);
                LoadFeatures();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("تغییر وضعیت انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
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