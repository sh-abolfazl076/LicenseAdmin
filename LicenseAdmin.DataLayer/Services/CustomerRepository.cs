// System
using System;
using System.Collections.Generic;
using System.Linq;

// Internal
using Accounting.DataLayer.EntityModel;

namespace LicenseAdmin.DataLayer.Services
{
    /// <summary>
    /// دسترسی به جدول مشتری‌ها (Customers).
    ///
    /// فقط خواندن و نوشتن ساده با EF؛ قانون‌های کسب‌وکار (مثل لازم بودن نام) در
    /// CustomerService هستند. زمان‌ها به وقت UTC در دیتابیس ذخیره می‌شوند.
    ///
    /// متدها:
    ///   GetById            -> یک مشتری با شناسه (اگر نبود null).
    ///   GetByPackageNumber -> مشتری با شماره بسته (برای پنل پشتیبان؛ اگر نبود null).
    ///   Search             -> لیست مشتری‌ها؛ متن جستجو خالی باشد همه را می‌دهد.
    ///                         onlyActive = true فقط مشتری‌های فعال را می‌دهد.
    ///   GetNextCustomerCode-> کد بعدی مشتری (بیشترین کد + 1 ؛ شروع از 1000).
    ///   PackageNumberExists-> آیا این شماره بسته برای مشتری دیگری ثبت شده است.
    ///   Create             -> مشتری جدید را با کد خودکار ذخیره می‌کند.
    ///   Update             -> اطلاعات یک مشتری را ویرایش می‌کند (کد و وضعیت عوض نمی‌شوند).
    ///   UpdateStatus       -> مشتری را فعال یا غیرفعال می‌کند.
    ///   GetCount / GetActiveCount / GetInactiveCount -> تعدادها برای داشبورد.
    /// </summary>
    public class CustomerRepository
    {
        // یک مشتری با شناسه
        public Customers GetById(int customerId)
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                return context.Customers.FirstOrDefault(x => x.CustomerId == customerId);
            }
        }// End Method


        // مشتری با شماره بسته (شماره بسته یکتاست)
        public Customers GetByPackageNumber(long packageNumber)
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                return context.Customers.FirstOrDefault(x => x.PackageNumber == packageNumber);
            }
        }// End Method


        // جستجو در کد مشتری، شماره بسته، نام، نام خانوادگی، موبایل و تلفن
        public List<Customers> Search(string searchText, bool onlyActive)
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                IQueryable<Customers> query = context.Customers;

                if (onlyActive)
                    query = query.Where(x => x.IsActive);

                string value = (searchText ?? string.Empty).Trim();

                if (value.Length > 0)
                {
                    // اگر متن عدد باشد با شماره بسته هم مقایسه می‌شود
                    long packageNumber;
                    bool isNumber = long.TryParse(value, out packageNumber);

                    query = query.Where(x =>
                        x.CustomerCode == value ||
                        (isNumber && x.PackageNumber == packageNumber) ||
                        x.FirstName.Contains(value) ||
                        x.LastName.Contains(value) ||
                        x.Mobile.Contains(value) ||
                        x.Phone.Contains(value));
                }

                return query.OrderBy(x => x.CustomerCode).ToList();
            }
        }// End Method


        // کد بعدی مشتری: بزرگ‌ترین کد عددی + 1 (اگر مشتری‌ای نبود 1000)
        public int GetNextCustomerCode()
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                int maxCode = 999;

                foreach (string text in context.Customers.Select(x => x.CustomerCode).ToList())
                {
                    int code;

                    if (int.TryParse(text, out code) && code > maxCode)
                        maxCode = code;
                }

                return maxCode + 1;
            }
        }// End Method


        // آیا این شماره بسته برای مشتری دیگری ثبت شده؟ (customerId = مشتری فعلی؛ در افزودن 0)
        public bool PackageNumberExists(long packageNumber, int customerId)
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                return context.Customers.Any(x =>
                    x.PackageNumber == packageNumber && x.CustomerId != customerId);
            }
        }// End Method


        // مشتری جدید را ذخیره می‌کند و کد بعدی را به آن می‌دهد
        public Customers Create(Customers customer)
        {
            customer.CustomerCode = GetNextCustomerCode().ToString();

            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                context.Customers.Add(customer);
                context.SaveChanges();
            }

            return customer;
        }// End Method


        // اطلاعات مشتری را ویرایش می‌کند (کد مشتری، وضعیت و تاریخ ساخت دست نمی‌خورند)
        public void Update(Customers customer)
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                Customers existing = context.Customers.FirstOrDefault(x => x.CustomerId == customer.CustomerId);

                if (existing == null)
                    return;

                existing.Name = customer.Name;
                existing.PackageNumber = customer.PackageNumber;
                existing.FirstName = customer.FirstName;
                existing.LastName = customer.LastName;
                existing.NationalId = customer.NationalId;
                existing.Phone = customer.Phone;
                existing.Mobile = customer.Mobile;
                existing.Email = customer.Email;
                existing.Address = customer.Address;
                existing.PostalCode = customer.PostalCode;
                existing.UpdatedAt = DateTime.UtcNow;

                context.SaveChanges();
            }
        }// End Method


        // مشتری را فعال یا غیرفعال می‌کند
        public void UpdateStatus(int customerId, bool isActive)
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                Customers customer = context.Customers.FirstOrDefault(x => x.CustomerId == customerId);

                if (customer == null)
                    return;

                customer.IsActive = isActive;
                customer.UpdatedAt = DateTime.UtcNow;

                context.SaveChanges();
            }
        }// End Method


        // تعداد همه مشتری‌ها
        public int GetCount()
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                return context.Customers.Count();
            }
        }// End Method


        // تعداد مشتری‌های فعال
        public int GetActiveCount()
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                return context.Customers.Count(x => x.IsActive);
            }
        }// End Method


        // تعداد مشتری‌های غیرفعال
        public int GetInactiveCount()
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                return context.Customers.Count(x => !x.IsActive);
            }
        }// End Method

    }// A.End Class
}