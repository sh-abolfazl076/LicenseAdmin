// System
using System.Collections.Generic;
using System.Linq;
using Accounting.DataLayer.Services.Update;


// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.DataLayer.Services;

namespace Accounting.BusinessLayer.Services.Update
{
    /// <summary>
    /// منطق نسخه‌های نرم‌افزار. Save متن خطا برمی‌گرداند ؛ null یعنی انجام شد.
    /// </summary>
    public class AppUpdateService
    {
        private readonly AppUpdateRepo _repo = new AppUpdateRepo();

        public List<AppUpdateInfo> GetAll()
        {
            return _repo.GetAll<AppUpdateInfo>();
        }// End Method

        public string Save(AppUpdateInfo u)
        {
            // برای یک مسیر و یک گیرنده فقط یک نسخه‌ی فعال
            bool isDuplicate = u.IsActive && GetAll().Any(x => x.IsActive && x.UpdateId != u.UpdateId
                && x.FromVersion == u.FromVersion && x.Target == u.Target && x.PackageNumber == u.PackageNumber);

            if (isDuplicate)
                return "برای این نسخه‌ی قبلی و همین دریافت‌کننده یک بروزرسانی فعال وجود دارد.";

            _repo.Save(u.UpdateId, new object[] { u.FromVersion, u.ToVersion, u.Title, u.ReleaseDate, u.DownloadUrl, u.FileSizeMb,
                u.Sha256, u.Tags, u.Changes, u.Target, u.PackageNumber, u.IsMandatory, u.IsActive });
            return null;
        }// End Method

    }// A.End Class
}