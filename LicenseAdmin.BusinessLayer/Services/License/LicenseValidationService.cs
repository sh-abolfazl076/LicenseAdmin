using System;
using System.Collections.Generic;
using System.Linq;
using Accounting.DataLayer.Context;
using Accounting.DataLayer.EntityModel;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.DataLayer.Services;

namespace LicenseAdmin.BusinessLayer.Services
{
    /// <summary>
    /// Validates an existing license and device.
    /// </summary>
    public class LicenseValidationService
    {
        private readonly LicenseRepo _licenseRepository;

        private readonly DeviceRepo _deviceRepository;

        private readonly FeatureRepo _featureRepository;

        private readonly RemoteSettingRepo _settingRepository;

        private readonly AnnouncementRepo _announcementRepository;

        public LicenseValidationService()
        {
            _featureRepository =
                new FeatureRepo();

            _settingRepository =
                new RemoteSettingRepo();

            _announcementRepository =
                new AnnouncementRepo();

            _licenseRepository =
                new LicenseRepo();

            _deviceRepository =
                new DeviceRepo();
        }

        /// <summary>
        /// Validates the license and device.
        /// </summary>
        public LicenseValidationResult Validate(
            string licenseKey,
            string deviceFingerprint,
            string machineName,
            string applicationVersion,
            string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(
                licenseKey))
            {
                return LicenseValidationResult.CreateFailure(
                    "کلید لایسنس الزامی است.");
            }

            if (string.IsNullOrWhiteSpace(
                deviceFingerprint))
            {
                return LicenseValidationResult.CreateFailure(
                    "شناسه دستگاه الزامی است.");
            }

            string normalizedLicenseKey =
                licenseKey.Trim();

            string normalizedFingerprint =
                deviceFingerprint.Trim();

            Licenses license =
                _licenseRepository.GetByLicenseKey(
                    normalizedLicenseKey);

            if (license == null)
            {
                return LicenseValidationResult.CreateFailure(
                    "لایسنس مورد نظر پیدا نشد.");
            }

            // Same rule as activation: status, customer and dates.
            string problem =
                LicenseService.CheckUsable(
                    license);

            if (problem != null)
            {
                return LicenseValidationResult.CreateFailure(
                    problem);
            }

            DateTime now =
                DateTime.UtcNow;

            Devices device =
                _deviceRepository.GetByFingerprint(
                    license.LicenseId,
                    normalizedFingerprint);

            if (device == null)
            {
                return LicenseValidationResult.CreateFailure(
                    "این دستگاه برای لایسنس ثبت نشده است.");
            }

            if (!string.Equals(
                device.Status,
                AppConstant.DeviceActive,
                StringComparison.OrdinalIgnoreCase))
            {
                return LicenseValidationResult.CreateFailure(
                    "این دستگاه غیرفعال شده است.");
            }

            // Update the last successful validation time.
            _deviceRepository.UpdateLastSeen(
                device.DeviceId,
                now);

            LicenseValidationResult result =
                LicenseValidationResult.CreateSuccess(
                    "لایسنس معتبر است.",
                    GetCustomerName(license),
                    license.LicenseKey,
                    license.ExpirationDate);

            // Customer code and package number (shown in the client).
            result.CustomerCode =
                license.Customers?.CustomerCode;
            result.PackageNumber =
                license.Customers?.PackageNumber?.ToString();

            // Support card (None / Active / Expired).
            result.SupportPlanName =
                license.SupportPlanName;

            result.SupportStartDate =
                license.SupportStartDate?
                    .ToString("yyyy-MM-dd");

            result.SupportEndDate =
                license.SupportEndDate?
                    .ToString("yyyy-MM-dd");

            result.SupportStatus =
                !license.SupportEndDate.HasValue
                    ? "None"
                    : license.SupportEndDate.Value.Date >= DateTime.Today
                        ? "Active"
                        : "Expired";

            // Active add-ons of this license.
            result.FeatureCodes =
                _featureRepository.GetActiveCodes(
                    license.LicenseId,
                    DateTime.Today);

            // Public settings first, then the settings of this license override them.
            result.Settings =
                new Dictionary<string, string>();

            List<RemoteSettings> settings =
                _settingRepository.GetForLicense(
                    license.LicenseId);

            foreach (RemoteSettings setting in settings.Where(x => x.LicenseId == null))
                result.Settings[setting.SettingKey] = setting.SettingValue ?? string.Empty;

            foreach (RemoteSettings setting in settings.Where(x => x.LicenseId != null))
                result.Settings[setting.SettingKey] = setting.SettingValue ?? string.Empty;

            // Active announcements of this license (a message comes again every day; an answered survey does not).
            result.Announcements =
                _announcementRepository
                    .GetForLicense(
                        license.LicenseId,
                        license.CustomerId,
                        DateTime.Today)
                    .Select(x => new ClientAnnouncement
                    {
                        AnnouncementId = x.AnnouncementId,
                        Title = x.Title,
                        Body = x.Body,
                        AnnouncementType = x.AnnouncementType,
                        SurveyOptions = string.IsNullOrEmpty(x.SurveyOptions)
                            ? new List<string>()
                            : x.SurveyOptions.Split('|').ToList(),
                        DailyShowCount = x.DailyShowCount,
                        IsLocked = x.IsLocked
                    })
                    .ToList();

            result.ServerTime =
                DateTime.UtcNow.ToString(
                    "yyyy-MM-ddTHH:mm:ssZ");

            return result;
        }

        /// <summary>
        /// Returns the customer display name.
        /// </summary>
        private string GetCustomerName(
            Licenses license)
        {
            if (license == null ||
                license.Customers == null)
            {
                return null;
            }

            string firstName =
                NormalizeValue(
                    license.Customers.FirstName);

            string lastName =
                NormalizeValue(
                    license.Customers.LastName);

            string fullName =
                string.Join(
                    " ",
                    new[]
                    {
                        firstName,
                        lastName
                    });

            if (!string.IsNullOrWhiteSpace(
                fullName))
            {
                return fullName;
            }

            string companyName =
                NormalizeValue(
                    license.Customers.CompanyName);

            if (!string.IsNullOrWhiteSpace(
                companyName))
            {
                return companyName;
            }

            return NormalizeValue(
                license.Customers.Name);
        }

        /// <summary>
        /// Returns a trimmed value or null.
        /// </summary>
        private string NormalizeValue(
            string value)
        {
            if (string.IsNullOrWhiteSpace(
                value))
            {
                return null;
            }

            return value.Trim();
        }
    }
}