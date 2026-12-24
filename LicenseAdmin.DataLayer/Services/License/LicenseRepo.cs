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
    /// (قوانین در LicenseService هستند). زمان‌های ثبت‌شده به وقت UTC هستند.
    ///
    /// متدها:
    ///   Add                    -> لایسنس جدید.
    ///   Search                 -> لیست لایسنس‌ها با اطلاعات مشتری؛ متن خالی = همه (جدیدترین اول).
    ///   GetById / GetByLicenseKey -> یک لایسنس (اگر نبود null).
    ///   GetByPackageNumber     -> لایسنس‌های یک مشتری با شماره بسته (برای پنل پشتیبان).
    ///   ExistsByLicenseKey     -> آیا این سریال قبلاً ثبت شده.
    ///   Update                 -> ویرایش تاریخ‌ها، سقف دستگاه و اطلاعات پشتیبانی (سریال و مشتری عوض نمی‌شوند).
    ///   UpdateStatus           -> قفل یا فعال کردن؛ ستون Status و IsActive با هم عوض می‌شوند.
    ///   GetCount / GetActiveCount / GetInactiveCount / GetExpiredSupportCount -> تعدادها برای داشبورد و کارت‌های لیست.
    /// </summary>
    public class LicenseRepo
    {
        // لایسنس جدید اضافه می‌کند
        public void Add(Licenses license)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                context.Licenses.Add(license);
                context.SaveChanges();
            }
        }// End Method


        /// <summary>
        /// جستجو در سریال، نام کامل مشتری، نام، نام خانوادگی، کد مشتری و شماره بسته؛ متن خالی همه را می‌دهد.
        /// جستجوی «نام کامل» باعث می‌شود عبارتی مثل «علی رضایی» (نام و نام خانوادگی با هم) هم پیدا شود،
        /// و کد مشتری به‌صورت جزئی جستجو می‌شود. جدیدترین لایسنس‌ها اول می‌آیند.
        /// </summary>
        public List<Licenses> Search(string searchText)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                IQueryable<Licenses> query = context.Licenses.Include(x => x.Customers);

                string value = (searchText ?? string.Empty).Trim();

                if (value.Length > 0)
                {
                    // اگر متن عدد باشد با شماره بسته هم مقایسه می‌شود
                    long packageNumber;
                    bool isNumber = long.TryParse(value, out packageNumber);

                    query = query.Where(x =>
                        x.LicenseKey.Contains(value) ||
                        x.Customers.CustomerCode.Contains(value) ||
                        (isNumber && x.Customers.PackageNumber == packageNumber) ||
                        x.Customers.Name.Contains(value) ||
                        x.Customers.FirstName.Contains(value) ||
                        x.Customers.LastName.Contains(value));
                }

                return query.OrderByDescending(x => x.CreatedAt).ToList();
            }
        }// End Method


        // یک لایسنس با شناسه
        public Licenses GetById(int licenseId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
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

            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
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
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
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

            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                string value = licenseKey.Trim();
                return context.Licenses.Any(x => x.LicenseKey == value);
            }
        }// End Method


        // ویرایش تاریخ‌ها، سقف دستگاه و اطلاعات پشتیبانی (سریال و مشتری عوض نمی‌شوند)
        public void Update(Licenses license)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                Licenses existing = context.Licenses.FirstOrDefault(x => x.LicenseId == license.LicenseId);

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
                existing.UpdatedAt = DateTime.UtcNow;

                context.SaveChanges();
            }
        }// End Method


        // قفل یا فعال کردن لایسنس: ستون Status و IsActive با هم عوض می‌شوند
        public void UpdateStatus(int licenseId, string status, bool isActive)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                Licenses license = context.Licenses.FirstOrDefault(x => x.LicenseId == licenseId);

                if (license == null)
                    return;

                license.Status = status;
                license.IsActive = isActive;
                license.UpdatedAt = DateTime.UtcNow;

                context.SaveChanges();
            }
        }// End Method


        // تعداد همه لایسنس‌ها
        public int GetCount()
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.Licenses.Count();
            }
        }// End Method


        // تعداد لایسنس‌های فعال
        public int GetActiveCount()
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.Licenses.Count(x => x.IsActive);
            }
        }// End Method


        // تعداد لایسنس‌های قفل‌شده
        public int GetInactiveCount()
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.Licenses.Count(x => !x.IsActive);
            }
        }// End Method


        // تعداد لایسنس‌هایی که پشتیبانی‌شان تمام شده (تاریخ پایان قبل از امروز)
        public int GetExpiredSupportCount()
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                // تاریخ پشتیبانی فقط «روز» است، پس با امروز مقایسه می‌شود
                DateTime today = DateTime.Today;

                return context.Licenses.Count(x => x.SupportEndDate != null && x.SupportEndDate < today);
            }
        }// End Method


        // حذف کامل یک لایسنس همراه با اطلاعات وابسته‌اش (دستگاه‌ها، تاریخچه، لاگ، افزونه‌ها، تنظیمات اختصاصی و جواب پیام‌ها)
        // همه در یک تراکنش؛ اگر خطا شد هیچ چیز پاک نمی‌شود
        public void Delete(int licenseId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            using (var transaction = context.Database.BeginTransaction())
            {
                context.AnnouncementAnswers.RemoveRange(context.AnnouncementAnswers.Where(x => x.LicenseId == licenseId));
                context.LicenseSyncLogs.RemoveRange(context.LicenseSyncLogs.Where(x => x.LicenseId == licenseId));
                context.ActivationHistory.RemoveRange(context.ActivationHistory.Where(x => x.LicenseId == licenseId));
                context.LicenseFeatures.RemoveRange(context.LicenseFeatures.Where(x => x.LicenseId == licenseId));
                context.RemoteSettings.RemoveRange(context.RemoteSettings.Where(x => x.LicenseId == licenseId));
                context.Devices.RemoveRange(context.Devices.Where(x => x.LicenseId == licenseId));

                Licenses license = context.Licenses.FirstOrDefault(x => x.LicenseId == licenseId);

                if (license != null)
                    context.Licenses.Remove(license);

                context.SaveChanges();
                transaction.Commit();
            }
        }// End Method

    }// A.End Class
}