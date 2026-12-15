// System
using System;

// Internal
using LicenseAdmin.BusinessLayer.Utilities;

namespace LicenseAdmin.BusinessLayer.Models
{
    /// <summary>
    /// اطلاعات یک مشتری برای نمایش در فرم‌ها (لیست و افزودن/ویرایش).
    ///
    /// فقط داده نگه می‌دارد و توسط CustomerService از روی جدول Customers پر می‌شود.
    ///   FullName -> نام و نام خانوادگی کنار هم.
    ///   Status   -> «فعال» یا «غیرفعال» (متن آماده برای ستون وضعیت گرید).
    ///   Initial  -> حرف اول نام (برای دایره‌ی کنار نام در لیست).
    ///   CreatedAtText -> تاریخ ثبت به شمسی (مثل 1405/09/16) برای ستون تاریخ گرید.
    /// </summary>
    public class CustomerInfo
    {
        public int CustomerId { get; set; }
        public string CustomerCode { get; set; }
        public long? PackageNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalId { get; set; }
        public string Phone { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string PostalCode { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public string FullName
        {
            get { return (FirstName + " " + LastName).Trim(); }
        }

        public string Status
        {
            get { return IsActive ? "فعال" : "غیرفعال"; }
        }

        // حرف اول نام کامل؛ اگر نامی نبود علامت سؤال
        public string Initial
        {
            get
            {
                string name = FullName;

                return name.Length == 0 ? "؟" : name.Substring(0, 1);
            }
        }

        // تاریخ ثبت مشتری به شمسی (فقط تاریخ، بدون ساعت)
        public string CreatedAtText
        {
            get { return PersianHelper.ToPersian(CreatedAt); }
        }
    }// A.End Class
}