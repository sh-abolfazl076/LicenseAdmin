using System;

namespace LicenseAdmin.BusinessLayer.Models
{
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

        public bool IsActive
        {
            get
            {
                return string.Equals(
                    Status,
                    "Active",
                    StringComparison.OrdinalIgnoreCase);
            }
        }
    }
}