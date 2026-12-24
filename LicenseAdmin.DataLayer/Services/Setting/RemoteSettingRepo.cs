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
    /// دسترسی به جدول تنظیمات سرور (RemoteSettings).
    ///
    /// فقط خواندن و نوشتن ساده با EF؛ قانون‌ها (یکتایی، هش رمز) در SettingService هستند.
    /// LicenseId خالی = تنظیم همگانی؛ پر = فقط برای همان لایسنس (و روی همگانی اولویت دارد).
    /// زمان‌ها به وقت UTC ذخیره می‌شوند.
    ///
    /// متدها:
    ///   Search  -> لیست تنظیمات (در کلید، مقدار، توضیح و کلید لایسنس؛ متن خالی = همه).
    ///   GetById -> یک تنظیم با شناسه.
    ///   Exists  -> آیا این کلید برای این لایسنس (یا همگانی) قبلاً هست؟
    ///   GetForLicense -> تنظیمات همگانی و مخصوص یک لایسنس (برای API).
    ///   Add / Update / Delete.
    /// </summary>
    public class RemoteSettingRepo
    {
        // لیست تنظیمات همراه با لایسنس؛ متن خالی همه را می‌دهد
        public List<RemoteSettings> Search(string searchText)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                IQueryable<RemoteSettings> query = context.RemoteSettings.Include(x => x.Licenses);

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    string text = searchText.Trim();

                    query = query.Where(x =>
                        x.SettingKey.Contains(text) ||
                        x.SettingValue.Contains(text) ||
                        x.Description.Contains(text) ||
                        x.Licenses.LicenseKey.Contains(text));
                }

                return query
                    .OrderBy(x => x.SettingKey)
                    .ThenBy(x => x.LicenseId)
                    .ToList();
            }
        }// End Method


        // تنظیمات همگانی (LicenseId خالی) و تنظیمات مخصوص این لایسنس
        public List<RemoteSettings> GetForLicense(int licenseId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.RemoteSettings
                    .Where(x => x.LicenseId == null || x.LicenseId == licenseId)
                    .ToList();
            }
        }// End Method


        // یک تنظیم با شناسه (اگر نبود null)
        public RemoteSettings GetById(int settingId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.RemoteSettings
                    .Include(x => x.Licenses)
                    .FirstOrDefault(x => x.SettingId == settingId);
            }
        }// End Method


        // آیا همین کلید برای همین لایسنس (null = همگانی) هست؟ ردیف excludeId نادیده گرفته می‌شود
        public bool Exists(string settingKey, int? licenseId, int excludeId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.RemoteSettings.Any(x =>
                    x.SettingKey == settingKey &&
                    x.LicenseId == licenseId &&
                    x.SettingId != excludeId);
            }
        }// End Method


        // تنظیم جدید
        public void Add(RemoteSettings setting)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                context.RemoteSettings.Add(setting);
                context.SaveChanges();
            }
        }// End Method


        // مقدار و توضیح یک تنظیم را عوض می‌کند (کلید و لایسنس بعد از ساخت عوض نمی‌شوند)
        public void Update(int settingId, string settingValue, string description, string updatedBy)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                RemoteSettings setting = context.RemoteSettings.FirstOrDefault(x => x.SettingId == settingId);

                if (setting == null)
                    return;

                setting.SettingValue = settingValue;
                setting.Description = description;
                setting.UpdatedAt = DateTime.UtcNow;
                setting.UpdatedBy = updatedBy;

                context.SaveChanges();
            }
        }// End Method


        // تنظیم را پاک می‌کند
        public void Delete(int settingId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                RemoteSettings setting = context.RemoteSettings.FirstOrDefault(x => x.SettingId == settingId);

                if (setting == null)
                    return;

                context.RemoteSettings.Remove(setting);
                context.SaveChanges();
            }
        }// End Method

    }// A.End Class
}