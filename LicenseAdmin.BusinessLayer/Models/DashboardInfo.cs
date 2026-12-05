namespace LicenseAdmin.BusinessLayer.Models
{
    public class DashboardInfo
    {
        public int TotalCustomers { get; set; }

        public int ActiveCustomers { get; set; }

        public int InactiveCustomers { get; set; }

        public int ActiveLicenses { get; set; }

        public int InactiveLicenses { get; set; }
    }
}