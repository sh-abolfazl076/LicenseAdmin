using System;
using System.Collections.Generic;
using System.Linq;
using LicenseAdmin.DataLayer.EntityModel;

namespace LicenseAdmin.DataLayer.Services
{
    public class LicenseSyncLogRepository
    {
        public void Add(
            LicenseSyncLogs syncLog)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                context.LicenseSyncLogs.Add(
                    syncLog);

                context.SaveChanges();
            }
        }

        public List<LicenseSyncLogs> GetByLicenseId(
            int licenseId)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                return context.LicenseSyncLogs
                    .Where(x =>
                        x.LicenseId == licenseId)
                    .OrderByDescending(x =>
                        x.CreatedAt)
                    .ToList();
            }
        }

        public List<LicenseSyncLogs> GetByDeviceId(
            int deviceId)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                return context.LicenseSyncLogs
                    .Where(x =>
                        x.DeviceId == deviceId)
                    .OrderByDescending(x =>
                        x.CreatedAt)
                    .ToList();
            }
        }

        public LicenseSyncLogs GetLastByDeviceId(
            int deviceId)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                return context.LicenseSyncLogs
                    .Where(x =>
                        x.DeviceId == deviceId)
                    .OrderByDescending(x =>
                        x.CreatedAt)
                    .FirstOrDefault();
            }
        }
    }
}