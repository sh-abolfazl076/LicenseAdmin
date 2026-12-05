using System;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.DataLayer.EntityModel;
using LicenseAdmin.DataLayer.Services;

namespace LicenseAdmin.BusinessLayer.Services
{
    /// <summary>
    /// Validates an existing license and device.
    /// </summary>
    public class LicenseValidationService
    {
        private readonly LicenseRepository _licenseRepository;

        private readonly DeviceRepository _deviceRepository;

        public LicenseValidationService()
        {
            _licenseRepository =
                new LicenseRepository();

            _deviceRepository =
                new DeviceRepository();
        }

        /// <summary>
        /// Validates the license and device.
        /// </summary>
        public LicenseValidationResult Validate(
            string licenseKey,
            string deviceFingerprint,
            string machineName,
            string applicationVersion,
            string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(
                licenseKey))
            {
                return LicenseValidationResult.CreateFailure(
                    "کلید لایسنس الزامی است.");
            }

            if (string.IsNullOrWhiteSpace(
                deviceFingerprint))
            {
                return LicenseValidationResult.CreateFailure(
                    "شناسه دستگاه الزامی است.");
            }

            string normalizedLicenseKey =
                licenseKey.Trim();

            string normalizedFingerprint =
                deviceFingerprint.Trim();

            Licenses license =
                _licenseRepository.GetByLicenseKey(
                    normalizedLicenseKey);

            if (license == null)
            {
                return LicenseValidationResult.CreateFailure(
                    "لایسنس مورد نظر پیدا نشد.");
            }

            // Admin controls the license state.
            if (!license.IsActive)
            {
                return LicenseValidationResult.CreateFailure(
                    "این لایسنس توسط مدیر غیرفعال شده است.");
            }

            DateTime now =
                DateTime.Now;

            if (license.StartDate.HasValue &&
                now < license.StartDate.Value)
            {
                return LicenseValidationResult.CreateFailure(
                    "تاریخ شروع لایسنس هنوز فرا نرسیده است.");
            }

            if (license.ExpirationDate.HasValue &&
                now > license.ExpirationDate.Value)
            {
                return LicenseValidationResult.CreateFailure(
                    "اعتبار این لایسنس به پایان رسیده است.");
            }

            Devices device =
                _deviceRepository.GetByFingerprint(
                    license.LicenseId,
                    normalizedFingerprint);

            if (device == null)
            {
                return LicenseValidationResult.CreateFailure(
                    "این دستگاه برای لایسنس ثبت نشده است.");
            }

            if (!string.Equals(
                device.Status,
                "Active",
                StringComparison.OrdinalIgnoreCase))
            {
                return LicenseValidationResult.CreateFailure(
                    "این دستگاه غیرفعال شده است.");
            }

            // Update the last successful validation time.
            _deviceRepository.UpdateLastSeen(
                device.DeviceId,
                now);

            return LicenseValidationResult.CreateSuccess(
                "لایسنس معتبر است.",
                GetCustomerName(license),
                license.LicenseKey,
                license.ExpirationDate);
        }

        /// <summary>
        /// Returns the customer display name.
        /// </summary>
        private string GetCustomerName(
            Licenses license)
        {
            if (license == null ||
                license.Customers == null)
            {
                return null;
            }

            string firstName =
                NormalizeValue(
                    license.Customers.FirstName);

            string lastName =
                NormalizeValue(
                    license.Customers.LastName);

            string fullName =
                string.Join(
                    " ",
                    new[]
                    {
                        firstName,
                        lastName
                    });

            if (!string.IsNullOrWhiteSpace(
                fullName))
            {
                return fullName;
            }

            string companyName =
                NormalizeValue(
                    license.Customers.CompanyName);

            if (!string.IsNullOrWhiteSpace(
                companyName))
            {
                return companyName;
            }

            return NormalizeValue(
                license.Customers.Name);
        }

        /// <summary>
        /// Returns a trimmed value or null.
        /// </summary>
        private string NormalizeValue(
            string value)
        {
            if (string.IsNullOrWhiteSpace(
                value))
            {
                return null;
            }

            return value.Trim();
        }
    }
}