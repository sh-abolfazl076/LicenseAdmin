using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.DataLayer.Services;

namespace LicenseAdmin.BusinessLayer.Services
{
    public class DashboardService
    {
        private readonly CustomerRepository _customerRepository;
        private readonly LicenseRepository _licenseRepository;

        public DashboardService()
        {
            _customerRepository =
                new CustomerRepository();

            _licenseRepository =
                new LicenseRepository();
        }

        public DashboardInfo GetDashboardInfo()
        {
            return new DashboardInfo
            {
                TotalCustomers =
                    _customerRepository.GetCount(),

                ActiveCustomers =
                    _customerRepository.GetActiveCount(),

                InactiveCustomers =
                    _customerRepository.GetInactiveCount(),

                ActiveLicenses =
                    _licenseRepository.GetActiveCount(),

                InactiveLicenses =
                    _licenseRepository.GetInactiveCount()
            };
        }
    }
}