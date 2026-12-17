// System
using System;
using System.Collections.Generic;

namespace Accounting.BusinessLayer.Models.Update
{
    /// <summary>
    /// اطلاعات یک نسخه‌ی جدید نرم‌افزار.
    /// </summary>
    public class AppUpdateInfo
    {
        public string FromVersion { get; set; }
        public string ToVersion { get; set; }
        public string Title { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string DownloadUrl { get; set; }
        public decimal? FileSizeMb { get; set; }
        public string Sha256 { get; set; }
        public List<string> Tags { get; set; }
        public string Changes { get; set; }

        // Everyone / Support / Customer
        public string Target { get; set; }
        public string PackageNumber { get; set; }

        public bool IsMandatory { get; set; }
        public bool IsActive { get; set; }
    }// A.End Class
}