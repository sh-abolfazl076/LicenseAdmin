// System
using System;
using System.Linq;
using System.Collections.Generic;

// Internal
using Accounting.DataLayer.EntityModel;

namespace LicenseAdmin.DataLayer.Services
{
    /// <summary>
    /// دسترسی به جدول دستگاه‌ها (Devices).
    ///
    /// فقط خواندن و نوشتن ساده با EF؛ قانون‌ها (مثل سقف دستگاه) در سرویس‌ها هستند.
    /// هر دستگاه برای هر لایسنس یک ردیف دارد و فعال‌سازی دوباره همان ردیف را به‌روز می‌کند.
    /// زمان‌ها به وقت UTC ذخیره می‌شوند.
    ///
    /// متدها:
    ///   GetByLicenseId / GetById / GetByFingerprint -> خواندن دستگاه‌ها.
    ///   Add                    -> دستگاه جدید.
    ///   UpdateLastSeen / UpdateLastSync -> زمان آخرین اتصال و همگام‌سازی.
    ///   Reactivate             -> فعال‌سازی دوباره‌ی دستگاه توسط خود کلاینت.
    ///   UpdateStatus           -> فعال یا غیرفعال کردن دستگاه توسط مدیر
    ///                             (status: Active یا Deactivated ؛ زمان غیرفعال شدن هم ثبت می‌شود).
    ///   GetCountByLicenseId / GetActiveCountByLicenseId -> تعداد همه دستگاه‌ها و دستگاه‌های فعال.
    /// </summary>
    public class DeviceRepo
    {
        // دستگاه‌های یک لایسنس (جدیدترین اول)
        public List<Devices> GetByLicenseId(int licenseId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.Devices
                    .Where(x => x.LicenseId == licenseId)
                    .OrderByDescending(x => x.CreatedAt)
                    .ToList();
            }
        }// End Method


        // یک دستگاه با شناسه
        public Devices GetById(int deviceId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.Devices.FirstOrDefault(x => x.DeviceId == deviceId);
            }
        }// End Method


        // دستگاه یک لایسنس با شناسه سخت‌افزاری (اگر نبود null)
        public Devices GetByFingerprint(int licenseId, string deviceFingerprint)
        {
            if (string.IsNullOrWhiteSpace(deviceFingerprint))
                return null;

            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                string value = deviceFingerprint.Trim();

                return context.Devices.FirstOrDefault(x =>
                    x.LicenseId == licenseId && x.DeviceFingerprint == value);
            }
        }// End Method


        // دستگاه جدید اضافه می‌کند
        public void Add(Devices device)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                context.Devices.Add(device);
                context.SaveChanges();
            }
        }// End Method


        // زمان آخرین اتصال دستگاه
        public void UpdateLastSeen(int deviceId, DateTime lastSeenAt)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                Devices device = context.Devices.FirstOrDefault(x => x.DeviceId == deviceId);

                if (device == null)
                    return;

                device.LastSeenAt = lastSeenAt;
                device.UpdatedAt = DateTime.UtcNow;
                context.SaveChanges();
            }
        }// End Method


        // زمان آخرین همگام‌سازی دستگاه
        public void UpdateLastSync(int deviceId, DateTime lastSyncAt)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                Devices device = context.Devices.FirstOrDefault(x => x.DeviceId == deviceId);

                if (device == null)
                    return;

                device.LastSyncAt = lastSyncAt;
                device.UpdatedAt = DateTime.UtcNow;
                context.SaveChanges();
            }
        }// End Method


        // دستگاه قبلاً ثبت‌شده را دوباره فعال می‌کند (فعال‌سازی توسط کلاینت)
        public void Reactivate(int deviceId, DateTime activatedAt)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                Devices device = context.Devices.FirstOrDefault(x => x.DeviceId == deviceId);

                if (device == null)
                    return;

                device.Status = "Active";
                device.ActivatedAt = activatedAt;
                device.DeactivatedAt = null;
                device.LastSeenAt = activatedAt;
                device.UpdatedAt = DateTime.UtcNow;
                context.SaveChanges();
            }
        }// End Method


        // وضعیت دستگاه را عوض می‌کند: Deactivated زمان غیرفعال شدن را ثبت می‌کند، Active آن را پاک می‌کند
        public void UpdateStatus(int deviceId, string status)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                Devices device = context.Devices.FirstOrDefault(x => x.DeviceId == deviceId);

                if (device == null)
                    return;

                device.Status = status;

                if (status == "Active")
                {
                    device.ActivatedAt = DateTime.UtcNow;
                    device.DeactivatedAt = null;
                }
                else
                {
                    device.DeactivatedAt = DateTime.UtcNow;
                }

                device.UpdatedAt = DateTime.UtcNow;
                context.SaveChanges();
            }
        }// End Method


        // تعداد همه دستگاه‌های یک لایسنس
        public int GetCountByLicenseId(int licenseId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.Devices.Count(x => x.LicenseId == licenseId);
            }
        }// End Method


        // تعداد دستگاه‌های فعال یک لایسنس
        public int GetActiveCountByLicenseId(int licenseId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.Devices.Count(x => x.LicenseId == licenseId && x.Status == "Active");
            }
        }// End Method



        // آیا این دستگاه روی لایسنس دیگری هنوز فعال یا مسدود است؟
        public bool ExistsOnOtherLicense(int licenseId, string deviceFingerprint)
        {
            using (var db = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return db.Devices.Any(d =>
                    d.DeviceFingerprint == deviceFingerprint &&
                    d.LicenseId != licenseId &&
                    d.Status != Accounting.DataLayer.Context.AppConstant.DeviceDeactivated);
            }
        }// End Method

    }// A.End Class
}