using System;

namespace LicenseAdmin.BusinessLayer.Models
{
    public class LicenseInfo
    {
        public int LicenseId { get; set; }

        public int CustomerId { get; set; }

        public string CustomerCode { get; set; }

        public long? PackageNumber { get; set; }

        public string CustomerName { get; set; }

        public string LicenseKey { get; set; }

        public string Status { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? ExpirationDate { get; set; }

        public int? MaxDevices { get; set; }

        public bool IsUnlimitedDevices { get; set; }

        public int? TransferLimit { get; set; }

        public bool IsActive { get; set; }

        public DateTime IssuedAt { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}