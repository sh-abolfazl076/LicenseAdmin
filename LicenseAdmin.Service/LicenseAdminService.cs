// System
using System;
using System.Diagnostics;
using System.ServiceProcess;

// Internal
using LicenseAdmin.DataLayer.Context;
using LicenseAdmin.BusinessLayer.Services;

namespace LicenseAdmin.Service
{
    /// <summary>
    /// سرویس ویندوز: سرور API لایسنس را مستقل از پنل و ورود کاربر اجرا می‌کند.
    /// </summary>
    public class LicenseAdminService : ServiceBase
    {
        private LicenseApiHost _host;

        public LicenseAdminService()
        {
            ServiceName = LicenseApiHost.ServiceName;
            CanShutdown = true;
        }// End Constructor

        // تنظیمات را می‌خواند و API را روشن می‌کند
        public void StartApi()
        {
            // اگر فایل هنوز نیست، در اولین درخواست بعد از ساخته شدن خوانده می‌شود
            if (!ApplicationStore.Instance.Load())
                Trace.TraceWarning("connection.json was not loaded. Save the connection in the admin panel.");

            _host = new LicenseApiHost();
            _host.Start();
        }// End Method

        public void StopApi()
        {
            _host?.Stop();
            _host = null;
        }// End Method

        protected override void OnStart(string[] args)
        {
            // خطاهای برنامه در Windows Event Log ثبت می‌شوند
            Trace.Listeners.Add(new EventLogTraceListener(EventLog));

            try
            {
                StartApi();
            }
            catch (Exception ex)
            {
                Trace.TraceError(ex.ToString());
                throw;
            }
        }// End Method

        protected override void OnStop() => StopApi();// End Method

        protected override void OnShutdown() => StopApi();// End Method

    }// A.End Class
}
