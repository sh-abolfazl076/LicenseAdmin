// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.DataLayer.Services;

namespace LicenseAdmin.BusinessLayer.Services
{
    /// <summary>
    /// آمار صفحه اصلی (داشبورد) را از دیتابیس جمع می‌کند.
    ///
    /// فقط تعدادها را می‌خواند: مشتری‌ها (کل، فعال، غیرفعال) ، لایسنس‌ها (فعال،
    /// قفل‌شده) و لایسنس‌هایی که پشتیبانی‌شان تمام شده است.
    ///
    /// متد GetDashboardInfo یک DashboardInfo پر شده برمی‌گرداند.
    /// </summary>
    public class DashboardService
    {
        private readonly CustomerRepo _customerRepository = new CustomerRepo();
        private readonly LicenseRepo _licenseRepository = new LicenseRepo();

        // آمار داشبورد را می‌سازد
        public DashboardInfo GetDashboardInfo()
        {
            return new DashboardInfo
            {
                TotalCustomers = _customerRepository.GetCount(),
                ActiveCustomers = _customerRepository.GetActiveCount(),
                InactiveCustomers = _customerRepository.GetInactiveCount(),
                ActiveLicenses = _licenseRepository.GetActiveCount(),
                InactiveLicenses = _licenseRepository.GetInactiveCount(),
                ExpiredSupportLicenses = _licenseRepository.GetExpiredSupportCount()
            };
        }// End Method

    }// A.End Class
}