using System;
using System.Collections.Generic;
using System.Linq;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.DataLayer.EntityModel;
using LicenseAdmin.DataLayer.Services;

namespace LicenseAdmin.BusinessLayer.Services
{
    public class CustomerService
    {
        private readonly CustomerRepository _customerRepository;

        public CustomerService()
        {
            _customerRepository =
                new CustomerRepository();
        }

        public List<CustomerInfo> GetAll()
        {
            List<Customers> customers =
                _customerRepository.GetAll();

            return customers
                .Select(MapToCustomerInfo)
                .ToList();
        }

        public List<CustomerInfo> GetActive()
        {
            List<Customers> customers =
                _customerRepository.GetActive();

            return customers
                .Select(MapToCustomerInfo)
                .ToList();
        }

        public CustomerInfo GetById(
            int customerId)
        {
            Customers customer =
                _customerRepository.GetById(
                    customerId);

            if (customer == null)
            {
                return null;
            }

            return MapToCustomerInfo(
                customer);
        }

        public List<CustomerInfo> Search(
            string searchText)
        {
            if (string.IsNullOrWhiteSpace(
                searchText))
            {
                return GetAll();
            }

            List<Customers> customers =
                _customerRepository.Search(
                    searchText);

            return customers
                .Select(MapToCustomerInfo)
                .ToList();
        }

        public List<CustomerInfo> SearchActive(
            string searchText)
        {
            if (string.IsNullOrWhiteSpace(
                searchText))
            {
                return GetActive();
            }

            List<Customers> customers =
                _customerRepository.SearchActive(
                    searchText);

            return customers
                .Select(MapToCustomerInfo)
                .ToList();
        }

        public int GetNextCustomerCode()
        {
            return _customerRepository
                .GetMaxCustomerCode() + 1;
        }

        public CustomerInfo Create(
            long? packageNumber,
            string firstName,
            string lastName,
            string nationalId,
            string phone,
            string mobile,
            string email,
            string address,
            string postalCode)
        {
            Customers customer =
                new Customers
                {
                    // Keep the required legacy database field populated.
                    Name =
                        (firstName + " " + lastName).Trim(),

                    PackageNumber =
                        packageNumber,

                    FirstName =
                        firstName,

                    LastName =
                        lastName,

                    NationalId =
                        nationalId,

                    Phone =
                        phone,

                    Mobile =
                        mobile,

                    Email =
                        email,

                    Address =
                        address,

                    PostalCode =
                        postalCode,

                    IsActive =
                        true,

                    CreatedAt =
                        DateTime.Now
                };

            Customers createdCustomer =
                _customerRepository.Create(
                    customer);

            return MapToCustomerInfo(
                createdCustomer);
        }

        public void Update(
            int customerId,
            long? packageNumber,
            string firstName,
            string lastName,
            string nationalId,
            string phone,
            string mobile,
            string email,
            string address,
            string postalCode)
        {
            Customers customer =
                new Customers
                {
                    CustomerId =
                        customerId,

                    Name =
                        (firstName + " " + lastName).Trim(),

                    PackageNumber =
                        packageNumber,

                    FirstName =
                        firstName,

                    LastName =
                        lastName,

                    NationalId =
                        nationalId,

                    Phone =
                        phone,

                    Mobile =
                        mobile,

                    Email =
                        email,

                    Address =
                        address,

                    PostalCode =
                        postalCode
                };

            _customerRepository.Update(
                customer);
        }

        public void UpdateStatus(
            int customerId,
            bool isActive)
        {
            _customerRepository.UpdateStatus(
                customerId,
                isActive);
        }

        private CustomerInfo MapToCustomerInfo(
            Customers customer)
        {
            return new CustomerInfo
            {
                CustomerId =
                    customer.CustomerId,

                CustomerCode =
                    customer.CustomerCode,

                PackageNumber =
                    customer.PackageNumber,

                FirstName =
                    customer.FirstName,

                LastName =
                    customer.LastName,

                NationalId =
                    customer.NationalId,

                Phone =
                    customer.Phone,

                Mobile =
                    customer.Mobile,

                Email =
                    customer.Email,

                Address =
                    customer.Address,

                PostalCode =
                    customer.PostalCode,

                IsActive =
                    customer.IsActive,

                CreatedAt =
                    customer.CreatedAt,

                UpdatedAt =
                    customer.UpdatedAt
            };
        }
    }
}