// System
using System;
using System.Collections.Generic;
using System.Linq;

// Internal
using Accounting.DataLayer.Context;
using Accounting.DataLayer.EntityModel;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Utilities;
using LicenseAdmin.DataLayer.Services;

namespace LicenseAdmin.BusinessLayer.Services
{
    /// <summary>
    /// منطق تنظیمات سرور؛ بین فرم‌ها (SettingList و AddOrEditSetting) و جدول RemoteSettings.
    ///
    /// Save مثل CustomerService.Save یک متن برمی‌گرداند:
    /// null یعنی ذخیره شد، در غیر این صورت دلیل ذخیره نشدن.
    /// قانون‌ها:
    ///   - کلید لازم است، بدون فاصله و حداکثر ۱۰۰ نویسه (بعد از ساخت عوض نمی‌شود).
    ///   - کلید لایسنس خالی = تنظیم همگانی؛ اگر نوشته شود باید لایسنسی با آن کلید باشد.
    ///   - هر کلید برای هر لایسنس (یا همگانی) فقط یک بار می‌تواند باشد.
    ///   - رمز پشتیبان (SupportPanelPasswordHash): کاربر خود رمز را می‌نویسد و اینجا هش
    ///     SHA256 می‌شود؛ هرگز خود رمز ذخیره نمی‌شود. هنگام ویرایش، خالی گذاشتن = بدون تغییر.
    ///   - کلیدهای اصلی همگانی حذف نمی‌شوند، فقط ویرایش می‌شوند.
    ///
    /// متدها:
    ///   Search -> لیست تنظیمات (متن خالی = همه).
    ///   Save   -> افزودن (SettingId = 0) یا ویرایش؛ null = موفق.
    ///   Delete -> حذف؛ null = موفق، وگرنه دلیل.
    /// </summary>
    public class SettingService
    {
        private readonly RemoteSettingRepository _settingRepository = new RemoteSettingRepository();
        private readonly LicenseRepository _licenseRepository = new LicenseRepository();

        // کلیدهای اصلی که نباید حذف شوند
        private static readonly string[] MainKeys =
        {
            AppConstant.SettingCheckIntervalDays,
            AppConstant.SettingOfflineGraceDays,
            AppConstant.SettingSupportPasswordHash,
            AppConstant.SettingFooterText,
            AppConstant.SettingAboutText
        };

        // لیست تنظیمات؛ متن جستجو خالی باشد همه را می‌دهد
        public List<SettingInfo> Search(string searchText)
        {
            return _settingRepository.Search(searchText).Select(x =>
            {
                bool isPassword = x.SettingKey == AppConstant.SettingSupportPasswordHash;
                string value = (x.SettingValue ?? string.Empty).Replace("\r", " ").Replace("\n", " ");

                return new SettingInfo
                {
                    SettingId = x.SettingId,
                    LicenseId = x.LicenseId,
                    LicenseKey = x.Licenses == null ? string.Empty : x.Licenses.LicenseKey,
                    SettingKey = x.SettingKey,
                    SettingValue = x.SettingValue,
                    Description = x.Description,
                    UpdatedAt = x.UpdatedAt,
                    UpdatedBy = x.UpdatedBy,
                    ScopeText = x.Licenses == null ? "همگانی" : x.Licenses.LicenseKey,
                    ValueShort = isPassword ? "•••••• (هش رمز)" : (value.Length > 60 ? value.Substring(0, 60) + "..." : value),
                    UpdatedAtText = PersianHelper.ToPersian(x.UpdatedAt ?? x.CreatedAt, true),
                    IsPassword = isPassword,
                    IsMainKey = x.LicenseId == null && MainKeys.Contains(x.SettingKey)
                };
            }).ToList();
        }// End Method


        // افزودن یا ویرایش؛ null = ذخیره شد ، وگرنه دلیل ذخیره نشدن
        public string Save(SettingInfo info)
        {
            bool isEdit = info.SettingId > 0;
            string key = (info.SettingKey ?? string.Empty).Trim();
            string value = info.SettingValue ?? string.Empty;
            string description = string.IsNullOrWhiteSpace(info.Description) ? null : info.Description.Trim();

            if (key.Length == 0)
                return "کلید تنظیم را بنویسید.";

            if (key.Length > 100 || key.Any(char.IsWhiteSpace))
                return "کلید تنظیم باید بدون فاصله و حداکثر ۱۰۰ نویسه باشد.";

            // رمز پشتیبان: نوشته‌شده هش می‌شود؛ خالی در ویرایش یعنی همان رمز قبلی بماند
            bool isPassword = key == AppConstant.SettingSupportPasswordHash;

            if (isPassword)
            {
                if (value.Length > 0)
                    value = AuthenticationService.HashPassword(value);
                else if (!isEdit)
                    return "رمز پشتیبان را بنویسید.";
            }

            if (isEdit)
            {
                // کلید و لایسنس بعد از ساخت عوض نمی‌شوند؛ فقط مقدار و توضیح
                if (isPassword && value.Length == 0)
                {
                    RemoteSettings old = _settingRepository.GetById(info.SettingId);

                    if (old == null)
                        return "این تنظیم پیدا نشد.";

                    value = old.SettingValue;
                }

                _settingRepository.Update(info.SettingId, value, description, AuthenticationService.CurrentUsername);
                return null;
            }

            // افزودن: لایسنس (اختیاری) با کلیدش پیدا می‌شود
            int? licenseId = null;
            string licenseKey = (info.LicenseKey ?? string.Empty).Trim();

            if (licenseKey.Length > 0)
            {
                Licenses license = _licenseRepository.GetByLicenseKey(licenseKey);

                if (license == null)
                    return "لایسنسی با این کلید پیدا نشد. برای تنظیم همگانی این کادر را خالی بگذارید.";

                licenseId = license.LicenseId;
            }

            if (_settingRepository.Exists(key, licenseId, 0))
                return "این کلید برای این لایسنس (یا همگانی) قبلاً ثبت شده است؛ آن را ویرایش کنید.";

            _settingRepository.Add(new RemoteSettings
            {
                LicenseId = licenseId,
                SettingKey = key,
                SettingValue = value,
                Description = description,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = AuthenticationService.CurrentUsername
            });

            return null;
        }// End Method


        // حذف یک تنظیم؛ کلیدهای اصلی همگانی حذف نمی‌شوند. null = حذف شد
        public string Delete(SettingInfo info)
        {
            if (info.IsMainKey)
                return "کلیدهای اصلی حذف نمی‌شوند؛ فقط مقدارشان را ویرایش کنید.";

            _settingRepository.Delete(info.SettingId);
            return null;
        }// End Method

    }// A.End Class
}