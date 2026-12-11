// System
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.ViewLayer.Container;

namespace LicenseAdmin.ViewLayer.Views.FeatureView
{
    /// <summary>
    /// فهرست افزونه‌ها (جدول Features) مثل BARCODE یا SMS.
    ///
    /// افزونه‌ها اینجا تعریف می‌شوند و بعد از پنجره «لایسنس‌ها ← افزونه‌ها» به هر لایسنس داده می‌شوند.
    /// پنجره از MainWindow با ShowDialog باز می‌شود و این کارها را دارد:
    ///   - جستجو (با Enter یا دکمه «جستجو») در کد، نام و توضیح.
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

        #endregion


        #region Constructor

        public FeatureList()
        {
            InitializeComponent();

            Loaded += (s, e) => LoadFeatures();
        }// End Constructor

        #endregion


        #region Loading Method

        // افزونه‌ها را با متن جستجو می‌خواند (متن خالی = همه) و در گرید می‌گذارد
        private void LoadFeatures()
        {
            try
            {
                var features = _featureService.Search(txtSearch.Text);

                gridFeatures.ItemsSource = features;
                txtCount.Text = "تعداد: " + features.Count;
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("خواندن افزونه‌ها انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Method

        #endregion


        #region Event Handlers

        // با Enter در کادر جستجو، جستجو انجام می‌شود
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                LoadFeatures();
        }// End Event


        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            LoadFeatures();
        }// End Event


        // جستجو را پاک می‌کند و همه را دوباره می‌خواند
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            LoadFeatures();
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
                source = System.Windows.Media.VisualTreeHelper.GetParent(source);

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

            if (feature != null)
                txtStatusButton.Text = feature.IsActive ? "غیرفعال کردن" : "فعال کردن";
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

    }// A.End Class
}