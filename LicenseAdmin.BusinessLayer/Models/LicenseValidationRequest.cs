namespace LicenseAdmin.BusinessLayer.Models
{
    /// <summary>
    /// Request used to validate an existing license.
    /// </summary>
    public class LicenseValidationRequest
    {
        public string LicenseKey { get; set; }

        public string DeviceFingerprint { get; set; }

        public string MachineName { get; set; }

        public string ApplicationVersion { get; set; }
    }
}