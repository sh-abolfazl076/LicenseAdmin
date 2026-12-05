using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using LicenseAdmin.DataLayer.EntityModel;

namespace LicenseAdmin.DataLayer.Services
{
    public class LicenseRepository
    {
        public void Add(
            Licenses license)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                context.Licenses.Add(
                    license);

                context.SaveChanges();
            }
        }

        public List<Licenses> GetAll()
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                return context.Licenses
                    .Include(x => x.Customers)
                    .OrderByDescending(
                        x => x.CreatedAt)
                    .ToList();
            }
        }

        public Licenses GetById(
            int licenseId)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                return context.Licenses
                    .Include(x => x.Customers)
                    .FirstOrDefault(x =>
                        x.LicenseId == licenseId);
            }
        }

        public Licenses GetByLicenseKey(
            string licenseKey)
        {
            if (string.IsNullOrWhiteSpace(
                licenseKey))
            {
                return null;
            }

            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                string value =
                    licenseKey.Trim();

                return context.Licenses
                    .Include(x => x.Customers)
                    .FirstOrDefault(x =>
                        x.LicenseKey == value);
            }
        }

        public bool ExistsByLicenseKey(
            string licenseKey)
        {
            if (string.IsNullOrWhiteSpace(
                licenseKey))
            {
                return false;
            }

            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                string value =
                    licenseKey.Trim();

                return context.Licenses
                    .Any(x =>
                        x.LicenseKey == value);
            }
        }

        public List<Licenses> Search(
            string searchText)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                string value =
                    (searchText ?? string.Empty).Trim();

                long packageNumber;

                bool isPackageNumber =
                    long.TryParse(
                        value,
                        out packageNumber);

                int customerCode;

                bool isCustomerCode =
                    int.TryParse(
                        value,
                        out customerCode);

                return context.Licenses
                    .Include(x => x.Customers)
                    .Where(x =>
                        x.LicenseKey.Contains(value) ||

                        (x.Customers != null &&
                         x.Customers.FirstName
                             .Contains(value)) ||

                        (x.Customers != null &&
                         x.Customers.LastName
                             .Contains(value)) ||

                        (x.Customers != null &&
                         isCustomerCode &&
                         x.Customers.CustomerCode ==
                         customerCode.ToString()) ||

                        (x.Customers != null &&
                         isPackageNumber &&
                         x.Customers.PackageNumber ==
                         packageNumber))
                    .OrderByDescending(
                        x => x.CreatedAt)
                    .ToList();
            }
        }

        public void UpdateStatus(
            int licenseId,
            string status,
            bool isActive)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                Licenses license =
                    context.Licenses
                        .FirstOrDefault(x =>
                            x.LicenseId == licenseId);

                if (license == null)
                {
                    return;
                }

                license.IsActive = isActive;

                context.SaveChanges();
            }
        }

        public int GetCount()
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                return context.Licenses.Count();
            }
        }

        public int GetActiveCount()
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                return context.Licenses.Count(
                    x => x.IsActive);
            }
        }

        public int GetInactiveCount()
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                return context.Licenses.Count(
                    x => !x.IsActive);
            }
        }
    }
}