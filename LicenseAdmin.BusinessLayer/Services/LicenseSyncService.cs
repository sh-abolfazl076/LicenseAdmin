using System;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.DataLayer.EntityModel;
using LicenseAdmin.DataLayer.Services;

namespace LicenseAdmin.BusinessLayer.Services
{
    public class LicenseSyncService
    {
        private readonly LicenseRepository _licenseRepository;
        private readonly DeviceRepository _deviceRepository;
        private readonly LicenseSyncLogRepository
            _licenseSyncLogRepository;

        public LicenseSyncService()
        {
            _licenseRepository =
                new LicenseRepository();

            _deviceRepository =
                new DeviceRepository();

            _licenseSyncLogRepository =
                new LicenseSyncLogRepository();
        }

        public LicenseSyncResult Sync(
            string licenseKey,
            string deviceFingerprint,
            string clientVersion)
        {
            if (string.IsNullOrWhiteSpace(
                licenseKey))
            {
                return LicenseSyncResult.CreateFailure(
                    "License key is required.");
            }

            if (string.IsNullOrWhiteSpace(
                deviceFingerprint))
            {
                return LicenseSyncResult.CreateFailure(
                    "Device fingerprint is required.");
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
                return LicenseSyncResult.CreateFailure(
                    "License was not found.");
            }

            Devices device =
                _deviceRepository.GetByFingerprint(
                    license.LicenseId,
                    normalizedFingerprint);

            if (device == null)
            {
                AddSyncLog(
                    license.LicenseId,
                    null,
                    clientVersion,
                    false);

                return LicenseSyncResult.CreateFailure(
                    "Device was not found.");
            }

            DateTime now =
                DateTime.Now;

            if (!license.IsActive)
            {
                AddSyncLog(
                    license.LicenseId,
                    device.DeviceId,
                    clientVersion,
                    false);

                return LicenseSyncResult.CreateFailure(
                    "License is inactive.");
            }

            if (string.Equals(
                device.Status,
                "Inactive",
                StringComparison.OrdinalIgnoreCase))
            {
                AddSyncLog(
                    license.LicenseId,
                    device.DeviceId,
                    clientVersion,
                    false);

                return LicenseSyncResult.CreateFailure(
                    "Device is inactive.");
            }

            if (license.StartDate.HasValue &&
                now < license.StartDate.Value)
            {
                AddSyncLog(
                    license.LicenseId,
                    device.DeviceId,
                    clientVersion,
                    false);

                return LicenseSyncResult.CreateFailure(
                    "License has not started yet.");
            }

            if (license.ExpirationDate.HasValue &&
                now > license.ExpirationDate.Value)
            {
                AddSyncLog(
                    license.LicenseId,
                    device.DeviceId,
                    clientVersion,
                    false);

                return LicenseSyncResult.CreateFailure(
                    "License has expired.");
            }

            string normalizedClientVersion =
                NormalizeValue(
                    clientVersion);

            _deviceRepository.UpdateLastSeen(
                device.DeviceId,
                now);

            _deviceRepository.UpdateLastSync(
                device.DeviceId,
                now);

            AddSyncLog(
                license.LicenseId,
                device.DeviceId,
                normalizedClientVersion,
                true);

            return LicenseSyncResult.CreateSuccess(
                license.LicenseId,
                device.DeviceId,
                license.LicenseKey,
                license.IsActive
                    ? "Active"
                    : "Inactive",
                license.StartDate,
                license.ExpirationDate,
                license.MaxDevices,
                license.IsUnlimitedDevices,
                license.TransferLimit,
                normalizedClientVersion,
                now,
                "License synchronized successfully.");
        }

        private void AddSyncLog(
            int licenseId,
            int? deviceId,
            string clientVersion,
            bool succeeded)
        {
            LicenseSyncLogs syncLog =
                new LicenseSyncLogs
                {
                    LicenseId =
                        licenseId,

                    DeviceId =
                        deviceId,

                    SyncType =
                        "License",

                    ClientVersion =
                        NormalizeValue(
                            clientVersion),

                    Succeeded =
                        succeeded,

                    CreatedAt =
                        DateTime.Now
                };

            _licenseSyncLogRepository.Add(
                syncLog);
        }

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