// System
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

// Internal
using Accounting.DataLayer.Context;
using Accounting.DataLayer.EntityModel;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Utilities;
using LicenseAdmin.DataLayer.Services;

namespace LicenseAdmin.BusinessLayer.Services
{
    /// <summary>
    /// منطق پیام‌ها و نظرسنجی‌ها؛ بین فرم‌ها (AnnouncementList و AddOrEditAnnouncement) و دیتابیس.
    ///
    /// Save مثل CustomerService.Save یک متن برمی‌گرداند:
    /// null یعنی ذخیره شد، در غیر این صورت دلیل ذخیره نشدن.
    /// قانون‌ها:
    ///   - عنوان لازم است؛ تاریخ شروع لازم است و پایان (اختیاری) قبل از شروع نباشد.
    ///   - نظرسنجی دست‌کم دو گزینه لازم دارد (هر گزینه در یک خط؛ نویسه | مجاز نیست).
    ///   - اگر کسی به پیام جواب داده باشد، نوع و گزینه‌های نظرسنجی دیگر عوض نمی‌شوند.
    ///   - مشتری خالی = پیام برای همه مشتری‌ها؛ اگر پر باشد باید فعال باشد.
    ///   - تعداد نمایش در روز بین 1 و 10 است. «قفل برنامه» فقط برای پیام ساده است (نظرسنجی قفل نمی‌شود).
    ///
    /// متدها:
    ///   Search        -> لیست پیام‌ها (متن خالی = همه).
    ///   Save          -> افزودن (AnnouncementId = 0) یا ویرایش؛ null = موفق.
    ///   UpdateStatus  -> فعال یا غیرفعال کردن.
    ///   Delete        -> حذف پیام همراه با جواب‌هایش؛ null = موفق.
    ///   GetResultsText -> خلاصه نتیجه (تعداد خوانده‌شده یا شمارش هر گزینه) به‌صورت متن.
    ///   SaveAnswer    -> (برای API) ثبت «دیده شد» یا جواب نظرسنجی از طرف کلاینت؛ null = موفق.
    /// </summary>
    public class AnnouncementService
    {
        private readonly AnnouncementRepo _announcementRepository = new AnnouncementRepo();
        private readonly CustomerRepo _customerRepository = new CustomerRepo();
        private readonly LicenseRepo _licenseRepository = new LicenseRepo();
        private readonly DeviceRepo _deviceRepository = new DeviceRepo();

        // لیست پیام‌ها؛ متن جستجو خالی باشد همه را می‌دهد
        public List<AnnouncementInfo> Search(string searchText)
        {
            return _announcementRepository.Search(searchText).Select(MapToInfo).ToList();
        }// End Method


        // افزودن یا ویرایش؛ null = ذخیره شد ، وگرنه دلیل ذخیره نشدن
        public string Save(AnnouncementInfo info)
        {
            string title = (info.Title ?? string.Empty).Trim();
            string body = (info.Body ?? string.Empty).Trim();
            bool isSurvey = info.AnnouncementType == AppConstant.AnnouncementSurvey;

            if (title.Length == 0)
                return "عنوان پیام را بنویسید.";

            if (info.EndDate.HasValue && info.EndDate.Value.Date < info.StartDate.Date)
                return "تاریخ پایان نباید قبل از تاریخ شروع باشد.";

            // گزینه‌ها: هر خط یک گزینه ، خط خالی نادیده گرفته می‌شود
            string options = null;

            if (isSurvey)
            {
                if ((info.SurveyOptions ?? string.Empty).Contains("|"))
                    return "در گزینه‌ها نویسه | نباید باشد.";

                string[] lines = (info.SurveyOptions ?? string.Empty)
                    .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .Where(x => x.Length > 0)
                    .ToArray();

                if (lines.Length < 2)
                    return "نظرسنجی دست‌کم دو گزینه لازم دارد (هر گزینه در یک خط).";

                options = string.Join("|", lines);
            }

            // تعداد نمایش در روز؛ پیام قفل‌شده همیشه نشان داده می‌شود پس عددش 1 می‌ماند
            int dailyShowCount = info.DailyShowCount;
            if (dailyShowCount < 1 || dailyShowCount > AppConstant.AnnouncementMaxDailyShowCount)
                return "تعداد نمایش در روز باید بین 1 و " + AppConstant.AnnouncementMaxDailyShowCount + " باشد.";
            if (info.IsLocked && isSurvey)
                return "نظرسنجی را نمی‌شود قفل کرد؛ قفل برنامه فقط برای پیام ساده است.";
            if (info.IsLocked)
                dailyShowCount = AppConstant.AnnouncementDefaultDailyShowCount;

            if (info.CustomerId.HasValue)
            {
                Customers customer = _customerRepository.GetById(info.CustomerId.Value);

                if (customer == null || !customer.IsActive)
                    return "مشتری انتخاب‌شده پیدا نشد یا غیرفعال است.";
            }

            Announcements announcement = new Announcements
            {
                AnnouncementId = info.AnnouncementId,
                Title = title,
                Body = body,
                AnnouncementType = isSurvey ? AppConstant.AnnouncementSurvey : AppConstant.AnnouncementMessage,
                SurveyOptions = options,
                CustomerId = info.CustomerId,
                StartDate = info.StartDate.Date,
                EndDate = info.EndDate.HasValue ? info.EndDate.Value.Date : (DateTime?)null,
                IsActive = info.IsActive,
                DailyShowCount = dailyShowCount,
                IsLocked = info.IsLocked
            };

            if (info.AnnouncementId > 0)
            {
                Announcements old = _announcementRepository.GetById(info.AnnouncementId);

                if (old == null)
                    return "این پیام پیدا نشد.";

                // بعد از اولین جواب، نوع و گزینه‌ها ثابت می‌مانند تا نتیجه‌ها خراب نشوند
                bool hasAnswers = old.AnnouncementAnswers.Any(x => !string.IsNullOrEmpty(x.Answer));

                if (hasAnswers && (old.AnnouncementType != announcement.AnnouncementType || old.SurveyOptions != announcement.SurveyOptions))
                    return "این نظرسنجی جواب دارد؛ نوع و گزینه‌هایش قابل تغییر نیست. می‌توانید آن را غیرفعال و یک نظرسنجی جدید بسازید.";

                _announcementRepository.Update(announcement);
                return null;
            }

            announcement.CreatedAt = DateTime.UtcNow;
            _announcementRepository.Add(announcement);
            return null;
        }// End Method


        // فعال یا غیرفعال کردن پیام
        public void UpdateStatus(int announcementId, bool isActive)
        {
            _announcementRepository.UpdateStatus(announcementId, isActive);
        }// End Method


        // حذف پیام همراه با جواب‌هایش؛ null = حذف شد ، وگرنه دلیل حذف نشدن
        public string Delete(int announcementId)
        {
            if (announcementId < 1)
                return "پیامی برای حذف انتخاب نشده است.";

            if (!_announcementRepository.Delete(announcementId))
                return "این پیام پیدا نشد (شاید قبلاً حذف شده است).";

            return null;
        }// End Method


        // خلاصه نتیجه: پیام = تعداد خوانده‌شده ، نظرسنجی = شمارش جواب هر گزینه
        public string GetResultsText(int announcementId)
        {
            Announcements announcement = _announcementRepository.GetById(announcementId);

            if (announcement == null)
                return "این پیام پیدا نشد.";

            StringBuilder text = new StringBuilder();
            text.AppendLine("تعداد مشتری‌هایی که دیده‌اند: " + announcement.AnnouncementAnswers.Count);

            if (announcement.AnnouncementType == AppConstant.AnnouncementSurvey)
            {
                text.AppendLine();

                foreach (string option in (announcement.SurveyOptions ?? string.Empty).Split('|'))
                    text.AppendLine(option + " : " + announcement.AnnouncementAnswers.Count(x => x.Answer == option));
            }

            return text.ToString();
        }// End Method


        // ثبت «دیده شد» یا جواب از طرف کلاینت؛ لایسنس باید قابل استفاده و دستگاه فعال باشد
        // و پیام برای همین مشتری (یا همه) باشد. برای نظرسنجی جواب باید یکی از گزینه‌ها باشد.
        public string SaveAnswer(string licenseKey, string deviceFingerprint, int announcementId, string answer)
        {
            if (string.IsNullOrWhiteSpace(licenseKey) || string.IsNullOrWhiteSpace(deviceFingerprint))
                return "کلید لایسنس و شناسه دستگاه الزامی است.";

            Licenses license = _licenseRepository.GetByLicenseKey(licenseKey.Trim());

            string problem = LicenseService.CheckUsable(license);

            if (problem != null)
                return problem;

            Devices device = _deviceRepository.GetByFingerprint(license.LicenseId, deviceFingerprint.Trim());

            if (device == null || device.Status != AppConstant.DeviceActive)
                return "این دستگاه برای لایسنس فعال نیست.";

            Announcements announcement = _announcementRepository.GetById(announcementId);

            if (announcement == null || !announcement.IsActive)
                return "این پیام پیدا نشد.";

            if (announcement.CustomerId.HasValue && announcement.CustomerId.Value != license.CustomerId)
                return "این پیام برای این مشتری نیست.";

            string value = null;

            if (announcement.AnnouncementType == AppConstant.AnnouncementSurvey)
            {
                value = (answer ?? string.Empty).Trim();

                if (!(announcement.SurveyOptions ?? string.Empty).Split('|').Contains(value))
                    return "جواب باید یکی از گزینه‌های نظرسنجی باشد.";
            }

            _announcementRepository.SaveAnswer(announcementId, license.LicenseId, value);
            return null;
        }// End Method


        // موجودیت را به اطلاعات نمایشی تبدیل می‌کند (متن‌های فارسی و وضعیت)
        private static AnnouncementInfo MapToInfo(Announcements x)
        {
            DateTime today = DateTime.Today;
            bool started = x.StartDate.Date <= today;
            bool ended = x.EndDate.HasValue && x.EndDate.Value.Date < today;

            string status = !x.IsActive ? "غیرفعال"
                          : ended ? "تمام‌شده"
                          : !started ? "هنوز شروع نشده"
                          : "فعال";

            return new AnnouncementInfo
            {
                AnnouncementId = x.AnnouncementId,
                Title = x.Title,
                Body = x.Body,
                AnnouncementType = x.AnnouncementType,
                SurveyOptions = x.SurveyOptions,
                CustomerId = x.CustomerId,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                IsActive = x.IsActive,
                TypeText = x.AnnouncementType == AppConstant.AnnouncementSurvey ? "نظرسنجی" : "پیام",
                CustomerName = x.Customers == null ? "همه مشتری‌ها" : x.Customers.Name,
                StartDateText = PersianHelper.ToPersian(x.StartDate),
                EndDateText = x.EndDate.HasValue ? PersianHelper.ToPersian(x.EndDate) : "بدون پایان",
                StatusText = status,
                IsShowing = status == "فعال",
                AnswerCount = x.AnnouncementAnswers == null ? 0 : x.AnnouncementAnswers.Count,
                DailyShowCount = x.DailyShowCount,
                IsLocked = x.IsLocked,
                ShowText = x.IsLocked ? "قفل برنامه" : x.DailyShowCount + " بار در روز"
            };
        }// End Method

    }// A.End Class
}