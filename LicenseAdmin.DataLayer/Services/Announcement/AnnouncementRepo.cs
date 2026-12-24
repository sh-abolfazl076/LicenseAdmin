// System
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

// Internal
using Accounting.DataLayer.EntityModel;

namespace LicenseAdmin.DataLayer.Services
{
    /// <summary>
    /// دسترسی به جدول پیام‌ها و نظرسنجی‌ها (Announcements) و جواب‌هایشان (AnnouncementAnswers).
    ///
    /// فقط خواندن و نوشتن ساده با EF؛ قانون‌ها در AnnouncementService هستند.
    /// CustomerId خالی = پیام برای همه مشتری‌ها. زمان‌های ثبت به وقت UTC ذخیره می‌شوند.
    ///
    /// متدها:
    ///   Search       -> لیست پیام‌ها همراه با مشتری و جواب‌ها (در عنوان و متن؛ متن خالی = همه).
    ///   GetById      -> یک پیام همراه با جواب‌هایش.
    ///   Add / Update -> افزودن و ویرایش.
    ///   UpdateStatus -> فعال یا غیرفعال کردن.
    ///   Delete       -> حذف پیام همراه با جواب‌هایش.
    ///   GetForLicense -> پیام‌های فعال و داخل بازه برای این لایسنس (برای API): پیام ساده هر روز تا تاریخ پایان
    ///                    دوباره می‌آید؛ نظرسنجی‌ای که این لایسنس جواب داده دیگر نمی‌آید.
    ///   SaveAnswer   -> ثبت «دیده شد» یا جواب یک لایسنس (برای هر پیام و لایسنس یک ردیف).
    /// </summary>
    public class AnnouncementRepo
    {
        // لیست پیام‌ها (جدیدترین اول)
        public List<Announcements> Search(string searchText)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                IQueryable<Announcements> query = context.Announcements
                    .Include(x => x.Customers)
                    .Include(x => x.AnnouncementAnswers);

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    string text = searchText.Trim();
                    query = query.Where(x => x.Title.Contains(text) || x.Body.Contains(text));
                }

                return query.OrderByDescending(x => x.CreatedAt).ToList();
            }
        }// End Method


        // یک پیام همراه با جواب‌ها (اگر نبود null)
        public Announcements GetById(int announcementId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.Announcements
                    .Include(x => x.Customers)
                    .Include(x => x.AnnouncementAnswers)
                    .FirstOrDefault(x => x.AnnouncementId == announcementId);
            }
        }// End Method


        // پیام جدید
        public void Add(Announcements announcement)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                context.Announcements.Add(announcement);
                context.SaveChanges();
            }
        }// End Method


        // پیام را ویرایش می‌کند (فقط فیلدهای قابل ویرایش)
        public void Update(Announcements announcement)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                Announcements old = context.Announcements.FirstOrDefault(x => x.AnnouncementId == announcement.AnnouncementId);

                if (old == null)
                    return;

                old.Title = announcement.Title;
                old.Body = announcement.Body;
                old.AnnouncementType = announcement.AnnouncementType;
                old.SurveyOptions = announcement.SurveyOptions;
                old.CustomerId = announcement.CustomerId;
                old.StartDate = announcement.StartDate;
                old.EndDate = announcement.EndDate;
                old.IsActive = announcement.IsActive;
                old.DailyShowCount = announcement.DailyShowCount;
                old.IsLocked = announcement.IsLocked;
                old.UpdatedAt = DateTime.UtcNow;

                context.SaveChanges();
            }
        }// End Method


        // فعال یا غیرفعال کردن پیام
        public void UpdateStatus(int announcementId, bool isActive)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                Announcements old = context.Announcements.FirstOrDefault(x => x.AnnouncementId == announcementId);

                if (old == null)
                    return;

                old.IsActive = isActive;
                old.UpdatedAt = DateTime.UtcNow;

                context.SaveChanges();
            }
        }// End Method



        // پیام را همراه با همه‌ی جواب‌هایش (AnnouncementAnswers) حذف می‌کند.
        // برای اطمینان از نبودن جواب یتیم، اول جواب‌ها پاک می‌شوند؛ حذف جواب‌ها و پیام در یک SaveChanges (یک تراکنش) است.
        // اگر پیام پیدا نشود false برمی‌گرداند.
        public bool Delete(int announcementId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                Announcements old = context.Announcements.FirstOrDefault(x => x.AnnouncementId == announcementId);

                if (old == null)
                    return false;

                List<AnnouncementAnswers> answers = context.AnnouncementAnswers
                    .Where(x => x.AnnouncementId == announcementId)
                    .ToList();

                if (answers.Count > 0)
                    context.AnnouncementAnswers.RemoveRange(answers);

                context.Announcements.Remove(old);
                context.SaveChanges();

                return true;
            }
        }// End Method



        // پیام‌های فعال که امروز در بازه‌شان است، برای همه یا این مشتری.
        // پیام ساده هر روز دوباره می‌آید (دیده‌شدن جلویش را نمی‌گیرد)؛
        // نظرسنجی‌ای که این لایسنس جواب داده دیگر برگردانده نمی‌شود.
        public List<Announcements> GetForLicense(int licenseId, int customerId, DateTime today)
        {
            DateTime dayStart = today.Date;
            DateTime nextDay = dayStart.AddDays(1);

            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.Announcements
                    .Where(x => x.IsActive
                        && x.StartDate < nextDay
                        && (x.EndDate == null || x.EndDate >= dayStart)
                        && (x.CustomerId == null || x.CustomerId == customerId)
                        && !x.AnnouncementAnswers.Any(a => a.LicenseId == licenseId
                                                           && a.Answer != null && a.Answer != ""))
                    .OrderByDescending(x => x.IsLocked)
                    .ThenBy(x => x.StartDate)
                    .ToList();
            }
        }// End Method

        // «دیده شد» یا جواب را ثبت می‌کند؛ اگر قبلاً ثبت شده بود همان ردیف به‌روز می‌شود
        public void SaveAnswer(int announcementId, int licenseId, string answer)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                AnnouncementAnswers old = context.AnnouncementAnswers
                    .FirstOrDefault(x => x.AnnouncementId == announcementId && x.LicenseId == licenseId);

                if (old == null)
                {
                    context.AnnouncementAnswers.Add(new AnnouncementAnswers
                    {
                        AnnouncementId = announcementId,
                        LicenseId = licenseId,
                        Answer = answer,
                        ReadAt = DateTime.UtcNow
                    });
                }
                else
                {
                    old.Answer = answer;
                    old.ReadAt = DateTime.UtcNow;
                }

                context.SaveChanges();
            }
        }// End Method

    }// A.End Class
}