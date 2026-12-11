// System
using System;
using System.Collections.Generic;
using System.Linq;

// Internal
using Accounting.DataLayer.Context;
using Accounting.DataLayer.EntityModel;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Utilities;
using LicenseAdmin.DataLayer.Services;

namespace LicenseAdmin.BusinessLayer.Services
{
    /// <summary>
    /// مدیریت کاربران پنل (جدول AdminUsers)؛ بین فرم‌ها (UserList، AddOrEditUser، ChangePassword) و دیتابیس.
    ///
    /// نقش‌ها: SuperAdmin (مدیر کل: همه دسترسی‌ها)، Admin (مدیر) و Support (پشتیبان)؛
    /// مدیر و پشتیبان فقط دسترسی‌هایی را دارند که در ستون Permissions تیک خورده است.
    /// دسترسی تازه بعد از ورود دوباره‌ی همان کاربر اعمال می‌شود.
    ///
    /// Save و بقیه مثل CustomerService یک متن برمی‌گردانند: null یعنی انجام شد، در غیر این صورت دلیل.
    /// قانون‌ها:
    ///   - نام کاربری لازم، بدون فاصله، یکتا و بعد از ساخت ثابت است.
    ///   - رمز (دست‌کم ۴ نویسه) هنگام ساخت لازم است؛ در ویرایش خالی = بدون تغییر. رمز هش SHA256 ذخیره می‌شود.
    ///   - فقط مدیر کل می‌تواند مدیر کل بسازد یا کاربری را که مدیر کل است ویرایش کند.
    ///   - کاربر نمی‌تواند نقش، دسترسی‌ها و وضعیت خودش را عوض کند و خودش را غیرفعال کند (فقط رمزش).
    ///   - همیشه باید دست‌کم یک مدیر کل فعال بماند.
    ///   - کاربر حذف نمی‌شود؛ فقط غیرفعال می‌شود.
    ///
    /// متدها:
    ///   Search           -> لیست کاربران (متن خالی = همه).
    ///   Save             -> افزودن (AdminUserId = 0) یا ویرایش.
    ///   UpdateStatus     -> فعال یا غیرفعال کردن یک کاربر.
    ///   ChangeMyPassword -> تغییر رمز کاربری که وارد شده (با رمز فعلی).
    /// </summary>
    public class UserService
    {
        private readonly AdminUserRepo _adminUserRepo = new AdminUserRepo();

        // دسترسی‌های شناخته‌شده (کلید ← متن فارسی)
        private static readonly Dictionary<string, string> PermissionTitles = new Dictionary<string, string>
        {
            { "customer.manage", "مشتریان" },
            { "license.manage", "لایسنس‌ها" },
            { "feature.manage", "افزونه‌ها" },
            { "announcement.manage", "پیام‌ها" },
            { "settings.manage", "تنظیمات سرور" },
            { "support.view", "پنل پشتیبان" },
            { "user.manage", "مدیریت کاربران" }
        };

        // لیست کاربران؛ متن جستجو خالی باشد همه را می‌دهد
        public List<UserInfo> Search(string searchText)
        {
            return _adminUserRepo.Search(searchText).Select(x =>
            {
                string[] keys = (x.Permissions ?? string.Empty).Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(k => k.Trim()).ToArray();

                return new UserInfo
                {
                    AdminUserId = x.AdminUserId,
                    Username = x.Username,
                    Role = x.Role,
                    Permissions = x.Permissions,
                    IsActive = x.IsActive,
                    RoleText = x.Role == AppConstant.RoleSuperAdmin ? "مدیر کل" : x.Role == AppConstant.RoleAdmin ? "مدیر" : "پشتیبان",
                    PermissionsText = x.Role == AppConstant.RoleSuperAdmin
                        ? "همه دسترسی‌ها"
                        : string.Join("، ", keys.Where(PermissionTitles.ContainsKey).Select(k => PermissionTitles[k])),
                    StatusText = x.IsActive ? "فعال" : "غیرفعال",
                    CreatedAtText = PersianHelper.ToPersian(x.CreatedAt, true),
                    LastLoginText = PersianHelper.ToPersian(x.LastLoginAt, true),
                    IsSelf = string.Equals(x.Username, AuthenticationService.CurrentUsername, StringComparison.OrdinalIgnoreCase)
                };
            }).ToList();
        }// End Method


        // افزودن یا ویرایش؛ null = ذخیره شد ، وگرنه دلیل ذخیره نشدن
        public string Save(UserInfo info)
        {
            bool isEdit = info.AdminUserId > 0;
            bool meSuper = AuthenticationService.CurrentRole == AppConstant.RoleSuperAdmin;
            string password = info.Password ?? string.Empty;

            if (password.Length > 0 && password.Length < 4)
                return "رمز باید دست‌کم ۴ نویسه باشد.";

            if (!isEdit)
            {
                string username = (info.Username ?? string.Empty).Trim();

                if (username.Length == 0)
                    return "نام کاربری را بنویسید.";

                if (username.Length > 100 || username.Any(char.IsWhiteSpace))
                    return "نام کاربری باید بدون فاصله و حداکثر ۱۰۰ نویسه باشد.";

                if (password.Length == 0)
                    return "رمز را بنویسید.";

                if (_adminUserRepo.GetByUsername(username) != null)
                    return "این نام کاربری قبلاً ثبت شده است.";

                if (!IsValidRole(info.Role))
                    return "نقش کاربر را انتخاب کنید.";

                if (info.Role == AppConstant.RoleSuperAdmin && !meSuper)
                    return "فقط مدیر کل می‌تواند مدیر کل بسازد.";

                _adminUserRepo.Add(new AdminUsers
                {
                    Username = username,
                    PasswordHash = AuthenticationService.HashPassword(password),
                    Role = info.Role,
                    Permissions = CleanPermissions(info.Permissions),
                    IsActive = info.IsActive,
                    CreatedAt = DateTime.UtcNow
                });

                return null;
            }

            AdminUsers old = _adminUserRepo.GetById(info.AdminUserId);

            if (old == null)
                return "این کاربر پیدا نشد.";

            if (old.Role == AppConstant.RoleSuperAdmin && !meSuper)
                return "فقط مدیر کل می‌تواند مدیر کل را ویرایش کند.";

            string role = old.Role;
            string permissions = old.Permissions;
            bool isActive = old.IsActive;

            // کاربر نقش، دسترسی و وضعیت خودش را عوض نمی‌کند؛ فقط رمزش را
            if (!string.Equals(old.Username, AuthenticationService.CurrentUsername, StringComparison.OrdinalIgnoreCase))
            {
                if (!IsValidRole(info.Role))
                    return "نقش کاربر را انتخاب کنید.";

                if (info.Role == AppConstant.RoleSuperAdmin && !meSuper)
                    return "فقط مدیر کل می‌تواند مدیر کل بسازد.";

                if (old.Role == AppConstant.RoleSuperAdmin && old.IsActive &&
                    (info.Role != AppConstant.RoleSuperAdmin || !info.IsActive) &&
                    _adminUserRepo.CountActiveSuperAdmins(old.AdminUserId) == 0)
                    return "دست‌کم یک مدیر کل فعال باید بماند.";

                role = info.Role;
                permissions = CleanPermissions(info.Permissions);
                isActive = info.IsActive;
            }

            _adminUserRepo.Update(old.AdminUserId, role, permissions, isActive,
                password.Length > 0 ? AuthenticationService.HashPassword(password) : null);

            return null;
        }// End Method


        // فعال یا غیرفعال کردن یک کاربر؛ null = انجام شد
        public string UpdateStatus(int adminUserId, bool isActive)
        {
            AdminUsers user = _adminUserRepo.GetById(adminUserId);

            if (user == null)
                return "این کاربر پیدا نشد.";

            if (string.Equals(user.Username, AuthenticationService.CurrentUsername, StringComparison.OrdinalIgnoreCase))
                return "نمی‌توانید خودتان را غیرفعال کنید.";

            if (user.Role == AppConstant.RoleSuperAdmin)
            {
                if (AuthenticationService.CurrentRole != AppConstant.RoleSuperAdmin)
                    return "فقط مدیر کل می‌تواند مدیر کل را غیرفعال کند.";

                if (!isActive && _adminUserRepo.CountActiveSuperAdmins(user.AdminUserId) == 0)
                    return "دست‌کم یک مدیر کل فعال باید بماند.";
            }

            _adminUserRepo.Update(user.AdminUserId, user.Role, user.Permissions, isActive, null);
            return null;
        }// End Method


        // تغییر رمز کاربری که وارد شده؛ null = انجام شد
        public string ChangeMyPassword(string oldPassword, string newPassword)
        {
            AdminUsers user = _adminUserRepo.GetByUsername(AuthenticationService.CurrentUsername ?? string.Empty);

            if (user == null)
                return "کاربر پیدا نشد.";

            if (!string.Equals((user.PasswordHash ?? string.Empty).Trim(), AuthenticationService.HashPassword(oldPassword),
                    StringComparison.OrdinalIgnoreCase))
                return "رمز فعلی اشتباه است.";

            if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 4)
                return "رمز جدید باید دست‌کم ۴ نویسه باشد.";

            _adminUserRepo.Update(user.AdminUserId, user.Role, user.Permissions, user.IsActive,
                AuthenticationService.HashPassword(newPassword));

            return null;
        }// End Method


        // آیا نقش یکی از سه نقش مجاز است
        private static bool IsValidRole(string role)
        {
            return role == AppConstant.RoleSuperAdmin || role == AppConstant.RoleAdmin || role == AppConstant.RoleSupport;
        }// End Method


        // فقط دسترسی‌های شناخته‌شده و بدون تکرار را نگه می‌دارد (با ; جدا شده)
        private static string CleanPermissions(string permissions)
        {
            string[] keys = (permissions ?? string.Empty).Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(k => k.Trim()).Where(PermissionTitles.ContainsKey).Distinct().ToArray();

            return keys.Length == 0 ? null : string.Join(";", keys);
        }// End Method

    }// A.End Class
}