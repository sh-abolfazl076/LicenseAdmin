// System
using System;

namespace LicenseAdmin.BusinessLayer.Models
{
    /// <summary>
    /// یک ردیف از تاریخچه فعال‌سازی لایسنس (جدول ActivationHistory) برای پنجره LicenseHistory.
    ///
    /// ActionText متن فارسی عملیات است. CreatedAtText را خود پنجره با تاریخ و ساعت شمسی پر می‌کند.
    /// </summary>
    public class ActivationHistoryInfo
    {
        public long HistoryId { get; set; }
        public int LicenseId { get; set; }
        public int? DeviceId { get; set; }
        public string Action { get; set; }
        public string Reason { get; set; }
        public string PerformedBy { get; set; }
        public string IpAddress { get; set; }
        public DateTime CreatedAt { get; set; }

        // تاریخ شمسی که پنجره پر می‌کند
        public string CreatedAtText { get; set; }

        public string ActionText
        {
            get
            {
                switch (Action)
                {
                    case "Activated": return "فعال‌سازی";
                    case "Deactivated": return "غیرفعال‌سازی";
                    case "Released": return "آزادسازی";
                    case "Blocked": return "مسدودسازی";
                    case "Transferred": return "انتقال";
                    case "RemoteDisabled": return "غیرفعال‌سازی از راه دور";
                    default: return Action;
                }
            }
        }
    }// A.End Class
}