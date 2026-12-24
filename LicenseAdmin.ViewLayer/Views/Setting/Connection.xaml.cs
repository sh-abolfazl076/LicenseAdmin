// System
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

// Internal
using LicenseAdmin.DataLayer.Context;
using LicenseAdmin.ViewLayer.Container;

namespace LicenseAdmin.ViewLayer.Views.Setting
{
    /// <summary>
    /// دریافت، تست و ذخیره اطلاعات اتصال دیتابیس.
    /// </summary>
    public partial class Connection : Window
    {
        public Connection()
        {
            InitializeComponent();

            ConnectionSetting current = ApplicationStore.Instance.Connection;

            // رمز عمداً پر نمی‌شود
            txtServer.Text = current.Server;
            txtDatabase.Text = current.Database ?? "LicenseServerDb";
            txtUser.Text = current.User;
        }// End Constructor

        // تست اتصال و ذخیره در صورت موفقیت
        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            var setting = new ConnectionSetting
            {
                Server = txtServer.Text.Trim(),
                Database = txtDatabase.Text.Trim(),
                User = txtUser.Text.Trim(),
                Password = txtPassword.Password
            };

            btnSave.IsEnabled = false;
            string error = await Task.Run(() => ApplicationStore.Instance.TestConnection(setting));
            btnSave.IsEnabled = true;

            // کاربر هنگام تست پنجره را بسته است
            if (!IsVisible) return;

            if (error != null)
            {
                CustomMessageBox.Show("اتصال برقرار نشد:" + Environment.NewLine + error,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
                return;
            }

            if (!ApplicationStore.Instance.Save(setting))
                CustomMessageBox.Show("اتصال برقرار است ولی تنظیمات ذخیره نشد.",
                    "هشدار", CustomMessageType.Warning, CustomMessageButtons.OK);

            DialogResult = true;
        }// End Event

        // با کشیدن پنجره آن را جابه‌جا می‌کند
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }// End Event

    }// A.End Class
}