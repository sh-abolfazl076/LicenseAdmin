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
    /// فقط خواندن و نوشتن ساده با EF؛ قانون‌های کسب‌وکار (مثل لازم بودن نام یا ممنوع بودن حذف)
    /// در CustomerService هستند. زمان‌ها به وقت UTC در دیتابیس ذخیره می‌شوند.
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
    ///   HasLicenses        -> آیا برای این مشتری لایسنس ثبت شده است.
    ///   HasAnnouncements   -> آیا برای این مشتری پیام یا نظرسنجی ثبت شده است.
    ///   Delete             -> مشتری را از دیتابیس پاک می‌کند (قانون‌های حذف در CustomerService است).
    ///   GetCount / GetActiveCount / GetInactiveCount -> تعدادها برای داشبورد و کارت‌های لیست.
    /// </summary>
    public class CustomerRepo
    {
        // یک مشتری با شناسه
        public Customers GetById(int customerId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.Customers.FirstOrDefault(x => x.CustomerId == customerId);
            }
        }// End Method


        // مشتری با شماره بسته (شماره بسته یکتاست)
        public Customers GetByPackageNumber(long packageNumber)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.Customers.FirstOrDefault(x => x.PackageNumber == packageNumber);
            }
        }// End Method


        /// <summary>
        /// جستجو در کد مشتری، شماره بسته، نام کامل، نام، نام خانوادگی، کد ملی، موبایل، تلفن و ایمیل.
        /// جستجوی «نام کامل» باعث می‌شود عبارتی مثل «علی رضایی» (نام و نام خانوادگی با هم) هم پیدا شود.
        /// متن خالی همه را می‌دهد و نتیجه بر اساس کد مشتری مرتب است.
        /// onlyActive = true فقط مشتری‌های فعال را برمی‌گرداند (برای انتخاب مشتری در فرم‌های دیگر).
        /// </summary>
        public List<Customers> Search(string searchText, bool onlyActive)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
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
                        x.CustomerCode.Contains(value) ||
                        (isNumber && x.PackageNumber == packageNumber) ||
                        x.Name.Contains(value) ||
                        x.FirstName.Contains(value) ||
                        x.LastName.Contains(value) ||
                        x.NationalId.Contains(value) ||
                        x.Mobile.Contains(value) ||
                        x.Phone.Contains(value) ||
                        x.Email.Contains(value));
                }

                return query.OrderBy(x => x.CustomerCode).ToList();
            }
        }// End Method


        // کد بعدی مشتری: بزرگ‌ترین کد عددی + 1 (اگر مشتری‌ای نبود 1000)
        public int GetNextCustomerCode()
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return GetNextCustomerCode(context);
            }
        }// End Method


        /// <summary>
        /// کد بعدی مشتری را با همان context که از بیرون داده شده حساب می‌کند.
        /// Create از همین متد استفاده می‌کند تا خواندن کد و ذخیره مشتری در یک اتصال انجام شود
        /// و فاصله زمانی بین «گرفتن کد» و «ذخیره» کمتر شود.
        /// </summary>
        private int GetNextCustomerCode(LicenseServerDbEntities context)
        {
            int maxCode = 999;

            foreach (string text in context.Customers.Select(x => x.CustomerCode).ToList())
            {
                int code;

                if (int.TryParse(text, out code) && code > maxCode)
                    maxCode = code;
            }

            return maxCode + 1;
        }// End Method


        // آیا این شماره بسته برای مشتری دیگری ثبت شده؟ (customerId = مشتری فعلی؛ در افزودن 0)
        public bool PackageNumberExists(long packageNumber, int customerId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.Customers.Any(x =>
                    x.PackageNumber == packageNumber && x.CustomerId != customerId);
            }
        }// End Method


        // مشتری جدید را ذخیره می‌کند و کد بعدی را به آن می‌دهد (خواندن کد و ذخیره در یک context)
        public Customers Create(Customers customer)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                customer.CustomerCode = GetNextCustomerCode(context).ToString();

                context.Customers.Add(customer);
                context.SaveChanges();
            }

            return customer;
        }// End Method


        // اطلاعات مشتری را ویرایش می‌کند (کد مشتری، وضعیت و تاریخ ساخت دست نمی‌خورند)
        public void Update(Customers customer)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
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
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                Customers customer = context.Customers.FirstOrDefault(x => x.CustomerId == customerId);

                if (customer == null)
                    return;

                customer.IsActive = isActive;
                customer.UpdatedAt = DateTime.UtcNow;

                context.SaveChanges();
            }
        }// End Method


        // آیا برای این مشتری حداقل یک لایسنس ثبت شده است؟
        public bool HasLicenses(int customerId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.Licenses.Any(x => x.CustomerId == customerId);
            }
        }// End Method


        // آیا حداقل یک پیام یا نظرسنجی مخصوص این مشتری ثبت شده است؟
        public bool HasAnnouncements(int customerId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.Announcements.Any(x => x.CustomerId == customerId);
            }
        }// End Method


        /// <summary>
        /// مشتری را برای همیشه از دیتابیس پاک می‌کند. اگر مشتری پیدا نشود کاری نمی‌کند.
        /// این متد هیچ قانونی بررسی نمی‌کند؛ ممنوع بودن حذف مشتری‌ای که لایسنس یا پیام دارد
        /// در CustomerService.Delete چک می‌شود و فقط بعد از آن این متد صدا زده می‌شود.
        /// </summary>
        public void Delete(int customerId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                Customers customer = context.Customers.FirstOrDefault(x => x.CustomerId == customerId);

                if (customer == null)
                    return;

                context.Customers.Remove(customer);
                context.SaveChanges();
            }
        }// End Method


        // تعداد همه مشتری‌ها
        public int GetCount()
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.Customers.Count();
            }
        }// End Method


        // تعداد مشتری‌های فعال
        public int GetActiveCount()
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.Customers.Count(x => x.IsActive);
            }
        }// End Method


        // تعداد مشتری‌های غیرفعال
        public int GetInactiveCount()
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.Customers.Count(x => !x.IsActive);
            }
        }// End Method

    }// A.End Class
}