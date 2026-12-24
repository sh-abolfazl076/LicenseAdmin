using System;
using System.Collections.Generic;
using System.Linq;
using Accounting.DataLayer.EntityModel;


namespace LicenseAdmin.DataLayer.Services
{
    public class ActivationHistoryRepo
    {
        public void Add(
            ActivationHistory history)
        {
            using (LicenseServerDbEntities context =
                LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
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
                LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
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
                LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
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