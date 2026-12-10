// System
// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.ViewLayer.Container;
using System;
using System.Globalization;
using System.Windows;

namespace LicenseAdmin.ViewLayer.Views.SettingView
{
    /// <summary>
    /// فرم افزودن یا ویرایش یک تنظیم سرور.
    ///
    /// یک فرم برای دو کار:
    ///   - new AddOrEditSetting()          -> تنظیم جدید (کلید، کلید لایسنس اختیاری، مقدار، توضیح).
    ///   - new AddOrEditSetting(setting)   -> ویرایش؛ کلید و لایسنس فقط خواندنی‌اند و
    ///                                        فقط مقدار و توضیح عوض می‌شوند.
    ///
    /// رمز پشتیبان (SupportPanelPasswordHash): خود رمز را بنویس؛ هنگام ذخیره هش می‌شود.
    /// در ویرایش، خالی گذاشتن مقدار یعنی همان رمز قبلی بماند (هش هرگز نشان داده نمی‌شود).
    ///
    /// قانون‌ها (کلید لازم است، یکتایی، وجود لایسنس) در SettingService.Save بررسی می‌شوند
    /// و اگر مشکلی باشد همان متن نشان داده می‌شود. بعد از ذخیره موفق DialogResult = true
    /// می‌شود. پیام موفقیت نشان داده نمی‌شود؛ فقط مشکل‌ها گفته می‌شوند.
    /// </summary>
    public partial class AddOrEditSetting : Window
    {
        #region Fields

        private readonly SettingService _settingService = new SettingService();

        // تنظیم در حال ویرایش (در حالت افزودن null است)
        private readonly SettingInfo _setting;

        #endregion


        #region Constructor

        // حالت افزودن
        public AddOrEditSetting()
        {
            InitializeComponent();

            Title = "تنظیم جدید";
        }// End Constructor


        // حالت ویرایش
        public AddOrEditSetting(SettingInfo setting)
        {
            InitializeComponent();

            _setting = setting;
            Title = "ویرایش تنظیم";

            // کلید و لایسنس بعد از ساخت عوض نمی‌شوند
            txtKey.Text = setting.SettingKey;
            txtKey.IsReadOnly = true;
            txtLicenseKey.Text = setting.LicenseKey;
            txtLicenseKey.IsReadOnly = true;
            txtDescription.Text = setting.Description;

            if (setting.IsPassword)
            {
                // هش نشان داده نمی‌شود؛ خالی = رمز قبلی بماند
                lblValue.Text = "رمز جدید (خالی = بدون تغییر؛ هنگام ذخیره هش می‌شود)";
                txtValue.Text = string.Empty;
            }
            else
            {
                txtValue.Text = setting.SettingValue;
            }
        }// End Constructor

        #endregion


        #region Event Handlers

        // اطلاعات فرم را برمی‌دارد و ذخیره می‌کند
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            SettingInfo info = new SettingInfo
            {
                SettingId = _setting == null ? 0 : _setting.SettingId,
                SettingKey = txtKey.Text.Trim(),
                LicenseKey = txtLicenseKey.Text.Trim(),
                SettingValue = txtValue.Text,
                Description = txtDescription.Text.Trim()
            };

            try
            {
                // null یعنی ذخیره شد ، وگرنه دلیل ذخیره نشدن
                string error = _settingService.Save(info);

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