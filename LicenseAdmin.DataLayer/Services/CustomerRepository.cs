using System;
using System.Collections.Generic;
using System.Linq;
using LicenseAdmin.DataLayer.EntityModel;

namespace LicenseAdmin.DataLayer.Services
{
    public class CustomerRepository
    {
        public List<Customers> GetAll()
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                return context.Customers
                    .OrderBy(x => x.CustomerCode)
                    .ToList();
            }
        }

        public List<Customers> GetActive()
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                return context.Customers
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.CustomerCode)
                    .ToList();
            }
        }

        public Customers GetById(
            int customerId)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                return context.Customers
                    .FirstOrDefault(x =>
                        x.CustomerId == customerId);
            }
        }

        public int GetMaxCustomerCode()
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                List<string> customerCodes =
                    context.Customers
                        .Select(x => x.CustomerCode)
                        .ToList();

                int maxCode = 999;

                foreach (string customerCode
                    in customerCodes)
                {
                    int code;

                    if (int.TryParse(
                        customerCode,
                        out code) &&
                        code > maxCode)
                    {
                        maxCode = code;
                    }
                }

                return maxCode;
            }
        }

        // Create customer with a safe customer code.
        // Create customer with the next customer code.
        public Customers Create(
            Customers customer)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                List<string> customerCodes =
                    context.Customers
                        .Select(x => x.CustomerCode)
                        .ToList();

                int maxCode = 999;

                foreach (string customerCode
                    in customerCodes)
                {
                    int code;

                    if (int.TryParse(
                        customerCode,
                        out code) &&
                        code > maxCode)
                    {
                        maxCode = code;
                    }
                }

                int nextCustomerCode =
                    maxCode + 1;

                customer.CustomerCode =
                    nextCustomerCode.ToString();

                context.Customers.Add(customer);

                context.SaveChanges();

                return customer;
            }
        }

        public void Add(
            Customers customer)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                context.Customers.Add(customer);
                context.SaveChanges();
            }
        }

        public void Update(
            Customers customer)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                Customers existingCustomer =
                    context.Customers
                        .FirstOrDefault(x =>
                            x.CustomerId ==
                            customer.CustomerId);

                if (existingCustomer == null)
                {
                    return;
                }

                existingCustomer.PackageNumber =
                    customer.PackageNumber;

                existingCustomer.FirstName =
                    customer.FirstName;

                existingCustomer.LastName =
                    customer.LastName;

                existingCustomer.NationalId =
                    customer.NationalId;

                existingCustomer.Phone =
                    customer.Phone;

                existingCustomer.Mobile =
                    customer.Mobile;

                existingCustomer.Email =
                    customer.Email;

                existingCustomer.Address =
                    customer.Address;

                existingCustomer.PostalCode =
                    customer.PostalCode;

                existingCustomer.UpdatedAt =
                    DateTime.Now;

                context.SaveChanges();
            }
        }

        public void UpdateStatus(
            int customerId,
            bool isActive)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                Customers customer =
                    context.Customers
                        .FirstOrDefault(x =>
                            x.CustomerId ==
                            customerId);

                if (customer == null)
                {
                    return;
                }

                customer.IsActive =
                    isActive;

                customer.UpdatedAt =
                    DateTime.Now;

                context.SaveChanges();
            }
        }

        public List<Customers> Search(
            string searchText)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                string value =
                    searchText.Trim();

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

                return context.Customers
                    .Where(x =>
                        x.FirstName.Contains(value) ||
                        x.LastName.Contains(value) ||
                        (isCustomerCode &&
                         x.CustomerCode ==
                         customerCode.ToString()) ||
                        (isPackageNumber &&
                         x.PackageNumber ==
                         packageNumber))
                    .OrderBy(x => x.CustomerCode)
                    .ToList();
            }
        }

        public List<Customers> SearchActive(
            string searchText)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                string value =
                    searchText.Trim();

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

                return context.Customers
                    .Where(x =>
                        x.IsActive &&
                        (
                            x.FirstName.Contains(value) ||
                            x.LastName.Contains(value) ||
                            (isCustomerCode &&
                             x.CustomerCode ==
                             customerCode.ToString()) ||
                            (isPackageNumber &&
                             x.PackageNumber ==
                             packageNumber)
                        ))
                    .OrderBy(x => x.CustomerCode)
                    .ToList();
            }
        }

        public int GetCount()
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                return context.Customers.Count();
            }
        }

        public int GetActiveCount()
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                return context.Customers.Count(
                    x => x.IsActive);
            }
        }

        public int GetInactiveCount()
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                return context.Customers.Count(
                    x => !x.IsActive);
            }
        }
    }
}