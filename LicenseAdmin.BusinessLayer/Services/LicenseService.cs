using System;
using System.Collections.Generic;
using System.Linq;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.DataLayer.EntityModel;
using LicenseAdmin.DataLayer.Services;

namespace LicenseAdmin.BusinessLayer.Services
{
    public class LicenseService
    {
        private readonly LicenseRepository _licenseRepository;
        private readonly CustomerRepository _customerRepository;

        public LicenseService()
        {
            _licenseRepository =
                new LicenseRepository();

            _customerRepository =
                new CustomerRepository();
        }

        public LicenseInfo CreateLicense(
            int customerId,
            string licenseKey,
            DateTime? startDate,
            DateTime? expirationDate,
            int? maxDevices,
            bool isUnlimitedDevices,
            int? transferLimit)
        {
            Customers customer =
                _customerRepository.GetById(
                    customerId);

            if (customer == null ||
                !customer.IsActive)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(
                licenseKey))
            {
                return null;
            }

            string normalizedLicenseKey =
                licenseKey.Trim();

            if (_licenseRepository
                .ExistsByLicenseKey(
                    normalizedLicenseKey))
            {
                return null;
            }

            if (!startDate.HasValue ||
                !expirationDate.HasValue)
            {
                return null;
            }

            if (expirationDate.Value <
                startDate.Value)
            {
                return null;
            }

            if (!isUnlimitedDevices)
            {
                if (!maxDevices.HasValue ||
                    maxDevices.Value <= 0)
                {
                    return null;
                }
            }
            else
            {
                maxDevices = null;
            }

            if (transferLimit.HasValue &&
                transferLimit.Value < 0)
            {
                return null;
            }

            Licenses license = new Licenses
            {
                CustomerId =
                    customerId,

                LicenseKey =
                    normalizedLicenseKey,

                Status =
                    "Active",

                IssuedAt =
                    DateTime.Now,

                StartDate =
                    startDate,

                ExpirationDate =
                    expirationDate,

                MaxDevices =
                    maxDevices,

                IsUnlimitedDevices =
                    isUnlimitedDevices,

                TransferLimit =
                    transferLimit,

                IsActive =
                    true,

                CreatedAt =
                    DateTime.Now
            };

            _licenseRepository.Add(
                license);

            Licenses createdLicense =
                _licenseRepository.GetById(
                    license.LicenseId);

            if (createdLicense == null)
            {
                return null;
            }

            return MapToLicenseInfo(
                createdLicense);
        }

        public List<LicenseInfo> GetAll()
        {
            List<Licenses> licenses =
                _licenseRepository.GetAll();

            return licenses
                .Select(MapToLicenseInfo)
                .ToList();
        }

        public LicenseInfo GetById(
            int licenseId)
        {
            Licenses license =
                _licenseRepository.GetById(
                    licenseId);

            if (license == null)
            {
                return null;
            }

            return MapToLicenseInfo(
                license);
        }

        public List<LicenseInfo> Search(
            string searchText)
        {
            if (string.IsNullOrWhiteSpace(
                searchText))
            {
                return GetAll();
            }

            List<Licenses> licenses =
                _licenseRepository.Search(
                    searchText);

            return licenses
                .Select(MapToLicenseInfo)
                .ToList();
        }

        public void UpdateStatus(
            int licenseId,
            bool isActive)
        {
            string status =
                isActive
                    ? "Active"
                    : "Inactive";

            _licenseRepository.UpdateStatus(
                licenseId,
                status,
                isActive);
        }

        private LicenseInfo MapToLicenseInfo(
            Licenses license)
        {
            string customerName =
                string.Empty;

            if (license.Customers != null)
            {
                customerName =
                    (license.Customers.FirstName +
                     " " +
                     license.Customers.LastName)
                    .Trim();
            }

            return new LicenseInfo
            {
                LicenseId =
                    license.LicenseId,

                CustomerId =
                    license.CustomerId,

                CustomerCode =
                    license.Customers != null
                        ? license.Customers.CustomerCode
                        : string.Empty,

                PackageNumber =
                    license.Customers != null
                        ? license.Customers.PackageNumber
                        : null,

                CustomerName =
                    customerName,

                LicenseKey =
                    license.LicenseKey,

                Status =
                    license.Status,

                IssuedAt =
                    license.IssuedAt,

                StartDate =
                    license.StartDate,

                ExpirationDate =
                    license.ExpirationDate,

                MaxDevices =
                    license.MaxDevices,

                IsUnlimitedDevices =
                    license.IsUnlimitedDevices,

                TransferLimit =
                    license.TransferLimit,

                IsActive =
                    license.IsActive,

                CreatedAt =
                    license.CreatedAt
            };
        }
    }
}