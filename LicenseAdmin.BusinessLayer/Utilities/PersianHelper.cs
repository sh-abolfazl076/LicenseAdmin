// System
using System;
using System.Text;
using System.Globalization;

namespace LicenseAdmin.BusinessLayer.Utilities
{
    /// <summary>
    /// © 2025-2026 Abolfazl SH.M - All Rights Reserved | Unauthorized sale or distribution prohibited
    ///
    /// تنها جای تبدیل تاریخ در برنامهٔ LicenseAdmin.
    ///
    /// قاعدهٔ کلی:
    ///   - دیتابیس همیشه میلادی (و ساعت‌ها به وقت UTC) است.
    ///   - هر چیزی که کاربر می‌بیند یا تایپ می‌کند شمسی است (گرید، فرم، کادر تاریخ).
    ///   - هر چیزی که به نرم‌افزار حسابداری (API) فرستاده می‌شود میلادی و با InvariantCulture است،
    ///     چون این برنامه با فرهنگ فارسی اجرا می‌شود و ToString معمولی سال شمسی می‌نویسد.
    ///
    /// متدها:
    ///   ToPersian        -> تاریخ میلادی به متن شمسی «1405/09/16» (یا با ساعت «1405/09/16 14:30»).
    ///   TryParsePersian  -> متن شمسی که کاربر تایپ کرده به تاریخ میلادی (برای ذخیره در دیتابیس).
    ///   ToServerDate     -> متن میلادی «2026-12-07» برای ارسال به نرم‌افزار حسابداری.
    ///   ToServerDateTime -> متن میلادی «2026-12-07T00:00:00» برای ارسال به نرم‌افزار حسابداری.
    ///
    /// قاعدهٔ ساعت: فقط تاریخ (withTime = false) به وقت محلی تبدیل نمی‌شود تا روز سررسید جابه‌جا نشود؛
    /// تاریخ و ساعت (withTime = true) از UTC به وقت محلی کامپیوتر می‌رود.
    /// </summary>
    public static class PersianHelper
    {
        #region Fields

        // تقویم شمسی (یک نمونه برای همهٔ تبدیل‌ها)
        private static readonly PersianCalendar Calendar = new PersianCalendar();

        // کوچک‌ترین سالی که کاربر می‌تواند تایپ کند (جلوی سال‌های بی‌معنی مثل 1 را می‌گیرد)
        private const int MinPersianYear = 1000;

        private const string ServerDateFormat = "yyyy-MM-dd";
        private const string ServerDateTimeFormat = "yyyy-MM-ddTHH:mm:ss";

        #endregion


        #region Display (Gregorian to Persian)

        // تاریخ میلادی را به متن شمسی تبدیل می‌کند. اگر مقدار خالی یا نامعتبر باشد، رشتهٔ خالی برمی‌گرداند.
        public static string ToPersian(DateTime? date, bool withTime = false)
        {
            if (!date.HasValue)
                return string.Empty;

            DateTime value = date.Value;

            // ساعت از UTC به وقت محلی برده می‌شود (تاریخ ساده دست نمی‌خورد)
            if (withTime && value.Kind != DateTimeKind.Local)
                value = DateTime.SpecifyKind(value, DateTimeKind.Utc).ToLocalTime();

            if (value < Calendar.MinSupportedDateTime || value > Calendar.MaxSupportedDateTime)
                return string.Empty;

            string text = string.Format(
                CultureInfo.InvariantCulture,
                "{0:0000}/{1:00}/{2:00}",
                Calendar.GetYear(value),
                Calendar.GetMonth(value),
                Calendar.GetDayOfMonth(value));

            if (withTime)
                text += " " + value.ToString("HH:mm", CultureInfo.InvariantCulture);

            return text;
        }// End Method

        #endregion


        #region Input (Persian to Gregorian)

        // متن شمسی که کاربر تایپ کرده را به تاریخ میلادی تبدیل می‌کند (برای ذخیره در دیتابیس).
        // قالب: سال/ماه/روز با جداکنندهٔ / یا - یا . ؛ رقم فارسی و عربی هم قبول است.
        // متن هشت‌رقمی بدون جداکننده (مثل 14050922) هم قبول است.
        // اگر متن خالی یا تاریخ غیرواقعی باشد false برمی‌گرداند.
        public static bool TryParsePersian(string text, out DateTime date)
        {
            date = DateTime.MinValue;

            if (string.IsNullOrWhiteSpace(text))
                return false;

            string latin = ToLatinDigits(text.Trim());
            int year, month, day;

            if (latin.Length == 8 && latin.IndexOfAny(new[] { '/', '-', '.' }) < 0)
            {
                if (!int.TryParse(latin.Substring(0, 4), NumberStyles.None, CultureInfo.InvariantCulture, out year)
                    || !int.TryParse(latin.Substring(4, 2), NumberStyles.None, CultureInfo.InvariantCulture, out month)
                    || !int.TryParse(latin.Substring(6, 2), NumberStyles.None, CultureInfo.InvariantCulture, out day))
                    return false;
            }
            else
            {
                string[] parts = latin.Split(new[] { '/', '-', '.' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length != 3
                    || !int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out year)
                    || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out month)
                    || !int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out day))
                    return false;
            }

            if (year < MinPersianYear || year > Calendar.GetYear(Calendar.MaxSupportedDateTime))
                return false;

            if (month < 1 || month > 12 || day < 1 || day > Calendar.GetDaysInMonth(year, month))
                return false;

            date = Calendar.ToDateTime(year, month, day, 0, 0, 0, 0);
            return true;
        }// End Method

        // رقم فارسی (۰-۹) و عربی (٠-٩) را به رقم لاتین تبدیل می‌کند.
        private static string ToLatinDigits(string text)
        {
            var builder = new StringBuilder(text.Length);

            foreach (char c in text)
            {
                if (c >= '\u06F0' && c <= '\u06F9')
                    builder.Append((char)('0' + (c - '\u06F0')));
                else if (c >= '\u0660' && c <= '\u0669')
                    builder.Append((char)('0' + (c - '\u0660')));
                else
                    builder.Append(c);
            }

            return builder.ToString();
        }// End Method

        #endregion


        #region Server (Gregorian text for the API)

        // تاریخ را به متن میلادی «yyyy-MM-dd» برای ارسال به نرم‌افزار حسابداری تبدیل می‌کند (خالی = null).
        public static string ToServerDate(DateTime? date)
        {
            return date.HasValue ? date.Value.ToString(ServerDateFormat, CultureInfo.InvariantCulture) : null;
        }// End Method

        // تاریخ و ساعت را به متن میلادی «yyyy-MM-ddTHH:mm:ss» برای ارسال به نرم‌افزار حسابداری تبدیل می‌کند (خالی = null).
        public static string ToServerDateTime(DateTime? date)
        {
            return date.HasValue ? date.Value.ToString(ServerDateTimeFormat, CultureInfo.InvariantCulture) : null;
        }// End Method

        #endregion

    }// A.End Class
}