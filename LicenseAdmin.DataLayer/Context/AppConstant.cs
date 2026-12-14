namespace Accounting.DataLayer.Context
{
    /// <summary>
    /// ثابت‌های مشترک برنامه LicenseAdmin (به‌جای نوشتن متن‌های ثابت در بین کدها).
    /// این کلاس در DataLayer (پوشه Context) است تا هر سه لایه بتوانند از آن استفاده کنند.
    ///
    /// مقدارهای وضعیت باید دقیقاً همان‌هایی باشند که CHECK دیتابیس اجازه می‌دهد؛
    /// هر ثابت جدید همین‌جا و داخل یک #region اضافه شود.
    /// </summary>
    public static class AppConstant
    {
        #region License Status

        // وضعیت لایسنس در ستون Licenses.Status (دیتابیس: Active, Suspended, Expired, Revoked, Pending)
        public const string LicenseActive = "Active";
        public const string LicenseSuspended = "Suspended";

        #endregion


        #region Device Status

        // وضعیت دستگاه در ستون Devices.Status (دیتابیس: Active, Deactivated, Blocked)
        public const string DeviceActive = "Active";
        public const string DeviceDeactivated = "Deactivated";
        public const string DeviceBlocked = "Blocked";

        #endregion


        #region History Action

        // نوع عملیات در ستون ActivationHistory.Action (فقط مقدارهایی که برنامه می‌نویسد)
        public const string HistoryActivated = "Activated";
        public const string HistoryDeactivated = "Deactivated";

        #endregion


        #region License Validity

        // متن اعتبار لایسنس در لیست‌ها و پنل پشتیبان
        public const string ValidityOk = "فعال";
        public const string ValidityLocked = "قفل‌شده";
        public const string ValidityNotStarted = "هنوز شروع نشده";
        public const string ValidityExpired = "منقضی";

        #endregion


        #region Support Status

        // متن وضعیت پشتیبانی که در لیست‌ها نشان داده می‌شود
        public const string SupportNone = "ندارد";
        public const string SupportActive = "فعال";
        public const string SupportExpired = "تمام شده";

        #endregion

        #region Setting Keys

        // کلیدهای اصلی تنظیمات سرور (جدول RemoteSettings، ردیف‌های همگانی)
        public const string SettingCheckIntervalDays = "LicenseCheckIntervalDays";
        public const string SettingOfflineGraceDays = "OfflineGraceDays";
        public const string SettingSupportPasswordHash = "SupportPanelPasswordHash";
        public const string SettingFooterText = "FooterText";
        public const string SettingAboutText = "AboutText";

        #endregion

        #region Announcement Type

        // نوع پیام در ستون Announcements.AnnouncementType (دیتابیس: Message, Survey)
        public const string AnnouncementMessage = "Message";
        public const string AnnouncementSurvey = "Survey";

        // تعداد نمایش پیام در روز (ستون Announcements.DailyShowCount): پیش‌فرض و بیشترین مقدار
        public const int AnnouncementDefaultDailyShowCount = 1;
        public const int AnnouncementMaxDailyShowCount = 10;

        #endregion

        #region Admin Role

        // نقش کاربر پنل در ستون AdminUsers.Role (دیتابیس: SuperAdmin, Admin, Support)
        public const string RoleSuperAdmin = "SuperAdmin";
        public const string RoleAdmin = "Admin";
        public const string RoleSupport = "Support";

        #endregion

        #region Feature Status

        // وضعیت افزونه‌ی یک لایسنس در ستون LicenseFeatures.Status (دیتابیس: Active, Inactive, Expired)
        public const string FeatureActive = "Active";
        public const string FeatureInactive = "Inactive";

        #endregion

    }// A.End Class
}