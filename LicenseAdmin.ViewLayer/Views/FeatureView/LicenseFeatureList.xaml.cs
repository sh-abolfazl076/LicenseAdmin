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

namespace LicenseAdmin.ViewLayer.Views.FeatureView
{
    /// <summary>
    /// افزونه‌های یک لایسنس: new LicenseFeatureList(license) (از لیست لایسنس‌ها با دکمه «افزونه‌ها»).
    ///
    /// همه‌ی افزونه‌ها در جدول نشان داده می‌شوند و وضعیت هر کدام برای این لایسنس نوشته می‌شود
    /// (داده نشده / فعال / غیرفعال / منقضی / هنوز شروع نشده). با انتخاب یک ردیف:
    ///   - تاریخ شروع و انقضای آن (اختیاری؛ خالی = بدون محدودیت) در دو DatePicker دیده می‌شود
    ///     و زیر هر کدام معادل شمسی‌اش نوشته می‌شود.
    ///   - «فعال کردن برای این لایسنس»: افزونه را با همین تاریخ‌ها می‌دهد (برای عوض کردن تاریخ هم همین).
    ///   - «غیرفعال کردن»: افزونه را از این لایسنس می‌گیرد.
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

        #endregion


        #region Constructor

        // پنجره را برای یک لایسنس می‌سازد و افزونه‌ها را می‌خواند
        public LicenseFeatureList(LicenseInfo license)
        {
            InitializeComponent();

            _license = license;
            txtTitle.Text = "افزونه‌های لایسنس - " + license.CustomerName;

            Loaded += (s, e) => LoadFeatures(0);
        }// End Constructor

        #endregion


        #region Loading Method

        // وضعیت افزونه‌ها را می‌خواند؛ اگر selectFeatureId داده شود همان ردیف دوباره انتخاب می‌شود
        private void LoadFeatures(int selectFeatureId)
        {
            try
            {
                var features = _featureService.GetForLicense(_license.LicenseId);

                gridFeatures.ItemsSource = features;
                gridFeatures.SelectedItem = features.FirstOrDefault(x => x.FeatureId == selectFeatureId);
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("خواندن افزونه‌ها انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Method

        #endregion


        #region Event Handlers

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


        // با تغییر تاریخ، معادل شمسی زیرش نشان داده می‌شود
        private void datePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            txtStartDatePersian.Text = PersianHelper.ToPersian(dpStartDate.SelectedDate);
            txtExpirationDatePersian.Text = PersianHelper.ToPersian(dpExpirationDate.SelectedDate);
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