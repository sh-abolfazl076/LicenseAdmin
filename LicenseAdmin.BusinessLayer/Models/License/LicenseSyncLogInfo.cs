// System
using System;

namespace LicenseAdmin.BusinessLayer.Models
{
    /// <summary>
    /// یک ردیف از لاگ ارتباط کلاینت با سرور (جدول LicenseSyncLogs) برای پنجره LicenseHistory.
    ///
    /// SyncTypeText و ResultText متن‌های فارسی نوع ارتباط و نتیجه‌اند.
    /// CreatedAtText را خود پنجره با تاریخ و ساعت شمسی پر می‌کند.
    /// </summary>
    public class LicenseSyncLogInfo
    {
        public long SyncLogId { get; set; }
        public int LicenseId { get; set; }
        public int? DeviceId { get; set; }
        public string SyncType { get; set; }
        public string ClientVersion { get; set; }
        public bool Succeeded { get; set; }
        public DateTime CreatedAt { get; set; }

        // تاریخ شمسی که پنجره پر می‌کند
        public string CreatedAtText { get; set; }

        public string SyncTypeText
        {
            get
            {
                switch (SyncType)
                {
                    case "Activation": return "فعال‌سازی";
                    case "Sync": return "همگام‌سازی";
                    case "Heartbeat": return "چک دوره‌ای";
                    default: return SyncType;
                }
            }
        }

        public string ResultText
        {
            get { return Succeeded ? "موفق" : "ناموفق"; }
        }
    }// A.End Class
}