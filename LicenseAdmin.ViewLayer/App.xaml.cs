// System
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

// Internal
using LicenseAdmin.DataLayer.Context;
using LicenseAdmin.ViewLayer.Tray;
using LicenseAdmin.ViewLayer.Container;
using LicenseAdmin.ViewLayer.Views.Login;
using LicenseAdmin.ViewLayer.Views.Setting;

namespace LicenseAdmin.ViewLayer
{
    /// <summary>
    /// نقطه ورود برنامه: اول اتصال دیتابیس و سپس پنجره ورود. سرور API در LicenseAdmin.Service اجرا می‌شود.
    /// </summary>
    public partial class App : Application
    {
        #region Fields

        // آیکن کنار ساعت
        private TrayIcon _trayIcon;

        // جلوگیری از اجرای هم‌زمان دو پنل
        private Mutex _singleInstance;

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

            _singleInstance = new Mutex(true, "LicenseAdmin.Panel", out bool isFirst);

            if (!isFirst)
            {
                CustomMessageBox.Show("پنل از قبل باز است. آیکن آن کنار ساعت ویندوز است.",
                    "LicenseAdmin", CustomMessageType.Information, CustomMessageButtons.OK);
                Shutdown();
                return;
            }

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

                LoginWindow login = new LoginWindow();
                MainWindow = login;
                ShutdownMode = ShutdownMode.OnLastWindowClose;
                login.Show();

                _trayIcon = new TrayIcon();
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
            _trayIcon?.Dispose();
            _singleInstance?.Dispose();
        }// End Event

        #endregion

    }// A.End Class
}