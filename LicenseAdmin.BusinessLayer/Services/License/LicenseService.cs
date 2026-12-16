// System
using System;
using System.Linq;
using System.Collections.Generic;

// Internal
using Accounting.DataLayer.Context;
using Accounting.DataLayer.EntityModel;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Utilities;
using LicenseAdmin.DataLayer.Services;

namespace LicenseAdmin.BusinessLayer.Services
{
    /// <summary>
    /// منطق کار با لایسنس‌ها؛ بین فرم‌ها (LicenseList و AddOrEditLicense) و دیتابیس.
    ///
    /// Save مثل Login و CustomerService.Save یک متن برمی‌گرداند:
    /// null یعنی ذخیره شد، در غیر این صورت دلیل ذخیره نشدن.
    /// قانون‌ها:
    ///   - افزودن: مشتری باید فعال باشد؛ سریال خالی یا تکراری نباشد.
    ///   - تاریخ شروع و انقضا لازم‌اند و انقضا قبل از شروع نباشد.
    ///   - دستگاه نامحدود نیست = سقف دستگاه لازم و بزرگ‌تر از صفر؛ نامحدود = سقف خالی.
    ///   - سقف انتقال (اختیاری) منفی نباشد.
    ///   - پشتیبانی (اختیاری): اگر هر دو تاریخ هست پایان قبل از شروع نباشد.
    ///     پایان خالی یعنی مشتری پشتیبانی ندارد.
    ///
    /// متدها:
    ///   Search       -> لیست لایسنس‌ها (متن خالی = همه).
    ///   GetByPackageNumber -> لایسنس‌های یک مشتری با شماره بسته (برای پنل پشتیبان).
    ///   Save         -> افزودن (LicenseId = 0) یا ویرایش؛ null = موفق.
    ///   UpdateStatus -> قفل کردن (Suspended) یا فعال کردن (Active) لایسنس.
    ///   Delete       -> حذف کامل لایسنس با همه اطلاعات وابسته‌اش (برگشت‌ناپذیر).
    ///   GetCount / GetActiveCount / GetInactiveCount / GetExpiredSupportCount -> تعدادها برای کارت‌های بالای لیست.
    ///   CheckUsable  -> (static) آیا لایسنس الان قابل استفاده است؟ فعال‌سازی، بررسی و همگام‌سازی
    ///                   کلاینت همین قانون را به کار می‌برند. null = قابل استفاده، وگرنه دلیلش.
    /// </summary>
    public class LicenseService
    {
        private readonly LicenseRepo _licenseRepository = new LicenseRepo();
        private readonly CustomerRepo _customerRepository = new CustomerRepo();

        // لیست لایسنس‌ها؛ متن جستجو خالی باشد همه را می‌دهد
        public List<LicenseInfo> Search(string searchText)
        {
            return _licenseRepository.Search(searchText).Select(MapToInfo).ToList();
        }// End Method


        // لایسنس‌های مشتری با شماره بسته؛ لایسنس‌های قابل‌استفاده و جدیدتر اول می‌آیند
        public List<LicenseInfo> GetByPackageNumber(long packageNumber)
        {
            return _licenseRepository.GetByPackageNumber(packageNumber)
                .Select(MapToInfo)
                .OrderByDescending(x => x.IsUsable)
                .ThenByDescending(x => x.ExpirationDate)
                .ToList();
        }// End Method


        // لایسنس را اضافه یا ویرایش می‌کند؛ null یعنی موفق ، وگرنه متن خطا
        public string Save(LicenseInfo info)
        {
            bool isAdd = info.LicenseId == 0;
            string licenseKey = (info.LicenseKey ?? string.Empty).Trim();

            // در حالت ویرایش، اگر لایسنس در این فاصله حذف شده باشد نباید «ذخیره موفق» نشان داده شود
            if (!isAdd && _licenseRepository.GetById(info.LicenseId) == null)
                return "این لایسنس پیدا نشد؛ ممکن است قبلاً حذف شده باشد.";

            if (isAdd)
            {
                Customers customer = _customerRepository.GetById(info.CustomerId);

                if (customer == null)
                    return "ابتدا یک مشتری انتخاب کنید.";

                if (!customer.IsActive)
                    return "این مشتری غیرفعال است.";

                if (licenseKey.Length == 0)
                    return "سریال لایسنس را بسازید.";

                if (_licenseRepository.ExistsByLicenseKey(licenseKey))
                    return "این سریال قبلاً ثبت شده است.";
            }

            if (!info.StartDate.HasValue)
                return "تاریخ شروع لایسنس را انتخاب کنید.";

            if (!info.ExpirationDate.HasValue)
                return "تاریخ انقضای لایسنس را انتخاب کنید.";

            if (info.ExpirationDate.Value < info.StartDate.Value)
                return "تاریخ انقضا نمی‌تواند قبل از تاریخ شروع باشد.";

            // سقف دستگاه: نامحدود = خالی ، وگرنه باید بزرگ‌تر از صفر باشد
            int? maxDevices = info.MaxDevices;

            if (info.IsUnlimitedDevices)
                maxDevices = null;
            else if (!maxDevices.HasValue || maxDevices.Value <= 0)
                return "سقف دستگاه باید عددی بزرگ‌تر از صفر باشد.";

            if (info.TransferLimit.HasValue && info.TransferLimit.Value < 0)
                return "سقف انتقال نمی‌تواند منفی باشد.";

            if (info.SupportStartDate.HasValue && info.SupportEndDate.HasValue &&
                info.SupportEndDate.Value < info.SupportStartDate.Value)
                return "پایان پشتیبانی نمی‌تواند قبل از شروع آن باشد.";

            string planName = (info.SupportPlanName ?? string.Empty).Trim();

            Licenses license = new Licenses
            {
                LicenseId = info.LicenseId,
                StartDate = info.StartDate,
                ExpirationDate = info.ExpirationDate,
                MaxDevices = maxDevices,
                IsUnlimitedDevices = info.IsUnlimitedDevices,
                TransferLimit = info.TransferLimit,
                SupportPlanName = planName.Length == 0 ? null : planName,
                SupportStartDate = info.SupportStartDate,
                SupportEndDate = info.SupportEndDate
            };

            if (isAdd)
            {
                license.CustomerId = info.CustomerId;
                license.LicenseKey = licenseKey;
                license.Status = AppConstant.LicenseActive;
                license.IsActive = true;
                license.IssuedAt = DateTime.UtcNow;
                license.CreatedAt = DateTime.UtcNow;

                _licenseRepository.Add(license);
            }
            else
            {
                _licenseRepository.Update(license);
            }

            return null;
        }// End Method


        // لایسنس را قفل (Suspended) یا فعال (Active) می‌کند؛ ستون Status و IsActive با هم عوض می‌شوند
        public void UpdateStatus(int licenseId, bool isActive)
        {
            string status = isActive ? AppConstant.LicenseActive : AppConstant.LicenseSuspended;

            _licenseRepository.UpdateStatus(licenseId, status, isActive);
        }// End Method


        // قانون یکسان «لایسنس قابل استفاده است؟» برای ActivationService، LicenseValidationService و LicenseSyncService.
        // لایسنس باید همراه مشتری‌اش (Include) خوانده شده باشد. تاریخ‌ها با روز امروز مقایسه می‌شوند.
        public static string CheckUsable(Licenses license)
        {
            if (license == null)
                return "لایسنس مورد نظر پیدا نشد.";

            if (!license.IsActive || license.Status != AppConstant.LicenseActive)
                return "این لایسنس توسط مدیر غیرفعال شده است.";

            if (license.Customers != null && !license.Customers.IsActive)
                return "مشتری این لایسنس غیرفعال است.";

            DateTime today = DateTime.Today;

            if (license.StartDate.HasValue && today < license.StartDate.Value.Date)
                return "تاریخ شروع لایسنس هنوز فرا نرسیده است.";

            if (license.ExpirationDate.HasValue && today > license.ExpirationDate.Value.Date)
                return "اعتبار این لایسنس به پایان رسیده است.";

            return null;
        }// End Method


        // یک ردیف دیتابیس را به LicenseInfo تبدیل می‌کند
        private LicenseInfo MapToInfo(Licenses license)
        {
            Customers customer = license.Customers;

            // وضعیت پشتیبانی از روی تاریخ پایان (فقط روز مهم است)
            string supportStatus = AppConstant.SupportNone;
            bool isSupportExpired = false;

            if (license.SupportEndDate.HasValue)
            {
                isSupportExpired = license.SupportEndDate.Value.Date < DateTime.Today;
                supportStatus = isSupportExpired ? AppConstant.SupportExpired : AppConstant.SupportActive;
            }

            // اعتبار لایسنس همین امروز (فقط روز مهم است): قفل نباشد و امروز بین شروع و انقضا باشد
            DateTime today = DateTime.Today;
            string validityText = AppConstant.ValidityOk;

            if (!license.IsActive)
                validityText = AppConstant.ValidityLocked;
            else if (license.StartDate.HasValue && license.StartDate.Value.Date > today)
                validityText = AppConstant.ValidityNotStarted;
            else if (license.ExpirationDate.HasValue && license.ExpirationDate.Value.Date < today)
                validityText = AppConstant.ValidityExpired;

            return new LicenseInfo
            {
                LicenseId = license.LicenseId,
                CustomerId = license.CustomerId,
                CustomerCode = customer == null ? string.Empty : customer.CustomerCode,
                PackageNumber = customer == null ? null : customer.PackageNumber,
                CustomerName = customer == null ? string.Empty : (customer.FirstName + " " + customer.LastName).Trim(),

                LicenseKey = license.LicenseKey,
                Status = license.Status,
                IsActive = license.IsActive,
                IsUsable = validityText == AppConstant.ValidityOk,
                ValidityText = validityText,

                StartDate = license.StartDate,
                ExpirationDate = license.ExpirationDate,
                MaxDevices = license.MaxDevices,
                IsUnlimitedDevices = license.IsUnlimitedDevices,
                TransferLimit = license.TransferLimit,

                SupportPlanName = license.SupportPlanName,
                SupportStartDate = license.SupportStartDate,
                SupportEndDate = license.SupportEndDate,
                SupportStatus = supportStatus,
                IsSupportExpired = isSupportExpired,

                IssuedAt = license.IssuedAt,
                CreatedAt = license.CreatedAt,

                // تاریخ‌های شمسی برای ستون‌های لیست (دیتابیس میلادی است)
                StartDateText = PersianHelper.ToPersian(license.StartDate),
                ExpirationDateText = PersianHelper.ToPersian(license.ExpirationDate),
                SupportEndDateText = PersianHelper.ToPersian(license.SupportEndDate)
            };
        }// End Method


        // لایسنس را با همهٔ اطلاعات وابسته‌اش حذف می‌کند (برگشت‌ناپذیر)
        public void Delete(int licenseId)
        {
            _licenseRepository.Delete(licenseId);
        }// End Method


        // تعداد همه لایسنس‌ها (کارت «کل لایسنس‌ها»)
        public int GetCount()
        {
            return _licenseRepository.GetCount();
        }// End Method


        // تعداد لایسنس‌های فعال، یعنی قفل نشده (کارت «فعال»)
        public int GetActiveCount()
        {
            return _licenseRepository.GetActiveCount();
        }// End Method


        // تعداد لایسنس‌های قفل‌شده (کارت «قفل‌شده»)
        public int GetInactiveCount()
        {
            return _licenseRepository.GetInactiveCount();
        }// End Method


        // تعداد لایسنس‌هایی که پشتیبانی‌شان تمام شده (کارت «پشتیبانی تمام‌شده»)
        public int GetExpiredSupportCount()
        {
            return _licenseRepository.GetExpiredSupportCount();
        }// End Method

    }// A.End Class
}