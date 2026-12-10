// System
using System;
using System.Globalization;

namespace LicenseAdmin.BusinessLayer.Utilities
{
    /// <summary>
    /// © 2025-2026 Abolfazl SH.M - All Rights Reserved | Unauthorized sale or distribution prohibited
    ///
    /// ابزار تبدیل تاریخ میلادی به متن شمسی برای نمایش در برنامهٔ LicenseAdmin.
    ///
    /// دیتابیس لایسنس همهٔ تاریخ‌ها را میلادی و به وقت UTC نگه می‌دارد و شمسی فقط برای نمایش
    /// به کاربر است. هر جا (گرید، فرم، تبدیل‌کنندهٔ XAML) لازم بود تاریخ شمسی نشان داده شود،
    /// فقط از همین کلاس استفاده کند تا منطق تبدیل در یک جا بماند.
    ///
    /// قاعدهٔ تبدیل:
    ///   - فقط تاریخ (withTime = false): تاریخ همان‌طور که ذخیره شده نمایش داده می‌شود و
    ///     به وقت محلی تبدیل نمی‌شود، تا روز تاریخ‌هایی مثل سررسید لایسنس جابه‌جا نشود.
    ///   - تاریخ و ساعت (withTime = true): مقدار از UTC به وقت محلی کامپیوتر تبدیل می‌شود.
    ///   - مقدار خالی (null) یا تاریخ بیرون از بازهٔ تقویم شمسی (مثل 0001/01/01) رشتهٔ خالی می‌دهد.
    ///
    /// خروجی: «1405/09/16» یا با ساعت «1405/09/16 14:30».
    /// </summary>
    public static class PersianHelper
    {
        #region Fields

        // تقویم شمسی (یک نمونه برای همهٔ تبدیل‌ها)
        private static readonly PersianCalendar Calendar = new PersianCalendar();

        #endregion


        #region Convert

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

    }// A.End Class
}