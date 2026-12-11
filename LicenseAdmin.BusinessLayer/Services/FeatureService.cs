// System
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

// Internal
using Accounting.DataLayer.Context;
using Accounting.DataLayer.EntityModel;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Utilities;
using LicenseAdmin.DataLayer.Services;

namespace LicenseAdmin.BusinessLayer.Services
{
    /// <summary>
    /// منطق افزونه‌ها؛ بین فرم‌ها (FeatureList، AddOrEditFeature، LicenseFeatureList) و دیتابیس.
    ///
    /// Save و SetForLicense مثل CustomerService.Save یک متن برمی‌گردانند:
    /// null یعنی انجام شد، در غیر این صورت دلیل انجام نشدن.
    /// قانون‌ها:
    ///   - کد افزونه: فقط حروف انگلیسی، عدد و _ (حداکثر ۵۰)، یکتا و بعد از ساخت ثابت؛ به حروف بزرگ ذخیره می‌شود.
    ///   - نام لازم است (حداکثر ۲۰۰) و توضیح حداکثر ۵۰۰ نویسه.
    ///   - افزونه‌ی غیرفعال به هیچ لایسنسی داده نمی‌شود (قبلاً داده‌شده‌ها هم در API نمی‌روند).
    ///   - تاریخ شروع و انقضای افزونه‌ی لایسنس اختیاری است؛ انقضا قبل از شروع نباشد.
    ///
    /// متدها:
    ///   Search         -> لیست افزونه‌ها (متن خالی = همه).
    ///   Save           -> افزودن (FeatureId = 0) یا ویرایش؛ null = موفق.
    ///   UpdateStatus   -> فعال یا غیرفعال کردن یک افزونه.
    ///   GetForLicense  -> وضعیت همه‌ی افزونه‌ها برای یک لایسنس.
    ///   SetForLicense  -> دادن (enable) یا گرفتن یک افزونه از یک لایسنس.
    /// </summary>
    public class FeatureService
    {
        private readonly FeatureRepository _featureRepository = new FeatureRepository();

        // لیست افزونه‌ها؛ متن جستجو خالی باشد همه را می‌دهد
        public List<FeatureInfo> Search(string searchText)
        {
            return _featureRepository.Search(searchText).Select(x => new FeatureInfo
            {
                FeatureId = x.FeatureId,
                Code = x.Code,
                Name = x.Name,
                Description = x.Description,
                IsActive = x.IsActive,
                StatusText = x.IsActive ? "فعال" : "غیرفعال"
            }).ToList();
        }// End Method


        // افزودن یا ویرایش؛ null = ذخیره شد ، وگرنه دلیل ذخیره نشدن
        public string Save(FeatureInfo info)
        {
            string name = (info.Name ?? string.Empty).Trim();
            string description = string.IsNullOrWhiteSpace(info.Description) ? null : info.Description.Trim();

            if (name.Length == 0 || name.Length > 200)
                return "نام افزونه لازم است (حداکثر ۲۰۰ نویسه).";

            if (description != null && description.Length > 500)
                return "توضیح باید حداکثر ۵۰۰ نویسه باشد.";

            if (info.FeatureId > 0)
            {
                _featureRepository.Update(info.FeatureId, name, description, info.IsActive);
                return null;
            }

            string code = (info.Code ?? string.Empty).Trim().ToUpperInvariant();

            if (!Regex.IsMatch(code, "^[A-Z0-9_]{1,50}$"))
                return "کد افزونه فقط حروف انگلیسی، عدد و _ است (حداکثر ۵۰ نویسه، بدون فاصله).";

            if (_featureRepository.GetByCode(code) != null)
                return "این کد قبلاً برای افزونه‌ی دیگری ثبت شده است.";

            _featureRepository.Add(new Features
            {
                Code = code,
                Name = name,
                Description = description,
                IsActive = info.IsActive,
                CreatedAt = DateTime.UtcNow
            });

            return null;
        }// End Method


        // فعال یا غیرفعال کردن یک افزونه
        public void UpdateStatus(int featureId, bool isActive)
        {
            Features feature = _featureRepository.GetById(featureId);

            if (feature == null)
                return;

            _featureRepository.Update(feature.FeatureId, feature.Name, feature.Description, isActive);
        }// End Method


        // وضعیت همه‌ی افزونه‌ها برای یک لایسنس (افزونه‌ی غیرفعالِ داده‌نشده نشان داده نمی‌شود)
        public List<LicenseFeatureInfo> GetForLicense(int licenseId)
        {
            Dictionary<int, LicenseFeatures> given = _featureRepository.GetByLicenseId(licenseId)
                .ToDictionary(x => x.FeatureId);

            DateTime today = DateTime.Today;
            List<LicenseFeatureInfo> list = new List<LicenseFeatureInfo>();

            foreach (Features feature in _featureRepository.Search(null))
            {
                LicenseFeatures item;
                given.TryGetValue(feature.FeatureId, out item);

                if (item == null && !feature.IsActive)
                    continue;

                string status;

                if (item == null)
                    status = "داده نشده";
                else if (!feature.IsActive)
                    status = "افزونه غیرفعال";
                else if (item.Status == AppConstant.FeatureInactive)
                    status = "غیرفعال";
                else if (item.Status != AppConstant.FeatureActive ||
                         (item.ExpirationDate.HasValue && item.ExpirationDate.Value.Date < today))
                    status = "منقضی";
                else if (item.StartDate.HasValue && item.StartDate.Value.Date > today)
                    status = "هنوز شروع نشده";
                else
                    status = "فعال";

                list.Add(new LicenseFeatureInfo
                {
                    FeatureId = feature.FeatureId,
                    Code = feature.Code,
                    Name = feature.Name,
                    StartDate = item == null ? null : item.StartDate,
                    ExpirationDate = item == null ? null : item.ExpirationDate,
                    StatusText = status,
                    IsOn = status == "فعال",
                    StartDateText = item == null ? string.Empty : PersianHelper.ToPersian(item.StartDate),
                    ExpirationDateText = item == null ? string.Empty : PersianHelper.ToPersian(item.ExpirationDate)
                });
            }

            return list;
        }// End Method


        // افزونه را به لایسنس می‌دهد (enable = true) یا غیرفعال می‌کند؛ null = انجام شد
        public string SetForLicense(int licenseId, int featureId, bool enable, DateTime? startDate, DateTime? expirationDate)
        {
            Features feature = _featureRepository.GetById(featureId);

            if (feature == null)
                return "این افزونه پیدا نشد.";

            if (enable && !feature.IsActive)
                return "این افزونه غیرفعال است و به لایسنس داده نمی‌شود.";

            if (startDate.HasValue && expirationDate.HasValue && expirationDate.Value.Date < startDate.Value.Date)
                return "تاریخ انقضا نباید قبل از تاریخ شروع باشد.";

            if (enable && expirationDate.HasValue && expirationDate.Value.Date < DateTime.Today)
                return "تاریخ انقضا گذشته است.";

            _featureRepository.SaveLicenseFeature(licenseId, featureId,
                enable ? AppConstant.FeatureActive : AppConstant.FeatureInactive,
                startDate.HasValue ? startDate.Value.Date : (DateTime?)null,
                expirationDate.HasValue ? expirationDate.Value.Date : (DateTime?)null);

            return null;
        }// End Method

    }// A.End Class
}