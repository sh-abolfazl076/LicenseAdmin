// System
using System;
using System.Linq;

// Internal
using Accounting.DataLayer.EntityModel;

namespace LicenseAdmin.DataLayer.Services
{
    /// <summary>
    /// دسترسی به جدول کاربران پنل مدیریت (AdminUsers).
    ///
    /// فقط خواندن و نوشتن ساده در دیتابیس انجام می‌دهد؛ بررسی رمز و فعال بودن کاربر
    /// در AuthenticationService (لایه Business) انجام می‌شود.
    ///
    /// متدها:
    ///   GetByUsername   -> کاربر را با نام کاربری پیدا می‌کند (فعال باشد یا نباشد).
    ///   UpdateLastLogin -> زمان آخرین ورود کاربر را ثبت می‌کند.
    /// </summary>
    public class AdminUserRepo
    {
        // کاربر را با نام کاربری برمی‌گرداند (اگر پیدا نشود null)
        public AdminUsers GetByUsername(string username)
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                return context.AdminUsers.FirstOrDefault(x => x.Username == username);
            }
        }// End Method


        // زمان آخرین ورود را ثبت می‌کند
        public void UpdateLastLogin(int adminUserId)
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                AdminUsers user = context.AdminUsers.FirstOrDefault(x => x.AdminUserId == adminUserId);

                if (user == null)
                    return;

                user.LastLoginAt = DateTime.UtcNow;
                context.SaveChanges();
            }
        }// End Method

    }// A.End Class
}