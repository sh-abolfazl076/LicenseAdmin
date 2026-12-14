// System
using System;

namespace LicenseAdmin.BusinessLayer.Models
{
    /// <summary>
    /// اطلاعات یک پیام یا نظرسنجی برای نمایش در فرم‌ها (لیست و افزودن/ویرایش).
    ///
    /// فقط داده نگه می‌دارد و توسط AnnouncementService از روی جدول Announcements پر می‌شود.
    ///   AnnouncementType -> Message یا Survey (مقدار دیتابیس)؛ TypeText همان به فارسی.
    ///   SurveyOptions    -> گزینه‌های نظرسنجی با | از هم جدا شده‌اند (مثل دیتابیس).
    ///   CustomerId       -> خالی = برای همه مشتری‌ها؛ CustomerName نام آن یا «همه مشتری‌ها».
    ///   StatusText       -> فعال / غیرفعال / هنوز شروع نشده / تمام‌شده.
    ///   IsShowing        -> الان به مشتری نشان داده می‌شود (فعال و داخل بازه تاریخ).
    ///   AnswerCount      -> تعداد مشتری‌هایی که پیام را خوانده یا جواب داده‌اند.
    ///   DailyShowCount   -> چند بار در روز (با هر بار باز شدن برنامه) نشان داده شود (1 تا 10).
    ///   IsLocked         -> قفل برنامه: کاربر فقط دکمه «خروج از برنامه» را می‌بیند (همیشه نشان داده می‌شود).
    ///   ShowText         -> متن ستون «نمایش» در لیست.
    /// </summary>
    public class AnnouncementInfo
    {
        public int AnnouncementId { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public string AnnouncementType { get; set; }
        public string SurveyOptions { get; set; }
        public int? CustomerId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; }

        public string TypeText { get; set; }
        public string CustomerName { get; set; }
        public string StartDateText { get; set; }
        public string EndDateText { get; set; }
        public string StatusText { get; set; }
        public bool IsShowing { get; set; }
        public int AnswerCount { get; set; }
        public int DailyShowCount { get; set; }
        public bool IsLocked { get; set; }
        public string ShowText { get; set; }

    }// A.End Class
}