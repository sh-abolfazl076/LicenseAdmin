// System
using System;
using System.Windows;

// Internal
using LicenseAdmin.ViewLayer.Container;
using LicenseAdmin.BusinessLayer.Services;

namespace LicenseAdmin.ViewLayer.Views.Login
{
    /// <summary>
    /// دریافت و بررسی رمز مدیر کل پیش از باز شدن فرم اتصال.
    /// </summary>
    public partial class AdminCheck : Window
    {
        public AdminCheck()
        {
            InitializeComponent();
            Loaded += (s, e) => txtUsername.Focus();
        }// End Constructor

        // بررسی نام کاربری و رمز مدیر کل
        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            string error;

            try
            {
                error = new AuthenticationService().CheckSuperAdmin(txtUsername.Text, txtPassword.Password);
            }
            catch (Exception ex)
            {
                error = ex.GetBaseException().Message;
            }

            if (error != null)
            {
                CustomMessageBox.Show(error, "خطا", CustomMessageType.Warning, CustomMessageButtons.OK);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            DialogResult = true;
        }// End Event

    }// A.End Class
}