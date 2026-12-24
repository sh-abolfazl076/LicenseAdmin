// System
using System;
using System.Diagnostics;
using System.ServiceProcess;

namespace LicenseAdmin.Service
{
    /// <summary>
    /// نقطه ورود: به صورت سرویس ویندوز، یا برای تست به صورت برنامه معمولی.
    /// </summary>
    internal static class Program
    {
        private static void Main()
        {
            var service = new LicenseAdminService();

            if (!Environment.UserInteractive)
            {
                ServiceBase.Run(service);
                return;
            }

            // اجرای دستی (Visual Studio یا دوبار کلیک)
            Trace.Listeners.Add(new ConsoleTraceListener());

            try
            {
                service.StartApi();
                Console.WriteLine("LicenseAdmin API is running. Press Enter to stop.");
                Console.ReadLine();
                service.StopApi();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.GetBaseException().Message);
                Console.ReadLine();
            }
        }// End Method

    }// A.End Class
}
