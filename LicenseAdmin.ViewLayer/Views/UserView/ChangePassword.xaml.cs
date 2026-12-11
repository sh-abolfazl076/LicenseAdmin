// System
using System;
using System.Windows;

// Internal
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.ViewLayer.Container;

namespace LicenseAdmin.ViewLayer.Views.UserView
{
    /// <summary>
    /// تغییر رمز کاربری که الان وارد شده است (هر کاربری می‌تواند رمز خودش را عوض کند).
    ///
    /// رمز فعلی، رمز جدید و تکرارش گرفته می‌شود و به UserService.ChangeMyPassword داده می‌شود؛
    /// قانون‌ها (رمز فعلی درست باشد، رمز جدید دست‌کم ۴ نویسه) آنجا بررسی می‌شوند.
    /// بعد از ذخیره موفق پنجره بسته می‌شود؛ پیام موفقیت نشان داده نمی‌شود.
    /// </summary>
    public partial class ChangePassword : Window
    {
        #region Fields

        private readonly UserService _userService = new UserService();

        #endregion


        #region Constructor

        public ChangePassword()
        {
            InitializeComponent();
        }// End Constructor

        #endregion


        #region Event Handlers

        // رمز را عوض می‌کند
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (pwdNew.Password != pwdRepeat.Password)
            {
                CustomMessageBox.Show("رمز جدید و تکرار آن یکی نیستند.", "هشدار",
                    CustomMessageType.Warning, CustomMessageButtons.OK);
                pwdRepeat.Focus();
                return;
            }

            try
            {
                // null یعنی انجام شد ، وگرنه دلیل انجام نشدن
                string error = _userService.ChangeMyPassword(pwdOld.Password, pwdNew.Password);

                if (error != null)
                {
                    CustomMessageBox.Show(error, "هشدار", CustomMessageType.Warning, CustomMessageButtons.OK);
                    return;
                }

                DialogResult = true;
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("تغییر رمز انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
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