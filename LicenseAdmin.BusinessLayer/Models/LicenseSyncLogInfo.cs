using System;

namespace LicenseAdmin.BusinessLayer.Models
{
    public class LicenseSyncLogInfo
    {
        public long SyncLogId { get; set; }

        public int LicenseId { get; set; }

        public int? DeviceId { get; set; }

        public string SyncType { get; set; }

        public string ClientVersion { get; set; }

        public bool Succeeded { get; set; }

        public DateTime CreatedAt { get; set; }

        public string Result
        {
            get
            {
                return Succeeded
                    ? "Success"
                    : "Failed";
            }
        }
    }
}