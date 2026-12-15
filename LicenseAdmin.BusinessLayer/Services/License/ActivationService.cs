using System;
using Accounting.DataLayer.Context;
using Accounting.DataLayer.EntityModel;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.DataLayer.Services;

namespace LicenseAdmin.BusinessLayer.Services
{
    /// <summary>
    /// Handles license activation for a device.
    /// </summary>
    public class ActivationService
    {
        private readonly LicenseRepo _licenseRepository;

        private readonly DeviceRepo _deviceRepository;

        private readonly ActivationHistoryRepo
            _activationHistoryRepository;

        public ActivationService()
        {
            _licenseRepository =
                new LicenseRepo();

            _deviceRepository =
                new DeviceRepo();

            _activationHistoryRepository =
                new ActivationHistoryRepo();
        }

        /// <summary>
        /// Activates the license for the specified device.
        /// </summary>
        public ActivationResult Activate(
            string licenseKey,
            string deviceFingerprint,
            string computerName,
            string operatingSystem,
            string clientVersion,
            string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(
                licenseKey))
            {
                return ActivationResult.CreateFailure(
                    "کلید لایسنس الزامی است.");
            }

            if (string.IsNullOrWhiteSpace(
                deviceFingerprint))
            {
                return ActivationResult.CreateFailure(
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
                return ActivationResult.CreateFailure(
                    "لایسنس مورد نظر پیدا نشد.");
            }

            // Status, customer and dates (shared rule).
            string problem =
                LicenseService.CheckUsable(
                    license);

            if (problem != null)
            {
                return ActivationResult.CreateFailure(
                    problem);
            }

            // One device belongs to one license only.
            // If this device is already registered on another license (any status),
            // it can not be activated with a different license key.
            if (_deviceRepository.ExistsOnOtherLicense(
                license.LicenseId,
                normalizedFingerprint))
            {
                return ActivationResult.CreateFailure(
                    "این دستگاه قبلاً با لایسنس دیگری فعال شده است. برای انتقال با پشتیبانی تماس بگیرید.");
            }

            DateTime now =
                DateTime.UtcNow;

            Devices existingDevice =
                _deviceRepository.GetByFingerprint(
                    license.LicenseId,
                    normalizedFingerprint);

            if (existingDevice != null)
            {
                if (string.Equals(
                    existingDevice.Status,
                    AppConstant.DeviceActive,
                    StringComparison.OrdinalIgnoreCase))
                {
                    _deviceRepository.UpdateLastSeen(
                        existingDevice.DeviceId,
                        now);

                    AddHistory(
                        license.LicenseId,
                        existingDevice.DeviceId,
                        "Activated",
                        "دستگاه فعال برای لایسنس استفاده شد.",
                        ipAddress);

                    return ActivationResult.CreateSuccess(
                        license.LicenseId,
                        existingDevice.DeviceId,
                        false,
                        "این دستگاه قبلاً برای این لایسنس فعال شده است.",
                        GetCustomerName(license),
                        license.LicenseKey,
                        license.ExpirationDate);
                }

                // A blocked device can never be activated by the client.
                if (string.Equals(
                    existingDevice.Status,
                    AppConstant.DeviceBlocked,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return ActivationResult.CreateFailure(
                        "این دستگاه توسط مدیر مسدود شده است.");
                }

                // A deactivated device needs a free slot again.
                if (!license.IsUnlimitedDevices &&
                    _deviceRepository.GetActiveCountByLicenseId(
                        license.LicenseId) >=
                    license.MaxDevices.GetValueOrDefault())
                {
                    return ActivationResult.CreateFailure(
                        "تعداد دستگاه‌های مجاز برای این لایسنس تکمیل شده است.");
                }

                _deviceRepository.Reactivate(
                    existingDevice.DeviceId,
                    now);

                AddHistory(
                    license.LicenseId,
                    existingDevice.DeviceId,
                    "Activated",
                    "دستگاه غیرفعال دوباره فعال شد.",
                    ipAddress);

                return ActivationResult.CreateSuccess(
                    license.LicenseId,
                    existingDevice.DeviceId,
                    false,
                    "دستگاه با موفقیت دوباره فعال شد.",
                    GetCustomerName(license),
                    license.LicenseKey,
                    license.ExpirationDate);
            }

            if (!license.IsUnlimitedDevices)
            {
                int activeDeviceCount =
                    _deviceRepository
                        .GetActiveCountByLicenseId(
                            license.LicenseId);

                int maxDevices =
                    license.MaxDevices
                        .GetValueOrDefault();

                if (activeDeviceCount >= maxDevices)
                {
                    return ActivationResult.CreateFailure(
                        "تعداد دستگاه‌های مجاز برای این لایسنس تکمیل شده است.");
                }
            }

            Devices device =
                new Devices
                {
                    LicenseId =
                        license.LicenseId,

                    DeviceFingerprint =
                        normalizedFingerprint,

                    ComputerName =
                        NormalizeValue(
                            computerName),

                    OperatingSystem =
                        NormalizeValue(
                            operatingSystem),

                    ClientVersion =
                        NormalizeValue(
                            clientVersion),

                    Status =
                        AppConstant.DeviceActive,

                    ActivatedAt =
                        now,

                    LastSeenAt =
                        now,

                    CreatedAt =
                        now
                };

            _deviceRepository.Add(
                device);

            AddHistory(
                license.LicenseId,
                device.DeviceId,
                "Activated",
                "دستگاه جدید برای لایسنس فعال شد.",
                ipAddress);

            return ActivationResult.CreateSuccess(
                license.LicenseId,
                device.DeviceId,
                true,
                "لایسنس با موفقیت روی این دستگاه فعال شد.",
                GetCustomerName(license),
                license.LicenseKey,
                license.ExpirationDate);
        }

        /// <summary>
        /// Deactivates this device for the license. The client asks it, for example to use the
        /// same license on another computer. Returns null when it is done, otherwise the reason.
        /// A deactivated device can be activated again later (it needs a free slot).
        /// </summary>
        public string Deactivate(
            string licenseKey,
            string deviceFingerprint,
            string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(
                licenseKey) ||
                string.IsNullOrWhiteSpace(
                    deviceFingerprint))
            {
                return "کلید لایسنس و شناسه دستگاه الزامی است.";
            }

            Licenses license =
                _licenseRepository.GetByLicenseKey(
                    licenseKey.Trim());

            if (license == null)
            {
                return "لایسنس مورد نظر پیدا نشد.";
            }

            Devices device =
                _deviceRepository.GetByFingerprint(
                    license.LicenseId,
                    deviceFingerprint.Trim());

            if (device == null)
            {
                return "این دستگاه برای لایسنس ثبت نشده است.";
            }

            // A blocked device is only changed by the admin.
            if (string.Equals(
                device.Status,
                AppConstant.DeviceBlocked,
                StringComparison.OrdinalIgnoreCase))
            {
                return "این دستگاه توسط مدیر مسدود شده است.";
            }

            // Already deactivated: nothing to do, and it is a success.
            if (!string.Equals(
                device.Status,
                AppConstant.DeviceActive,
                StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            _deviceRepository.UpdateStatus(
                device.DeviceId,
                AppConstant.DeviceDeactivated);

            AddHistory(
                license.LicenseId,
                device.DeviceId,
                AppConstant.HistoryDeactivated,
                "دستگاه توسط خود کاربر غیرفعال شد.",
                ipAddress);

            return null;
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
        /// Adds a valid activation history record.
        /// </summary>
        private void AddHistory(
            int licenseId,
            int? deviceId,
            string action,
            string reason,
            string ipAddress)
        {
            ActivationHistory history =
                new ActivationHistory
                {
                    LicenseId =
                        licenseId,

                    DeviceId =
                        deviceId,

                    Action =
                        action,

                    Reason =
                        reason,

                    PerformedBy =
                        "Client",

                    IpAddress =
                        NormalizeValue(
                            ipAddress),

                    CreatedAt =
                        DateTime.UtcNow
                };

            _activationHistoryRepository.Add(
                history);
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