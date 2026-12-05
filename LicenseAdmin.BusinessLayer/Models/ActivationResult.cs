using System;

namespace LicenseAdmin.BusinessLayer.Models
{
    /// <summary>
    /// Result returned after license activation.
    /// </summary>
    public class ActivationResult
    {
        public bool Success { get; set; }

        public string Message { get; set; }

        public int? DeviceId { get; set; }

        public int? LicenseId { get; set; }

        public bool IsNewDevice { get; set; }

        public string CustomerName { get; set; }

        public string LicenseKey { get; set; }

        public DateTime? ExpirationDate { get; set; }

        public static ActivationResult CreateSuccess(
            int licenseId,
            int deviceId,
            bool isNewDevice,
            string message,
            string customerName,
            string licenseKey,
            DateTime? expirationDate)
        {
            return new ActivationResult
            {
                Success =
                    true,

                LicenseId =
                    licenseId,

                DeviceId =
                    deviceId,

                IsNewDevice =
                    isNewDevice,

                Message =
                    message,

                CustomerName =
                    customerName,

                LicenseKey =
                    licenseKey,

                ExpirationDate =
                    expirationDate
            };
        }

        public static ActivationResult CreateFailure(
            string message)
        {
            return new ActivationResult
            {
                Success =
                    false,

                Message =
                    message
            };
        }
    }
}