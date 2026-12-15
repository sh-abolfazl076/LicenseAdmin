// System
using System;
using System.Collections.Generic;

namespace LicenseAdmin.BusinessLayer.Models
{
    /// <summary>
    /// پاسخ بررسی لایسنس (POST /api/license/validate) که به نرم‌افزار حسابداری برمی‌گردد.
    ///
    /// فیلدهای قدیمی (Success, IsLicenseActive, Message, CustomerName, LicenseKey, ExpirationDate) همان‌اند.
    /// فیلدهای تازه فقط در پاسخ موفق پر می‌شوند:
    ///   SupportPlanName / SupportStartDate / SupportEndDate / SupportStatus (None, Active, Expired) -> کارت پشتیبانی.
    ///   FeatureCodes   -> کد افزونه‌های فعال و منقضی‌نشده این لایسنس (مثل BARCODE).
    ///   Settings       -> تنظیمات سرور: کلید ← مقدار (همگانی‌ها؛ تنظیم مخصوص لایسنس روی آن‌ها اولویت دارد).
    ///   Announcements  -> پیام‌ها و نظرسنجی‌های فعال این لایسنس (پیام ساده هر روز دوباره می‌آید).
    ///   ServerTime     -> وقت سرور به UTC (yyyy-MM-ddTHH:mm:ssZ).
    /// تاریخ‌ها به‌صورت متن yyyy-MM-dd (پشتیبانی) یا yyyy-MM-ddTHH:mm:ss (انقضا) هستند.
    /// </summary>
    public class LicenseValidationResult
    {
        public bool Success { get; set; }

        public bool IsLicenseActive { get; set; }

        public string Message { get; set; }

        public string CustomerName { get; set; }

        /// <summary>
        /// Customer code (the client keeps it in ServerInfo.CustomerCode).
        /// </summary>
        public string CustomerCode { get; set; }

        /// <summary>
        /// Package number of the customer (shown in the software info window).
        /// </summary>
        public string PackageNumber { get; set; }

        public string LicenseKey { get; set; }

        public string ExpirationDate { get; set; }

        public string SupportPlanName { get; set; }

        public string SupportStartDate { get; set; }

        public string SupportEndDate { get; set; }

        public string SupportStatus { get; set; }

        public List<string> FeatureCodes { get; set; }

        public Dictionary<string, string> Settings { get; set; }

        public List<ClientAnnouncement> Announcements { get; set; }

        public string ServerTime { get; set; }

        /// <summary>
        /// Creates a successful validation result.
        /// </summary>
        public static LicenseValidationResult CreateSuccess(
            string message,
            string customerName,
            string licenseKey,
            DateTime? expirationDate)
        {
            return new LicenseValidationResult
            {
                Success =
                    true,

                IsLicenseActive =
                    true,

                Message =
                    message,

                CustomerName =
                    customerName,

                LicenseKey =
                    licenseKey,

                ExpirationDate =
                    expirationDate?
                        .ToString(
                            "yyyy-MM-ddTHH:mm:ss")
            };
        }

        /// <summary>
        /// Creates a failed validation result.
        /// </summary>
        public static LicenseValidationResult CreateFailure(
            string message)
        {
            return new LicenseValidationResult
            {
                Success =
                    false,

                IsLicenseActive =
                    false,

                Message =
                    message
            };
        }

    }// A.End Class


    /// <summary>
    /// یک پیام یا نظرسنجی که در پاسخ validate برای کلاینت فرستاده می‌شود.
    ///   AnnouncementType -> Message یا Survey.
    ///   SurveyOptions    -> گزینه‌های نظرسنجی (برای پیام خالی است).
    ///   DailyShowCount   -> چند بار در روز (با هر بار باز شدن برنامه) نشان داده شود.
    ///   IsLocked         -> قفل برنامه: کلاینت فقط دکمه «خروج از برنامه» را نشان می‌دهد.
    /// کلاینت بعد از دیدن پیام (یا جواب دادن) آن را با POST /api/announcement/answer ثبت می‌کند.
    /// </summary>
    public class ClientAnnouncement
    {
        public int AnnouncementId { get; set; }

        public string Title { get; set; }

        public string Body { get; set; }

        public string AnnouncementType { get; set; }

        public List<string> SurveyOptions { get; set; }

        public int DailyShowCount { get; set; }

        public bool IsLocked { get; set; }

    }// A.End Class
}