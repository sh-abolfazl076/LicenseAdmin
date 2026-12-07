// System
using System;

namespace LicenseAdmin.BusinessLayer.Services
{
    /// <summary>
    /// © 2025-2026 Abolfazl SH.M - All Rights Reserved | Unauthorized sale or distribution prohibited
    ///
    /// سرویس احراز هویت کاربر در نرم‌افزار مدیریت لایسنس (LicenseAdmin).
    ///
    /// این کلاس فقط یک کار می‌کند: تشخیص اینکه نام کاربری و رمز عبور واردشده
    /// درست است یا نه. فرم ورود (Login) اطلاعات را از کاربر می‌گیرد و برای
    /// بررسی به این کلاس می‌دهد؛ منطق ورود هیچ‌وقت داخل فرم نوشته نمی‌شود.
    ///
    /// وضعیت فعلی (موقت):
    ///   نام کاربری و رمز به‌صورت ثابت داخل همین کلاس نوشته شده‌اند تا فرم ورود
    ///   و مسیر ورود به برنامه تست شود. این روش برای نسخهٔ نهایی مناسب نیست.
    ///
    /// برنامهٔ بعدی (قدم ۲ داکیومنت پروژه):
    ///   ورود از جدول AdminUsers در دیتابیس انجام شود. رمز در دیتابیس به‌صورت
    ///   هش SHA256 ذخیره می‌شود (نه متن ساده)، پس رمز واردشده باید با همان روش
    ///   هش و با ستون PasswordHash مقایسه شود. دسترسی‌های کاربر (Permissions) هم
    ///   همان‌جا خوانده می‌شود. خواندن از دیتابیس فقط در DataLayer انجام می‌شود
    ///   و این سرویس از طریق Repository با آن کار می‌کند.
    ///
    /// این کلاس هیچ پیام یا نمایشی ندارد؛ فقط true یا false برمی‌گرداند و
    /// نمایش پیام با فرم است.
    /// </summary>
    public class AuthenticationService
    {
        #region Fields

        // نام کاربری و رمز موقت (بعد از اتصال به جدول AdminUsers حذف می‌شوند)
        private const string Username = "Abolfazl";
        private const string Password = "test";

        #endregion


        #region Login

        // اگر نام کاربری و رمز درست باشند true، در غیر این صورت false برمی‌گرداند.
        // مقایسه حساس به حروف بزرگ و کوچک است و ورودی خالی همیشه رد می‌شود.
        public bool Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return false;

            return string.Equals(username, Username, StringComparison.Ordinal)
                && string.Equals(password, Password, StringComparison.Ordinal);
        }// End Method

        #endregion

    }// A.End Class
}