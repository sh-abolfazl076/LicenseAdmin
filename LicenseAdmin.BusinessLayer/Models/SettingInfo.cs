// System
using System;

namespace LicenseAdmin.BusinessLayer.Models
{
    /// <summary>
    /// اطلاعات یک تنظیم سرور برای نمایش در فرم‌ها (لیست و افزودن/ویرایش).
    ///
    /// فقط داده نگه می‌دارد و توسط SettingService از روی جدول RemoteSettings پر می‌شود.
    ///   LicenseKey  -> خالی = تنظیم همگانی.
    ///   ScopeText   -> «همگانی» یا کلید لایسنس (برای ستون گرید).
    ///   ValueShort  -> مقدار کوتاه‌شده در یک خط؛ هش رمز پشتیبان نشان داده نمی‌شود.
    ///   IsPassword  -> این تنظیم هش رمز پشتیبان است.
    ///   IsMainKey   -> کلید اصلی و همگانی که سرور و کلاینت به آن نیاز دارند (حذف نمی‌شود).
    ///   UpdatedAtText -> تاریخ شمسی آخرین تغییر (توسط SettingService پر می‌شود).
    /// </summary>
    public class SettingInfo
    {
        public int SettingId { get; set; }
        public int? LicenseId { get; set; }
        public string LicenseKey { get; set; }
        public string SettingKey { get; set; }
        public string SettingValue { get; set; }
        public string Description { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string UpdatedBy { get; set; }

        public string ScopeText { get; set; }
        public string ValueShort { get; set; }
        public string UpdatedAtText { get; set; }
        public bool IsPassword { get; set; }
        public bool IsMainKey { get; set; }

    }// A.End Class
}