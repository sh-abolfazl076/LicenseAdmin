using System;

namespace LicenseAdmin.BusinessLayer.Models
{
    public class LicenseSyncResult
    {
        public bool Success { get; set; }

        public string Message { get; set; }

        public int? LicenseId { get; set; }

        public int? DeviceId { get; set; }

        public string LicenseKey { get; set; }

        public string LicenseStatus { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? ExpirationDate { get; set; }

        public int? MaxDevices { get; set; }

        public bool IsUnlimitedDevices { get; set; }

        public int? TransferLimit { get; set; }

        public string ClientVersion { get; set; }

        public DateTime? LastSyncAt { get; set; }

        public static LicenseSyncResult CreateSuccess(
            int licenseId,
            int deviceId,
            string licenseKey,
            string licenseStatus,
            DateTime? startDate,
            DateTime? expirationDate,
            int? maxDevices,
            bool isUnlimitedDevices,
            int? transferLimit,
            string clientVersion,
            DateTime lastSyncAt,
            string message)
        {
            return new LicenseSyncResult
            {
                Success = true,

                Message =
                    message,

                LicenseId =
                    licenseId,

                DeviceId =
                    deviceId,

                LicenseKey =
                    licenseKey,

                LicenseStatus =
                    licenseStatus,

                StartDate =
                    startDate,

                ExpirationDate =
                    expirationDate,

                MaxDevices =
                    maxDevices,

                IsUnlimitedDevices =
                    isUnlimitedDevices,

                TransferLimit =
                    transferLimit,

                ClientVersion =
                    clientVersion,

                LastSyncAt =
                    lastSyncAt
            };
        }

        public static LicenseSyncResult CreateFailure(
            string message)
        {
            return new LicenseSyncResult
            {
                Success =
                    false,

                Message =
                    message
            };
        }
    }
}