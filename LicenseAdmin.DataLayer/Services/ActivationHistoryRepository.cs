using System;
using System.Collections.Generic;
using System.Linq;
using LicenseAdmin.DataLayer.EntityModel;

namespace LicenseAdmin.DataLayer.Services
{
    public class ActivationHistoryRepository
    {
        public void Add(
            ActivationHistory history)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                context.ActivationHistory.Add(
                    history);

                context.SaveChanges();
            }
        }

        public List<ActivationHistory> GetByLicenseId(
            int licenseId)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                return context.ActivationHistory
                    .Where(x =>
                        x.LicenseId == licenseId)
                    .OrderByDescending(x => x.CreatedAt)
                    .ToList();
            }
        }

        public List<ActivationHistory> GetByDeviceId(
            int deviceId)
        {
            using (LicenseServerDbEntities context =
                new LicenseServerDbEntities())
            {
                return context.ActivationHistory
                    .Where(x =>
                        x.DeviceId == deviceId)
                    .OrderByDescending(x => x.CreatedAt)
                    .ToList();
            }
        }
    }
}