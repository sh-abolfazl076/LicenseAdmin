// System
using System;

namespace LicenseAdmin.BusinessLayer.Utilities
{
    /// <summary>
    /// Generates unique license keys.
    /// </summary>
    public static class LicenseKeyGenerator
    {
        /// <summary>
        /// Generates a new license key.
        /// </summary>
        public static string Generate()
        {
            return Guid.NewGuid()
                .ToString("N")
                .ToUpperInvariant();
        }
    }
}