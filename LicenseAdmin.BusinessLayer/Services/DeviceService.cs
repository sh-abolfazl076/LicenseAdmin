using System;
using System.Collections.Generic;
using System.Linq;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.DataLayer.EntityModel;
using LicenseAdmin.DataLayer.Services;

namespace LicenseAdmin.BusinessLayer.Services
{
    public class DeviceService
    {
        private readonly DeviceRepository _deviceRepository;

        private readonly LicenseRepository _licenseRepository;

        public DeviceService()
        {
            _deviceRepository =
                new DeviceRepository();

            _licenseRepository =
                new LicenseRepository();
        }

        public List<DeviceInfo> GetByLicenseId(
            int licenseId)
        {
            List<Devices> devices =
                _deviceRepository.GetByLicenseId(
                    licenseId);

            return devices
                .Select(MapToDeviceInfo)
                .ToList();
        }

        public DeviceInfo GetById(
            int deviceId)
        {
            Devices device =
                _deviceRepository.GetById(
                    deviceId);

            if (device == null)
            {
                return null;
            }

            return MapToDeviceInfo(device);
        }

        public bool AddDevice(
            int licenseId,
            string deviceFingerprint,
            string computerName,
            string operatingSystem,
            string clientVersion)
        {
            if (licenseId <= 0)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(
                deviceFingerprint))
            {
                return false;
            }

            Licenses license =
                _licenseRepository.GetById(
                    licenseId);

            if (license == null ||
                !license.IsActive)
            {
                return false;
            }

            string fingerprint =
                deviceFingerprint.Trim();

            Devices existingDevice =
                _deviceRepository.GetByFingerprint(
                    licenseId,
                    fingerprint);

            if (existingDevice != null)
            {
                return false;
            }

            Devices device = new Devices
            {
                LicenseId =
                    licenseId,

                DeviceFingerprint =
                    fingerprint,

                ComputerName =
                    string.IsNullOrWhiteSpace(
                        computerName)
                        ? null
                        : computerName.Trim(),

                OperatingSystem =
                    string.IsNullOrWhiteSpace(
                        operatingSystem)
                        ? null
                        : operatingSystem.Trim(),

                ClientVersion =
                    string.IsNullOrWhiteSpace(
                        clientVersion)
                        ? null
                        : clientVersion.Trim(),

                Status =
                    "Active",

                ActivatedAt =
                    DateTime.Now,

                CreatedAt =
                    DateTime.Now
            };

            _deviceRepository.Add(device);

            return true;
        }

        public void UpdateStatus(
            int deviceId,
            bool isActive)
        {
            string status =
                isActive
                    ? "Active"
                    : "Inactive";

            _deviceRepository.UpdateStatus(
                deviceId,
                status);
        }

        private DeviceInfo MapToDeviceInfo(
            Devices device)
        {
            return new DeviceInfo
            {
                DeviceId =
                    device.DeviceId,

                LicenseId =
                    device.LicenseId,

                DeviceFingerprint =
                    device.DeviceFingerprint,

                ComputerName =
                    device.ComputerName,

                OperatingSystem =
                    device.OperatingSystem,

                ClientVersion =
                    device.ClientVersion,

                Status =
                    device.Status,

                ActivatedAt =
                    device.ActivatedAt,

                DeactivatedAt =
                    device.DeactivatedAt,

                LastSeenAt =
                    device.LastSeenAt,

                LastSyncAt =
                    device.LastSyncAt,

                CreatedAt =
                    device.CreatedAt,

                UpdatedAt =
                    device.UpdatedAt
            };
        }


        public void UpdateLastSync(
            int deviceId,
            DateTime lastSyncAt)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                Devices device =
                    context.Devices
                        .FirstOrDefault(x =>
                            x.DeviceId == deviceId);

                if (device == null)
                {
                    return;
                }

                device.LastSyncAt =
                    lastSyncAt;

                device.UpdatedAt =
                    DateTime.Now;

                context.SaveChanges();
            }
        }


    }
}