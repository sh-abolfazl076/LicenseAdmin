namespace LicenseAdmin.BusinessLayer.Models
{
    /// <summary>
    /// Response returned to the accounting application.
    /// </summary>
    public class LicenseActivationResponse
    {
        public bool IsSuccess { get; set; }

        public bool IsLicenseActive { get; set; }

        public string Message { get; set; }

        public string CustomerName { get; set; }

        public string LicenseKey { get; set; }

        public string ExpirationDate { get; set; }
    }
}