namespace LicenseAdmin.BusinessLayer.Models
{
    /// <summary>
    /// آمار صفحه اصلی (داشبورد).
    ///
    /// فقط داده نگه می‌دارد و توسط DashboardService پر می‌شود.
    /// ExpiredSupportLicenses = تعداد لایسنس‌هایی که تاریخ پشتیبانی‌شان گذشته است.
    /// </summary>
    public class DashboardInfo
    {
        public int TotalCustomers { get; set; }
        public int ActiveCustomers { get; set; }
        public int InactiveCustomers { get; set; }
        public int ActiveLicenses { get; set; }
        public int InactiveLicenses { get; set; }
        public int ExpiredSupportLicenses { get; set; }
    }// A.End Class
}