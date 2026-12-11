// System
using System;
using System.Windows;

// Internal
using LicenseAdmin.BusinessLayer.Services;

namespace LicenseAdmin.ViewLayer
{
    /// <summary>
    /// نقطه ورود برنامه LicenseAdmin.
    /// مسئولیت راه‌اندازی و مدیریت طول عمر سرور API لایسنس
    /// هنگام شروع و خروج از برنامه را بر عهده دارد.
    /// </summary>
    public partial class App : Application
    {
        #region Fields

        // نمونه سرور API لایسنس
        private LicenseApiHost _licenseApiHost;

        #endregion


        #region Constructor

        /// <summary>
        /// سازنده برنامه؛ رویدادهای شروع و خروج برنامه را ثبت می‌کند
        /// تا سرور API در زمان مناسب راه‌اندازی و متوقف شود.
        /// </summary>
        public App()
        {
            Startup += Application_Startup;
            Exit += Application_Exit;
        }// End Constructor

        #endregion


        #region Application Events

        /// <summary>
        /// هنگام شروع برنامه اجرا می‌شود و سرور API لایسنس را راه‌اندازی می‌کند.
        /// در صورت بروز خطا، پیام مناسب نمایش داده شده و برنامه بسته می‌شود.
        /// </summary>
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            try
            {
                _licenseApiHost = new LicenseApiHost();
                _licenseApiHost.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "سرور لایسنس اجرا نشد." +
                    Environment.NewLine +
                    Environment.NewLine +
                    ex.GetBaseException().Message,
                    "خطای سرور لایسنس",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Shutdown();
            }
        }// End Event


        /// <summary>
        /// هنگام خروج از برنامه اجرا می‌شود و در صورت فعال بودن سرور،
        /// آن را متوقف کرده و مرجع آن را آزاد می‌کند.
        /// </summary>
        private void Application_Exit(object sender, ExitEventArgs e)
        {
            if (_licenseApiHost == null)
                return;

            _licenseApiHost.Stop();
            _licenseApiHost = null;
        }// End Event

        #endregion

    }// A.End Class
}
