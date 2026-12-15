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
    ///   Delete                -> حذف مشتری؛ فقط اگر لایسنس یا پیام نداشته باشد (null = حذف شد، وگرنه متن دلیل).
    ///   GetCount / GetActiveCount / GetInactiveCount -> تعداد کل، فعال و غیرفعال برای کارت‌های بالای لیست.
    /// </summary>
    public class CustomerService
    {
        private readonly CustomerRepo _customerRepository = new CustomerRepo();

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

            // در حالت ویرایش، اگر مشتری در این فاصله حذف شده باشد نباید «ذخیره موفق» نشان داده شود
            if (info.CustomerId != 0 && _customerRepository.GetById(info.CustomerId) == null)
                return "این مشتری پیدا نشد؛ ممکن است قبلاً حذف شده باشد.";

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


        /// <summary>
        /// مشتری را حذف می‌کند و مثل Save یک متن برمی‌گرداند: null یعنی حذف شد،
        /// در غیر این صورت دلیلِ حذف نشدن که فرم همان را به کاربر نشان می‌دهد.
        /// قانون‌ها: مشتری باید وجود داشته باشد؛ مشتری‌ای که لایسنس دارد یا برایش پیام/نظرسنجی ثبت شده
        /// حذف نمی‌شود (چون سابقه لایسنس و دستگاه‌ها از بین می‌رود)؛ برای آن‌ها باید «غیرفعال کردن» استفاده شود.
        /// </summary>
        public string Delete(int customerId)
        {
            if (_customerRepository.GetById(customerId) == null)
                return "این مشتری پیدا نشد؛ ممکن است قبلاً حذف شده باشد.";

            if (_customerRepository.HasLicenses(customerId))
                return "برای این مشتری لایسنس ثبت شده است و حذف نمی‌شود." + Environment.NewLine +
                       "اگر دیگر نیازی به او ندارید، مشتری را غیرفعال کنید.";

            if (_customerRepository.HasAnnouncements(customerId))
                return "برای این مشتری پیام یا نظرسنجی ثبت شده است و حذف نمی‌شود." + Environment.NewLine +
                       "اگر دیگر نیازی به او ندارید، مشتری را غیرفعال کنید.";

            _customerRepository.Delete(customerId);

            return null;
        }// End Method


        // تعداد همه مشتری‌ها (کارت «کل مشتری‌ها»)
        public int GetCount()
        {
            return _customerRepository.GetCount();
        }// End Method


        // تعداد مشتری‌های فعال (کارت «فعال»)
        public int GetActiveCount()
        {
            return _customerRepository.GetActiveCount();
        }// End Method


        // تعداد مشتری‌های غیرفعال (کارت «غیرفعال»)
        public int GetInactiveCount()
        {
            return _customerRepository.GetInactiveCount();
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