// System
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.BusinessLayer.Utilities;
using LicenseAdmin.ViewLayer.Container;

namespace LicenseAdmin.ViewLayer.Views.Feature
{
    /// <summary>
    /// افزونه‌های یک لایسنس: new LicenseFeatureList(license) (از لیست لایسنس‌ها با دکمه «افزونه‌ها»).
    ///
    /// همه‌ی افزونه‌ها در جدول نشان داده می‌شوند و وضعیت هر کدام برای این لایسنس نوشته می‌شود
    /// (داده نشده / فعال / غیرفعال / منقضی / هنوز شروع نشده). با انتخاب یک ردیف:
    ///   - تاریخ شروع و انقضای آن (اختیاری؛ خالی = بدون محدودیت) در دو PersianDateBox (تقویم شمسی) بالای صفحه دیده می‌شود
    ///     و زیر هر کدام معادل شمسی‌اش نوشته می‌شود.
    ///   - «فعال کردن برای این لایسنس»: افزونه را با همین تاریخ‌ها می‌دهد (برای عوض کردن تاریخ هم همین).
    ///   - «غیرفعال کردن»: افزونه را از این لایسنس می‌گیرد.
    ///
    /// جستجو و چیپ‌ها ردیف‌ها را فیلتر می‌کنند. میانبرها: Ctrl+F ، F5 ، Esc.
    ///
    /// قانون‌ها (افزونه فعال باشد، انقضا قبل از شروع یا گذشته نباشد) در FeatureService.SetForLicense
    /// بررسی می‌شوند. کلاینت افزونه را در پاسخ validate بعدی می‌گیرد.
    /// </summary>
    public partial class LicenseFeatureList : Window
    {
        #region Fields

        private readonly FeatureService _featureService = new FeatureService();

        // لایسنسی که افزونه‌هایش نشان داده می‌شود
        private readonly LicenseInfo _license;

        // همه‌ی ردیف‌ها ؛ جستجو و فیلتر روی همین لیست انجام می‌شود
        private List<LicenseFeatureInfo> _allFeatures = new List<LicenseFeatureInfo>();

        #endregion


        #region Constructor

        // پنجره را برای یک لایسنس می‌سازد و افزونه‌ها را می‌خواند
        public LicenseFeatureList(LicenseInfo license)
        {
            InitializeComponent();

            _license = license;
            txtTitle.Text = "افزونه‌های لایسنس - " + license.CustomerName;

        }// End Constructor

        #endregion


        #region Filters Methods

        // جستجو و چیپ را اعمال می‌کند و ردیف خواسته‌شده را انتخاب می‌کند
        private void ApplyFilter(int selectFeatureId)
        {
            string text = txtSearch.Text.Trim();

            List<LicenseFeatureInfo> visible = _allFeatures.Where(f =>
                (Contains(f.Code, text) || Contains(f.Name, text))
                && (rbOn.IsChecked != true || f.IsOn)
                && (rbNone.IsChecked != true || f.StatusText == "داده نشده")
                && (rbOther.IsChecked != true || (!f.IsOn && f.StatusText != "داده نشده")))
                .ToList();

            gridFeatures.ItemsSource = visible;
            gridFeatures.SelectedItem = visible.FirstOrDefault(f => f.FeatureId == selectFeatureId);

            txtCount.Text = visible.Count.ToString();
            pnlEmpty.Visibility = visible.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }// End Method


        // فیلتر دوباره ، با نگه داشتن ردیف انتخاب‌شده
        private void Refilter()
        {
            LicenseFeatureInfo current = gridFeatures.SelectedItem as LicenseFeatureInfo;
            ApplyFilter(current == null ? 0 : current.FeatureId);
        }// End Method

        #endregion


        #region Loading Method

        // وضعیت افزونه‌ها را می‌خواند؛ اگر selectFeatureId داده شود همان ردیف دوباره انتخاب می‌شود
        private void LoadFeatures(int selectFeatureId)
        {
            try
            {
                _allFeatures = _featureService.GetForLicense(_license.LicenseId);

                int onCount = _allFeatures.Count(f => f.IsOn);
                int noneCount = _allFeatures.Count(f => f.StatusText == "داده نشده");

                txtTotalCount.Text = _allFeatures.Count.ToString();
                txtOnCount.Text = onCount.ToString();
                txtNoneCount.Text = noneCount.ToString();
                txtOtherCount.Text = (_allFeatures.Count - onCount - noneCount).ToString();

                ApplyFilter(selectFeatureId);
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
            LoadFeatures(0);
        }// End Event


        // میانبرهای صفحه‌کلید
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                if (txtSearch.Text.Length > 0)
                    txtSearch.Clear();
                else
                    Close();
            }
            else if (e.Key == Key.F5)
                btnRefresh_Click(sender, e);
            else if (e.Key == Key.F && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                txtSearch.Focus();
            else
                return;

            e.Handled = true;
        }// End Event


        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            Refilter();
        }// End Event


        private void btnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            txtSearch.Focus();
        }// End Event


        private void rbFilter_Click(object sender, RoutedEventArgs e)
        {
            Refilter();
        }// End Event


        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LicenseFeatureInfo current = gridFeatures.SelectedItem as LicenseFeatureInfo;
            LoadFeatures(current == null ? 0 : current.FeatureId);
        }// End Event


        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }// End Event


        // با انتخاب ردیف، تاریخ‌های آن در DatePickerها می‌آید و دکمه‌ها فعال می‌شوند
        private void gridFeatures_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LicenseFeatureInfo feature = gridFeatures.SelectedItem as LicenseFeatureInfo;

            dpStartDate.IsEnabled = feature != null;
            dpExpirationDate.IsEnabled = feature != null;
            btnEnable.IsEnabled = feature != null;
            btnDisable.IsEnabled = feature != null;

            dpStartDate.SelectedDate = feature == null ? null : feature.StartDate;
            dpExpirationDate.SelectedDate = feature == null ? null : feature.ExpirationDate;
        }// End Event


        // افزونه‌ی انتخاب‌شده را با تاریخ‌های نوشته‌شده به این لایسنس می‌دهد
        private void btnEnable_Click(object sender, RoutedEventArgs e)
        {
            SetFeature(true);
        }// End Event


        // افزونه‌ی انتخاب‌شده را از این لایسنس می‌گیرد
        private void btnDisable_Click(object sender, RoutedEventArgs e)
        {
            SetFeature(false);
        }// End Event

        #endregion


        #region Helper Methods

        // متن خالی با همه‌چیز جور است ؛ حروف بزرگ و کوچک فرقی ندارد
        private static bool Contains(string value, string text)
        {
            return (value ?? string.Empty).IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
        }// End Method


        // کار مشترک دو دکمه: ذخیره‌ی وضعیت افزونه برای لایسنس و خواندن دوباره‌ی لیست
        private void SetFeature(bool enable)
        {
            LicenseFeatureInfo feature = gridFeatures.SelectedItem as LicenseFeatureInfo;

            if (feature == null)
                return;

            try
            {
                // null یعنی انجام شد ، وگرنه دلیل انجام نشدن
                string error = _featureService.SetForLicense(_license.LicenseId, feature.FeatureId, enable,
                    dpStartDate.SelectedDate, dpExpirationDate.SelectedDate);

                if (error != null)
                {
                    CustomMessageBox.Show(error, "هشدار", CustomMessageType.Warning, CustomMessageButtons.OK);
                    return;
                }

                LoadFeatures(feature.FeatureId);
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("ذخیره‌سازی انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Method

        #endregion

    }// A.End Class
}