using System;

namespace LicenseAdmin.BusinessLayer.Models
{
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
    }
}