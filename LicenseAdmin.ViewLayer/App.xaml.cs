// System
using System;
using System.Threading.Tasks;
using System.Windows;

// Internal
using LicenseAdmin.DataLayer.Context;
using LicenseAdmin.ViewLayer.Container;
using LicenseAdmin.ViewLayer.Views.Login;
using LicenseAdmin.ViewLayer.Views.Setting;
using LicenseAdmin.BusinessLayer.Services;

namespace LicenseAdmin.ViewLayer
{
    /// <summary>
    /// نقطه ورود برنامه: اول اتصال دیتابیس، بعد سرور API لایسنس و سپس پنجره ورود.
    /// </summary>
    public partial class App : Application
    {
        #region Fields

        // نمونه سرور API لایسنس
        private LicenseApiHost _licenseApiHost;

        #endregion

        #region Constructor

        public App()
        {
            Startup += Application_Startup;
            Exit += Application_Exit;
        }// End Constructor

        #endregion

        #region Application Events

        private async void Application_Startup(object sender, StartupEventArgs e)
        {
            // تا باز شدن پنجره ورود، بسته شدن پیام‌ها برنامه را نبندد
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            try
            {
                bool connected = await Task.Run(() =>
                    ApplicationStore.Instance.Load() &&
                    ApplicationStore.Instance.TestConnection(ApplicationStore.Instance.Connection) == null);

                if (!connected && new Connection().ShowDialog() != true)
                {
                    Shutdown();
                    return;
                }

                _licenseApiHost = new LicenseApiHost();
                _licenseApiHost.Start();

                LoginWindow login = new LoginWindow();
                MainWindow = login;
                ShutdownMode = ShutdownMode.OnLastWindowClose;
                login.Show();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("برنامه اجرا نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
                Shutdown();
            }
        }// End Event

        private void Application_Exit(object sender, ExitEventArgs e)
        {
            _licenseApiHost?.Stop();
            _licenseApiHost = null;
        }// End Event

        #endregion

    }// A.End Class
}