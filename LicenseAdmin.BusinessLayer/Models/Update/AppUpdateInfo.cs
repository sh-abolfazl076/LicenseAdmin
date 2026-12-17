// System
using System;

// Internal
using LicenseAdmin.BusinessLayer.Utilities;

namespace LicenseAdmin.BusinessLayer.Models
{
    /// <summary>
    /// اطلاعات یک نسخه‌ی نرم‌افزار. نام ویژگی‌ها با ستون‌های جدول AppUpdates یکی است.
    /// ویژگی‌های فقط‌خواندنی پایین برای نمایش در لیست‌اند.
    /// </summary>
    public class AppUpdateInfo
    {
        public int UpdateId { get; set; }
        public string FromVersion { get; set; }
        public string ToVersion { get; set; }
        public string Title { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string DownloadUrl { get; set; }
        public decimal? FileSizeMb { get; set; }
        public string Sha256 { get; set; }
        public string Tags { get; set; }
        public string Changes { get; set; }
        public string Target { get; set; }          // Everyone / Support / Customer
        public string PackageNumber { get; set; }
        public bool IsMandatory { get; set; }
        public bool IsActive { get; set; }

        public string ReleaseDateText { get { return PersianHelper.ToPersian(ReleaseDate); } }
        public string KindText { get { return IsMandatory ? "اجباری" : "اختیاری"; } }
        public string StatusText { get { return IsActive ? "فعال" : "غیرفعال"; } }
        public string TargetText
        {
            get { return Target == "Support" ? "دارای پشتیبانی" : Target == "Customer" ? "بسته " + PackageNumber : "همه"; }
        }
    }// A.End Class
}