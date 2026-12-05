using System;
using System.Collections.Generic;
using System.Linq;
using LicenseAdmin.DataLayer.EntityModel;

namespace LicenseAdmin.DataLayer.Services
{
    public class DeviceRepository
    {
        public List<Devices> GetByLicenseId(
            int licenseId)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                return context.Devices
                    .Where(x =>
                        x.LicenseId == licenseId)
                    .OrderByDescending(x => x.CreatedAt)
                    .ToList();
            }
        }

        public Devices GetById(
            int deviceId)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                return context.Devices
                    .FirstOrDefault(x =>
                        x.DeviceId == deviceId);
            }
        }

        public Devices GetByFingerprint(
            int licenseId,
            string deviceFingerprint)
        {
            if (string.IsNullOrWhiteSpace(
                deviceFingerprint))
            {
                return null;
            }

            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                string value =
                    deviceFingerprint.Trim();

                return context.Devices
                    .FirstOrDefault(x =>
                        x.LicenseId == licenseId &&
                        x.DeviceFingerprint == value);
            }
        }

        public void Add(
            Devices device)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                context.Devices.Add(device);

                context.SaveChanges();
            }
        }

        public void UpdateLastSeen(
            int deviceId,
            DateTime lastSeenAt)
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

                device.LastSeenAt =
                    lastSeenAt;

                device.UpdatedAt =
                    DateTime.Now;

                context.SaveChanges();
            }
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

        public void Reactivate(
            int deviceId,
            DateTime activatedAt)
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

                device.Status =
                    "Active";

                device.ActivatedAt =
                    activatedAt;

                device.DeactivatedAt =
                    null;

                device.LastSeenAt =
                    activatedAt;

                device.UpdatedAt =
                    DateTime.Now;

                context.SaveChanges();
            }
        }

        public void UpdateStatus(
            int deviceId,
            string status)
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

                device.Status =
                    status;

                if (string.Equals(
                    status,
                    "Inactive",
                    StringComparison.OrdinalIgnoreCase))
                {
                    device.DeactivatedAt =
                        DateTime.Now;
                }
                else
                {
                    device.DeactivatedAt =
                        null;
                }

                device.UpdatedAt =
                    DateTime.Now;

                context.SaveChanges();
            }
        }

        public int GetCountByLicenseId(
            int licenseId)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                return context.Devices
                    .Count(x =>
                        x.LicenseId == licenseId);
            }
        }

        public int GetActiveCountByLicenseId(
            int licenseId)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                return context.Devices
                    .Count(x =>
                        x.LicenseId == licenseId &&
                        x.Status == "Active");
            }
        }
    }
}