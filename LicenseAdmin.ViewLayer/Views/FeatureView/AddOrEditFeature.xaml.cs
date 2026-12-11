// System
using System;
using System.Windows;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.ViewLayer.Container;

namespace LicenseAdmin.ViewLayer.Views.FeatureView
{
    /// <summary>
    /// فرم افزودن یا ویرایش یک افزونه.
    ///
    /// یک فرم برای دو کار:
    ///   - new AddOrEditFeature()          -> افزونه جدید (کد، نام، توضیح، فعال).
    ///   - new AddOrEditFeature(feature)   -> ویرایش؛ کد ثابت است (حسابداری با همین کد افزونه را می‌شناسد).
    ///
    /// قانون‌ها (کد درست و یکتا، نام لازم) در FeatureService.Save بررسی می‌شوند و اگر مشکلی
    /// باشد همان متن نشان داده می‌شود. بعد از ذخیره موفق DialogResult = true می‌شود.
    /// پیام موفقیت نشان داده نمی‌شود؛ فقط مشکل‌ها گفته می‌شوند.
    /// </summary>
    public partial class AddOrEditFeature : Window
    {
        #region Fields

        private readonly FeatureService _featureService = new FeatureService();

        // افزونه در حال ویرایش (در حالت افزودن null است)
        private readonly FeatureInfo _feature;

        #endregion


        #region Constructor

        // حالت افزودن
        public AddOrEditFeature()
        {
            InitializeComponent();

            Title = "افزونه جدید";
        }// End Constructor


        // حالت ویرایش
        public AddOrEditFeature(FeatureInfo feature)
        {
            InitializeComponent();

            _feature = feature;
            Title = "ویرایش افزونه";

            txtCode.Text = feature.Code;
            txtCode.IsReadOnly = true;
            txtName.Text = feature.Name;
            txtDescription.Text = feature.Description;
            chkActive.IsChecked = feature.IsActive;
        }// End Constructor

        #endregion


        #region Event Handlers

        // اطلاعات فرم را برمی‌دارد و ذخیره می‌کند
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            FeatureInfo info = new FeatureInfo
            {
                FeatureId = _feature == null ? 0 : _feature.FeatureId,
                Code = txtCode.Text.Trim(),
                Name = txtName.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                IsActive = chkActive.IsChecked == true
            };

            try
            {
                // null یعنی ذخیره شد ، وگرنه دلیل ذخیره نشدن
                string error = _featureService.Save(info);

                if (error != null)
                {
                    CustomMessageBox.Show(error, "هشدار", CustomMessageType.Warning, CustomMessageButtons.OK);
                    return;
                }

                DialogResult = true;
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("ذخیره‌سازی انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Event


        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }// End Event

        #endregion

    }// A.End Class
}