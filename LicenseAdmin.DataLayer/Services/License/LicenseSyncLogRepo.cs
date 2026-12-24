using Accounting.DataLayer.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LicenseAdmin.DataLayer.Services
{
    public class LicenseSyncLogRepo
    {
        public void Add(
            LicenseSyncLogs syncLog)
        {
            using (LicenseServerDbEntities context =
                LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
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
                LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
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
                LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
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
                LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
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