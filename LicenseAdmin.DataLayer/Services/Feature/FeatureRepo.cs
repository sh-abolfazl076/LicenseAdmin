// System
using System;
using System.Collections.Generic;
using System.Linq;

// Internal
using Accounting.DataLayer.EntityModel;

namespace LicenseAdmin.DataLayer.Services
{
    /// <summary>
    /// دسترسی به افزونه‌ها (Features) و افزونه‌های هر لایسنس (LicenseFeatures).
    ///
    /// متدها:
    ///   Search / GetById / GetByCode -> خواندن افزونه‌ها.
    ///   Add / Update                 -> افزودن و ویرایش (نام، توضیح، فعال بودن).
    ///   GetByLicenseId               -> افزونه‌های داده‌شده به یک لایسنس.
    ///   SaveLicenseFeature           -> دادن یا گرفتن یک افزونه از لایسنس (یک ردیف برای هر افزونه و لایسنس).
    ///   GetActiveCodes               -> کد افزونه‌های فعال یک لایسنس (برای API).
    /// زمان‌های ثبت به وقت UTC ذخیره می‌شوند.
    /// </summary>
    public class FeatureRepo
    {
        // لیست افزونه‌ها؛ متن خالی همه را می‌دهد (در کد، نام و توضیح جستجو می‌شود)
        public List<Features> Search(string searchText)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                IQueryable<Features> query = context.Features;

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    string text = searchText.Trim();
                    query = query.Where(x => x.Code.Contains(text) || x.Name.Contains(text) || x.Description.Contains(text));
                }

                return query.OrderBy(x => x.Code).ToList();
            }
        }// End Method


        // یک افزونه با شناسه (اگر نبود null)
        public Features GetById(int featureId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.Features.FirstOrDefault(x => x.FeatureId == featureId);
            }
        }// End Method


        // یک افزونه با کد (اگر نبود null)
        public Features GetByCode(string code)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.Features.FirstOrDefault(x => x.Code == code);
            }
        }// End Method


        // افزونه جدید
        public void Add(Features feature)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                context.Features.Add(feature);
                context.SaveChanges();
            }
        }// End Method


        // نام، توضیح و فعال بودن را عوض می‌کند (کد بعد از ساخت ثابت است)
        public void Update(int featureId, string name, string description, bool isActive)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                Features feature = context.Features.FirstOrDefault(x => x.FeatureId == featureId);

                if (feature == null)
                    return;

                feature.Name = name;
                feature.Description = description;
                feature.IsActive = isActive;
                feature.UpdatedAt = DateTime.UtcNow;

                context.SaveChanges();
            }
        }// End Method


        // افزونه‌هایی که به این لایسنس داده شده (فعال یا غیرفعال)
        public List<LicenseFeatures> GetByLicenseId(int licenseId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.LicenseFeatures.Where(x => x.LicenseId == licenseId).ToList();
            }
        }// End Method


        // افزونه را به لایسنس می‌دهد یا وضعیت و تاریخش را عوض می‌کند
        public void SaveLicenseFeature(int licenseId, int featureId, string status, DateTime? startDate, DateTime? expirationDate)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                LicenseFeatures item = context.LicenseFeatures
                    .FirstOrDefault(x => x.LicenseId == licenseId && x.FeatureId == featureId);

                if (item == null)
                {
                    item = new LicenseFeatures
                    {
                        LicenseId = licenseId,
                        FeatureId = featureId,
                        CreatedAt = DateTime.UtcNow
                    };

                    context.LicenseFeatures.Add(item);
                }
                else
                {
                    item.UpdatedAt = DateTime.UtcNow;
                }

                item.Status = status;
                item.StartDate = startDate;
                item.ExpirationDate = expirationDate;

                context.SaveChanges();
            }
        }// End Method


        // کد افزونه‌هایی که الان برای این لایسنس فعال‌اند (تاریخ شروع و انقضای خالی = بدون محدودیت)
        public List<string> GetActiveCodes(int licenseId, DateTime today)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.LicenseFeatures
                    .Where(x => x.LicenseId == licenseId
                        && x.Status == "Active"
                        && x.Features.IsActive
                        && (x.StartDate == null || x.StartDate <= today)
                        && (x.ExpirationDate == null || x.ExpirationDate >= today))
                    .Select(x => x.Features.Code)
                    .ToList();
            }
        }// End Method

    }// A.End Class
}