// System
using System;
using System.Collections.Generic;
using System.Linq;

// Internal
using Accounting.DataLayer.Context;
using Accounting.DataLayer.EntityModel;

namespace LicenseAdmin.DataLayer.Services
{
    /// <summary>
    /// دسترسی به جدول کاربران پنل مدیریت (AdminUsers).
    ///
    /// فقط خواندن و نوشتن ساده در دیتابیس انجام می‌دهد؛ قانون‌ها (رمز، نقش، آخرین مدیر کل)
    /// در AuthenticationService و UserService (لایه Business) بررسی می‌شوند.
    /// زمان‌ها به وقت UTC ذخیره می‌شوند.
    ///
    /// متدها:
    ///   GetByUsername   -> کاربر را با نام کاربری پیدا می‌کند (فعال باشد یا نباشد).
    ///   GetById         -> کاربر را با شناسه پیدا می‌کند.
    ///   Search          -> لیست کاربران (در نام کاربری؛ متن خالی = همه).
    ///   Add             -> کاربر جدید.
    ///   Update          -> نقش، دسترسی‌ها، فعال بودن و (اگر داده شود) هش رمز را عوض می‌کند.
    ///   CountActiveSuperAdmins -> تعداد مدیران کل فعال (به‌جز یک کاربر مشخص).
    ///   UpdateLastLogin -> زمان آخرین ورود کاربر را ثبت می‌کند.
    /// </summary>
    public class AdminUserRepo
    {
        // کاربر را با نام کاربری برمی‌گرداند (اگر پیدا نشود null)
        public AdminUsers GetByUsername(string username)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.AdminUsers.FirstOrDefault(x => x.Username == username);
            }
        }// End Method


        // کاربر را با شناسه برمی‌گرداند (اگر پیدا نشود null)
        public AdminUsers GetById(int adminUserId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.AdminUsers.FirstOrDefault(x => x.AdminUserId == adminUserId);
            }
        }// End Method


        // لیست کاربران؛ متن خالی همه را می‌دهد
        public List<AdminUsers> Search(string searchText)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                IQueryable<AdminUsers> query = context.AdminUsers;

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    string text = searchText.Trim();
                    query = query.Where(x => x.Username.Contains(text));
                }

                return query.OrderBy(x => x.Username).ToList();
            }
        }// End Method


        // کاربر جدید
        public void Add(AdminUsers user)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                context.AdminUsers.Add(user);
                context.SaveChanges();
            }
        }// End Method


        // نقش، دسترسی‌ها و وضعیت را عوض می‌کند؛ passwordHash خالی (null) یعنی رمز دست نخورد
        public void Update(int adminUserId, string role, string permissions, bool isActive, string passwordHash)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                AdminUsers user = context.AdminUsers.FirstOrDefault(x => x.AdminUserId == adminUserId);

                if (user == null)
                    return;

                user.Role = role;
                user.Permissions = permissions;
                user.IsActive = isActive;

                if (passwordHash != null)
                    user.PasswordHash = passwordHash;

                context.SaveChanges();
            }
        }// End Method


        // تعداد مدیران کل فعال به‌جز یک کاربر (برای جلوگیری از حذف آخرین مدیر کل)
        public int CountActiveSuperAdmins(int excludeUserId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.AdminUsers.Count(x =>
                    x.Role == AppConstant.RoleSuperAdmin && x.IsActive && x.AdminUserId != excludeUserId);
            }
        }// End Method


        // زمان آخرین ورود را ثبت می‌کند
        public void UpdateLastLogin(int adminUserId)
        {
            using (LicenseServerDbEntities context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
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