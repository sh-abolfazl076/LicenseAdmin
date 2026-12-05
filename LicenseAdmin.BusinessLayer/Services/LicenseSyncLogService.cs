using System.Collections.Generic;
using System.Linq;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.DataLayer.EntityModel;
using LicenseAdmin.DataLayer.Services;

namespace LicenseAdmin.BusinessLayer.Services
{
    public class LicenseSyncLogService
    {
        private readonly LicenseSyncLogRepository
            _licenseSyncLogRepository;

        public LicenseSyncLogService()
        {
            _licenseSyncLogRepository =
                new LicenseSyncLogRepository();
        }

        public List<LicenseSyncLogInfo> GetByLicenseId(
            int licenseId)
        {
            List<LicenseSyncLogs> logs =
                _licenseSyncLogRepository
                    .GetByLicenseId(
                        licenseId);

            return logs
                .Select(MapToInfo)
                .ToList();
        }

        public List<LicenseSyncLogInfo> GetByDeviceId(
            int deviceId)
        {
            List<LicenseSyncLogs> logs =
                _licenseSyncLogRepository
                    .GetByDeviceId(
                        deviceId);

            return logs
                .Select(MapToInfo)
                .ToList();
        }

        private LicenseSyncLogInfo MapToInfo(
            LicenseSyncLogs log)
        {
            return new LicenseSyncLogInfo
            {
                SyncLogId =
                    log.SyncLogId,

                LicenseId =
                    log.LicenseId,

                DeviceId =
                    log.DeviceId,

                SyncType =
                    log.SyncType,

                ClientVersion =
                    log.ClientVersion,

                Succeeded =
                    log.Succeeded,

                CreatedAt =
                    log.CreatedAt
            };
        }
    }
}