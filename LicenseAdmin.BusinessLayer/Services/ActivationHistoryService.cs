using System.Collections.Generic;
using System.Linq;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.DataLayer.EntityModel;
using LicenseAdmin.DataLayer.Services;

namespace LicenseAdmin.BusinessLayer.Services
{
    public class ActivationHistoryService
    {
        private readonly ActivationHistoryRepository
            _activationHistoryRepository;

        public ActivationHistoryService()
        {
            _activationHistoryRepository =
                new ActivationHistoryRepository();
        }

        public List<ActivationHistoryInfo> GetByLicenseId(
            int licenseId)
        {
            List<ActivationHistory> history =
                _activationHistoryRepository
                    .GetByLicenseId(licenseId);

            return history
                .Select(MapToInfo)
                .ToList();
        }

        public List<ActivationHistoryInfo> GetByDeviceId(
            int deviceId)
        {
            List<ActivationHistory> history =
                _activationHistoryRepository
                    .GetByDeviceId(deviceId);

            return history
                .Select(MapToInfo)
                .ToList();
        }

        private ActivationHistoryInfo MapToInfo(
            ActivationHistory history)
        {
            return new ActivationHistoryInfo
            {
                HistoryId =
                    history.HistoryId,

                LicenseId =
                    history.LicenseId,

                DeviceId =
                    history.DeviceId,

                Action =
                    history.Action,

                Reason =
                    history.Reason,

                PerformedBy =
                    history.PerformedBy,

                IpAddress =
                    history.IpAddress,

                CreatedAt =
                    history.CreatedAt
            };
        }
    }
}