// System
using Accounting.DataLayer.Context;
// Internal
using LicenseAdmin.BusinessLayer.Utilities;
using System;

namespace LicenseAdmin.BusinessLayer.Models
{
    /// <summary>
    /// اطلاعات یک دستگاه فعال‌شده با لایسنس، برای پنجره DeviceList.
    ///
    ///   IsActive   -> آیا وضعیت دستگاه Active است.
    ///   StatusText -> متن فارسی وضعیت (فعال، غیرفعال، مسدود).
    /// دو متن آخر (ActivatedAtText و LastSeenAtText) را خود پنجره با تاریخ شمسی پر می‌کند.
    /// </summary>
    public class DeviceInfo
    {
        public int DeviceId { get; set; }
        public int LicenseId { get; set; }
        public string DeviceFingerprint { get; set; }
        public string ComputerName { get; set; }
        public string OperatingSystem { get; set; }
        public string ClientVersion { get; set; }
        public string Status { get; set; }
        public DateTime ActivatedAt { get; set; }
        public DateTime? DeactivatedAt { get; set; }
        public DateTime? LastSeenAt { get; set; }
        public DateTime? LastSyncAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // متن‌های شمسی که پنجره پر می‌کند
        public string ActivatedAtText { get; set; }
        public string LastSeenAtText { get; set; }

        public bool IsActive
        {
            get { return string.Equals(Status, AppConstant.DeviceActive, StringComparison.OrdinalIgnoreCase); }
        }

        public string StatusText
        {
            get
            {
                switch (Status)
                {
                    case AppConstant.DeviceActive: return "فعال";
                    case AppConstant.DeviceDeactivated: return "غیرفعال";
                    case AppConstant.DeviceBlocked: return "مسدود";
                    default: return Status;
                }
            }
        }
    }// A.End Class
}