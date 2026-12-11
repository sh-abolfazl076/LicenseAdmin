// System
using System;

namespace LicenseAdmin.BusinessLayer.Models
{
    /// <summary>
    /// وضعیت یک افزونه برای یک لایسنس (یک ردیف در پنجره «افزونه‌های لایسنس»).
    ///
    /// برای هر افزونه‌ی موجود یک ردیف ساخته می‌شود، چه به لایسنس داده شده باشد چه نه.
    ///   StatusText -> داده نشده / فعال / غیرفعال / منقضی / هنوز شروع نشده / افزونه غیرفعال.
    ///   IsOn       -> الان برای این لایسنس کار می‌کند (فقط وضعیت «فعال»).
    ///   StartDate / ExpirationDate -> بازه‌ی اعتبار (اختیاری)؛ ...Text همان به شمسی.
    /// </summary>
    public class LicenseFeatureInfo
    {
        public int FeatureId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? ExpirationDate { get; set; }

        public string StatusText { get; set; }
        public bool IsOn { get; set; }
        public string StartDateText { get; set; }
        public string ExpirationDateText { get; set; }

    }// A.End Class
}