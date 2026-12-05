using System;

namespace LicenseAdmin.BusinessLayer.Models
{
    /// <summary>
    /// Result returned after license validation.
    /// </summary>
    public class LicenseValidationResult
    {
        public bool Success { get; set; }

        public bool IsLicenseActive { get; set; }

        public string Message { get; set; }

        public string CustomerName { get; set; }

        public string LicenseKey { get; set; }

        public string ExpirationDate { get; set; }

        /// <summary>
        /// Creates a successful validation result.
        /// </summary>
        public static LicenseValidationResult CreateSuccess(
            string message,
            string customerName,
            string licenseKey,
            DateTime? expirationDate)
        {
            return new LicenseValidationResult
            {
                Success =
                    true,

                IsLicenseActive =
                    true,

                Message =
                    message,

                CustomerName =
                    customerName,

                LicenseKey =
                    licenseKey,

                ExpirationDate =
                    expirationDate?
                        .ToString(
                            "yyyy-MM-ddTHH:mm:ss")
            };
        }

        /// <summary>
        /// Creates a failed validation result.
        /// </summary>
        public static LicenseValidationResult CreateFailure(
            string message)
        {
            return new LicenseValidationResult
            {
                Success =
                    false,

                IsLicenseActive =
                    false,

                Message =
                    message
            };
        }
    }
}