// System
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

// Internal
using Accounting.DataLayer.EntityModel;

namespace LicenseAdmin.DataLayer.Services
{
    /// <summary>
    /// دسترسی به جدول لایسنس‌ها (Licenses).
    ///
    /// فقط خواندن و نوشتن ساده با EF؛ هیچ قانون کسب‌وکاری در این کلاس نیست
    /// (قوانین در LicenseService هستند).
    ///
    /// تغییرها نسبت به نسخه قبل:
    ///   - Update: ویرایش تاریخ‌ها، سقف دستگاه و اطلاعات پشتیبانی.
    ///   - UpdateStatus: حالا ستون Status و IsActive هر دو را عوض می‌کند.
    ///   - GetByPackageNumber: لایسنس‌های مشتری با «شماره بسته» (برای پنل پشتیبان).
    ///   - GetExpiredSupportCount: تعداد لایسنس‌هایی که پشتیبانی‌شان تمام شده (داشبورد).
    /// </summary>
    public class LicenseRepository
    {
        // لایسنس جدید اضافه می‌کند
        public void Add(Licenses license)
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                context.Licenses.Add(license);
                context.SaveChanges();
            }
        }// End Method


        // همه لایسنس‌ها با اطلاعات مشتری (جدیدترین اول)
        public List<Licenses> GetAll()
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                return context.Licenses
                    .Include(x => x.Customers)
                    .OrderByDescending(x => x.CreatedAt)
                    .ToList();
            }
        }// End Method


        // یک لایسنس با شناسه
        public Licenses GetById(int licenseId)
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                return context.Licenses
                    .Include(x => x.Customers)
                    .FirstOrDefault(x => x.LicenseId == licenseId);
            }
        }// End Method


        // یک لایسنس با سریال
        public Licenses GetByLicenseKey(string licenseKey)
        {
            if (string.IsNullOrWhiteSpace(licenseKey))
                return null;

            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                string value = licenseKey.Trim();

                return context.Licenses
                    .Include(x => x.Customers)
                    .FirstOrDefault(x => x.LicenseKey == value);
            }
        }// End Method


        // لایسنس‌های مشتری با شماره بسته (فعال‌ها و جدیدترین‌ها اول)
        public List<Licenses> GetByPackageNumber(long packageNumber)
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                return context.Licenses
                    .Include(x => x.Customers)
                    .Where(x => x.Customers.PackageNumber == packageNumber)
                    .OrderByDescending(x => x.IsActive)
                    .ThenByDescending(x => x.ExpirationDate)
                    .ToList();
            }
        }// End Method


        // آیا این سریال قبلاً ثبت شده است
        public bool ExistsByLicenseKey(string licenseKey)
        {
            if (string.IsNullOrWhiteSpace(licenseKey))
                return false;

            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                string value = licenseKey.Trim();
                return context.Licenses.Any(x => x.LicenseKey == value);
            }
        }// End Method


        // جستجو در سریال، نام مشتری، کد مشتری و شماره بسته
        public List<Licenses> Search(string searchText)
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                string value = (searchText ?? string.Empty).Trim();

                long packageNumber;
                bool isPackageNumber = long.TryParse(value, out packageNumber);

                int customerCode;
                bool isCustomerCode = int.TryParse(value, out customerCode);

                return context.Licenses
                    .Include(x => x.Customers)
                    .Where(x =>
                        x.LicenseKey.Contains(value) ||
                        (x.Customers != null && x.Customers.FirstName.Contains(value)) ||
                        (x.Customers != null && x.Customers.LastName.Contains(value)) ||
                        (x.Customers != null && isCustomerCode &&
                         x.Customers.CustomerCode == customerCode.ToString()) ||
                        (x.Customers != null && isPackageNumber &&
                         x.Customers.PackageNumber == packageNumber))
                    .OrderByDescending(x => x.CreatedAt)
                    .ToList();
            }
        }// End Method


        // ویرایش تاریخ‌ها، سقف دستگاه و اطلاعات پشتیبانی (سریال و مشتری عوض نمی‌شوند)
        public void Update(Licenses license)
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                Licenses existing = context.Licenses
                    .FirstOrDefault(x => x.LicenseId == license.LicenseId);

                if (existing == null)
                    return;

                existing.StartDate = license.StartDate;
                existing.ExpirationDate = license.ExpirationDate;
                existing.MaxDevices = license.MaxDevices;
                existing.IsUnlimitedDevices = license.IsUnlimitedDevices;
                existing.TransferLimit = license.TransferLimit;
                existing.SupportPlanName = license.SupportPlanName;
                existing.SupportStartDate = license.SupportStartDate;
                existing.SupportEndDate = license.SupportEndDate;
                existing.UpdatedAt = DateTime.Now;

                context.SaveChanges();
            }
        }// End Method


        // قفل یا فعال کردن لایسنس: ستون Status و IsActive با هم عوض می‌شوند
        public void UpdateStatus(int licenseId, string status, bool isActive)
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                Licenses license = context.Licenses
                    .FirstOrDefault(x => x.LicenseId == licenseId);

                if (license == null)
                    return;

                license.Status = status;
                license.IsActive = isActive;
                license.UpdatedAt = DateTime.Now;

                context.SaveChanges();
            }
        }// End Method


        // تعداد همه لایسنس‌ها
        public int GetCount()
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                return context.Licenses.Count();
            }
        }// End Method


        // تعداد لایسنس‌های فعال
        public int GetActiveCount()
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                return context.Licenses.Count(x => x.IsActive);
            }
        }// End Method


        // تعداد لایسنس‌های قفل‌شده
        public int GetInactiveCount()
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                return context.Licenses.Count(x => !x.IsActive);
            }
        }// End Method


        // تعداد لایسنس‌هایی که تاریخ پشتیبانی‌شان گذشته است
        public int GetExpiredSupportCount()
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                DateTime now = DateTime.Now;

                return context.Licenses.Count(x =>
                    x.SupportEndDate != null &&
                    x.SupportEndDate < now);
            }
        }// End Method

    }// A.End Class
}