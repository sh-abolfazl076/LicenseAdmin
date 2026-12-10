// System
using Accounting.DataLayer.Context;
// Internal
using Accounting.DataLayer.EntityModel;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Utilities;
using LicenseAdmin.DataLayer.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LicenseAdmin.BusinessLayer.Services
{
    /// <summary>
    /// منطق دستگاه‌های یک لایسنس؛ برای پنجره DeviceList.
    ///
    /// SetActive مثل Save در CustomerService یک متن برمی‌گرداند: null یعنی انجام شد،
    /// در غیر این صورت دلیل انجام نشدن. قانون‌ها:
    ///   - غیرفعال کردن دستگاه همیشه ممکن است (جا برای دستگاه جدید باز می‌شود).
    ///   - فعال کردن دستگاه فقط وقتی ممکن است که لایسنس قفل نباشد و سقف دستگاه‌های
    ///     فعال پر نشده باشد (لایسنس «نامحدود» سقف ندارد).
    /// هر تغییر وضعیت با نام کاربر پنل در ActivationHistory ثبت می‌شود.
    ///
    /// متدها:
    ///   GetByLicenseId -> دستگاه‌های یک لایسنس.
    ///   SetActive      -> فعال یا غیرفعال کردن دستگاه؛ null = موفق.
    /// </summary>
    public class DeviceService
    {
        private readonly DeviceRepository _deviceRepository = new DeviceRepository();
        private readonly LicenseRepository _licenseRepository = new LicenseRepository();
        private readonly ActivationHistoryRepository _historyRepository = new ActivationHistoryRepository();

        // دستگاه‌های یک لایسنس (جدیدترین اول)
        public List<DeviceInfo> GetByLicenseId(int licenseId)
        {
            return _deviceRepository.GetByLicenseId(licenseId).Select(MapToInfo).ToList();
        }// End Method


        // دستگاه را فعال یا غیرفعال می‌کند؛ null یعنی موفق ، وگرنه متن خطا
        public string SetActive(int deviceId, bool isActive)
        {
            Devices device = _deviceRepository.GetById(deviceId);

            if (device == null)
                return "دستگاه پیدا نشد.";

            if (isActive)
            {
                Licenses license = _licenseRepository.GetById(device.LicenseId);

                if (license == null || !license.IsActive)
                    return "این لایسنس قفل است؛ اول لایسنس را فعال کنید.";

                if (!license.IsUnlimitedDevices &&
                    _deviceRepository.GetActiveCountByLicenseId(device.LicenseId) >= license.MaxDevices.GetValueOrDefault())
                    return "سقف دستگاه‌های مجاز پر است؛ اول یک دستگاه دیگر را غیرفعال کنید.";
            }

            _deviceRepository.UpdateStatus(deviceId, isActive ? AppConstant.DeviceActive : AppConstant.DeviceDeactivated);

            _historyRepository.Add(new ActivationHistory
            {
                LicenseId = device.LicenseId,
                DeviceId = deviceId,
                Action = isActive ? AppConstant.HistoryActivated : AppConstant.HistoryDeactivated,
                PerformedBy = AuthenticationService.CurrentUsername,
                CreatedAt = DateTime.UtcNow
            });

            return null;
        }// End Method


        // یک ردیف دیتابیس را به DeviceInfo تبدیل می‌کند
        private DeviceInfo MapToInfo(Devices device)
        {
            return new DeviceInfo
            {
                DeviceId = device.DeviceId,
                LicenseId = device.LicenseId,
                DeviceFingerprint = device.DeviceFingerprint,
                ComputerName = device.ComputerName,
                OperatingSystem = device.OperatingSystem,
                ClientVersion = device.ClientVersion,
                Status = device.Status,
                ActivatedAt = device.ActivatedAt,
                DeactivatedAt = device.DeactivatedAt,
                LastSeenAt = device.LastSeenAt,
                LastSyncAt = device.LastSyncAt,
                CreatedAt = device.CreatedAt,
                UpdatedAt = device.UpdatedAt
            };
        }// End Method

    }// A.End Class
}