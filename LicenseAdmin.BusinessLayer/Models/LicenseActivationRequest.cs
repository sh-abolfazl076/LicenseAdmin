using System;

namespace LicenseAdmin.BusinessLayer.Models
{
    /// <summary>
    /// Data received from the accounting application.
    /// </summary>
    public class LicenseActivationRequest
    {
        public string LicenseKey { get; set; }

        public string DeviceFingerprint { get; set; }

        public string MachineName { get; set; }

        public string UserName { get; set; }

        public string OperatingSystem { get; set; }

        public string ApplicationVersion { get; set; }
    }
}