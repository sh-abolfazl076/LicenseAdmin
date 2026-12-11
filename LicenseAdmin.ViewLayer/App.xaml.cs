using System;
using System.Windows;
using LicenseAdmin.BusinessLayer.Services;


namespace LicenseAdmin.ViewLayer
{
    /// <summary>
    /// Application entry point.
    /// </summary>
    public partial class App : Application
    {
        private LicenseApiHost _licenseApiHost;

        public App()
        {
            Startup +=
                Application_Startup;

            Exit +=
                Application_Exit;
        }

        private void Application_Startup(
            object sender,
            StartupEventArgs e)
        {
            try
            {
                _licenseApiHost =
                    new LicenseApiHost();

                _licenseApiHost.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "سرور لایسنس اجرا نشد." +
                    Environment.NewLine +
                    Environment.NewLine +
                    ex.Message,
                    "خطای سرور لایسنس",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Shutdown();
            }
        }

        private void Application_Exit(
            object sender,
            ExitEventArgs e)
        {
            if (_licenseApiHost == null)
            {
                return;
            }

            _licenseApiHost.Stop();

            _licenseApiHost = null;
        }
    }
}