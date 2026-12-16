// System
using System;

// Internal
using Accounting.DataLayer.Context;

namespace LicenseAdmin.BusinessLayer.Models
{
    /// <summary>
    /// اطلاعات یک لایسنس برای نمایش در فرم‌ها (لیست و افزودن/ویرایش).
    ///
    /// بیشتر داده‌ها توسط LicenseService از جدول Licenses و مشتری آن پر می‌شوند:
    ///   StatusText      -> متن فارسی وضعیت (فعال، قفل‌شده، ...).
    ///   DeviceLimitText -> «نامحدود» یا سقف دستگاه.
    ///   IsUsable        -> آیا لایسنس همین امروز قابل استفاده است (قفل نیست و امروز بین شروع و انقضاست).
    ///   ValidityText    -> متن اعتبار: فعال / قفل‌شده / هنوز شروع نشده / منقضی.
    ///   SupportStatus   -> «ندارد» / «فعال» / «تمام شده» (از روی SupportEndDate)
    ///                      و IsSupportExpired برای قرمز کردن در لیست.
    ///
    ///   IsExpired       -> اعتبار لایسنس تمام شده (برای فیلتر «منقضی» در لیست).
    ///
    /// سه متن آخر (StartDateText و ExpirationDateText و SupportEndDateText) تاریخ شمسی‌اند
    /// و LicenseService.MapToInfo آن‌ها را پر می‌کند (فرم‌هایی مثل پنل پشتیبان هم می‌توانند دوباره بنویسندشان).
    /// </summary>
    public class LicenseInfo
    {
        public int LicenseId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerCode { get; set; }
        public long? PackageNumber { get; set; }
        public string CustomerName { get; set; }

        public string LicenseKey { get; set; }
        public string Status { get; set; }
        public bool IsActive { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public int? MaxDevices { get; set; }
        public bool IsUnlimitedDevices { get; set; }
        public int? TransferLimit { get; set; }

        public bool IsUsable { get; set; }
        public string ValidityText { get; set; }

        public string SupportPlanName { get; set; }
        public DateTime? SupportStartDate { get; set; }
        public DateTime? SupportEndDate { get; set; }
        public string SupportStatus { get; set; }
        public bool IsSupportExpired { get; set; }

        public DateTime IssuedAt { get; set; }
        public DateTime CreatedAt { get; set; }

        // متن‌های شمسی که فرم لیست پر می‌کند
        public string StartDateText { get; set; }
        public string ExpirationDateText { get; set; }
        public string SupportEndDateText { get; set; }

        // آیا اعتبار لایسنس تمام شده است؟ (فیلتر «منقضی» لیست)
        public bool IsExpired
        {
            get { return ValidityText == AppConstant.ValidityExpired; }
        }

        public string DeviceLimitText
        {
            get { return IsUnlimitedDevices ? "نامحدود" : (MaxDevices.HasValue ? MaxDevices.Value.ToString() : string.Empty); }
        }

        public string StatusText
        {
            get
            {
                switch (Status)
                {
                    case AppConstant.LicenseActive: return "فعال";
                    case AppConstant.LicenseSuspended: return "قفل‌شده";
                    case "Expired": return "منقضی";
                    case "Revoked": return "لغو شده";
                    case "Pending": return "در انتظار";
                    default: return Status;
                }
            }
        }
    }// A.End Class
}