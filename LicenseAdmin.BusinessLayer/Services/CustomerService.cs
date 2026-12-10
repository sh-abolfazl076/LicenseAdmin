// System
using System;
using System.Collections.Generic;
using System.Linq;

// Internal
using Accounting.DataLayer.EntityModel;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.DataLayer.Services;

namespace LicenseAdmin.BusinessLayer.Services
{
    /// <summary>
    /// منطق کار با مشتری‌ها؛ بین فرم‌ها (CustomerList و AddOrEditCustomer) و CustomerRepository.
    ///
    /// Save به‌جای true/false یک متن برمی‌گرداند (مثل Login در AuthenticationService):
    /// null یعنی ذخیره شد، در غیر این صورت دلیلِ ذخیره نشدن که فرم همان را نشان می‌دهد.
    /// قانون‌ها: دست‌کم یکی از نام یا نام خانوادگی لازم است؛ شماره بسته (اگر نوشته شده)
    /// باید بزرگ‌تر از صفر و برای مشتری دیگری ثبت نشده باشد.
    ///
    /// متدها:
    ///   Search                -> لیست مشتری‌ها (متن خالی = همه).
    ///   GetByPackageNumber    -> مشتری با شماره بسته (برای پنل پشتیبان؛ اگر نبود null).
    ///   SearchActive          -> مثل Search ولی فقط مشتری‌های فعال (برای انتخاب مشتری در ساخت لایسنس).
    ///   GetNextCustomerCode   -> کدی که مشتری جدید می‌گیرد (برای نمایش در فرم).
    ///   Save                  -> افزودن (CustomerId = 0) یا ویرایش؛ null = موفق.
    ///   UpdateStatus          -> فعال یا غیرفعال کردن مشتری.
    /// </summary>
    public class CustomerService
    {
        private readonly CustomerRepository _customerRepository = new CustomerRepository();

        // لیست مشتری‌ها؛ متن جستجو خالی باشد همه را می‌دهد
        public List<CustomerInfo> Search(string searchText)
        {
            return _customerRepository.Search(searchText, false).Select(MapToInfo).ToList();
        }// End Method


        // فقط مشتری‌های فعال
        public List<CustomerInfo> SearchActive(string searchText)
        {
            return _customerRepository.Search(searchText, true).Select(MapToInfo).ToList();
        }// End Method


        // مشتری با شماره بسته؛ اگر پیدا نشد null
        public CustomerInfo GetByPackageNumber(long packageNumber)
        {
            Customers customer = _customerRepository.GetByPackageNumber(packageNumber);

            return customer == null ? null : MapToInfo(customer);
        }// End Method


        // کد مشتری بعدی
        public int GetNextCustomerCode()
        {
            return _customerRepository.GetNextCustomerCode();
        }// End Method


        // مشتری را اضافه یا ویرایش می‌کند؛ null یعنی موفق ، وگرنه متن خطا
        public string Save(CustomerInfo info)
        {
            string firstName = (info.FirstName ?? string.Empty).Trim();
            string lastName = (info.LastName ?? string.Empty).Trim();

            if (firstName.Length == 0 && lastName.Length == 0)
                return "نام یا نام خانوادگی را وارد کنید.";

            if (info.PackageNumber.HasValue)
            {
                if (info.PackageNumber.Value <= 0)
                    return "شماره بسته باید یک عدد بزرگ‌تر از صفر باشد.";

                if (_customerRepository.PackageNumberExists(info.PackageNumber.Value, info.CustomerId))
                    return "این شماره بسته برای مشتری دیگری ثبت شده است.";
            }

            Customers customer = new Customers
            {
                CustomerId = info.CustomerId,

                // ستون Name در دیتابیس اجباری است؛ همان نام کامل را می‌گذاریم
                Name = (firstName + " " + lastName).Trim(),
                FirstName = firstName,
                LastName = lastName,
                PackageNumber = info.PackageNumber,
                NationalId = info.NationalId,
                Phone = info.Phone,
                Mobile = info.Mobile,
                Email = info.Email,
                Address = info.Address,
                PostalCode = info.PostalCode
            };

            if (info.CustomerId == 0)
            {
                customer.IsActive = true;
                customer.CreatedAt = DateTime.UtcNow;
                _customerRepository.Create(customer);
            }
            else
            {
                _customerRepository.Update(customer);
            }

            return null;
        }// End Method


        // مشتری را فعال یا غیرفعال می‌کند
        public void UpdateStatus(int customerId, bool isActive)
        {
            _customerRepository.UpdateStatus(customerId, isActive);
        }// End Method


        // یک ردیف دیتابیس را به CustomerInfo تبدیل می‌کند
        private CustomerInfo MapToInfo(Customers customer)
        {
            return new CustomerInfo
            {
                CustomerId = customer.CustomerId,
                CustomerCode = customer.CustomerCode,
                PackageNumber = customer.PackageNumber,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                NationalId = customer.NationalId,
                Phone = customer.Phone,
                Mobile = customer.Mobile,
                Email = customer.Email,
                Address = customer.Address,
                PostalCode = customer.PostalCode,
                IsActive = customer.IsActive,
                CreatedAt = customer.CreatedAt,
                UpdatedAt = customer.UpdatedAt
            };
        }// End Method

    }// A.End Class
}