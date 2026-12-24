// System
using System;
using System.Security.Cryptography;
using System.Text;

// Internal
using Accounting.DataLayer.EntityModel;
using LicenseAdmin.DataLayer.Services;

namespace LicenseAdmin.BusinessLayer.Services
{
    /// <summary>
    /// ورود به پنل مدیریت و نگه‌داری کاربری که وارد شده است.
    ///
    /// ورود از جدول AdminUsers انجام می‌شود. رمز در دیتابیس به‌صورت هش SHA256 است
    /// (متن hex با حروف بزرگ، مثلاً هش رمز «1» برابر 6B86B273FF34...875B4B است)؛ برای
    /// ورود، رمزی که کاربر نوشته هش می‌شود و با ستون PasswordHash مقایسه می‌شود.
    ///
    /// Login به‌جای true/false یک متن برمی‌گرداند: null یعنی ورود موفق بود، در غیر
    /// این صورت دلیل رد شدن (کاربر پیدا نشد / کاربر غیرفعال است / رمز اشتباه است).
    ///
    /// بعد از ورود موفق، نام کاربری، نقش و دسترسی‌ها در سه پروپرتی static می‌مانند
    /// تا هر فرم با HasPermission بپرسد «این کاربر این کار را می‌تواند بکند؟».
    /// دسترسی‌ها در ستون Permissions با ; جدا شده‌اند (مثل customer.manage;license.manage)
    /// و نقش SuperAdmin همه دسترسی‌ها را دارد.
    ///
    /// متدها:
    ///   Login         -> بررسی نام کاربری و رمز؛ null = موفق ، وگرنه متن خطا.
    ///   Logout        -> اطلاعات کاربر فعلی را پاک می‌کند.
    ///   HasPermission -> آیا کاربر فعلی این دسترسی را دارد.
    ///   HashPassword  -> رمز را به SHA256 (hex بزرگ) تبدیل می‌کند.
    /// </summary>
    public class AuthenticationService
    {
        private readonly AdminUserRepo _adminUserRepo = new AdminUserRepo();

        // اطلاعات کاربری که الان وارد شده (قبل از ورود خالی است)
        public static string CurrentUsername { get; private set; }
        public static string CurrentRole { get; private set; }
        public static string CurrentPermissions { get; private set; }

        // نام کاربری و رمز را بررسی می‌کند؛ null یعنی ورود موفق بود
        public string Login(string username, string password)
        {
            AdminUsers user = _adminUserRepo.GetByUsername((username ?? string.Empty).Trim());

            if (user == null)
                return "نام کاربری پیدا نشد.";

            if (!user.IsActive)
                return "این کاربر غیرفعال است.";

            string savedHash = (user.PasswordHash ?? string.Empty).Trim();

            if (!string.Equals(savedHash, HashPassword(password), StringComparison.OrdinalIgnoreCase))
                return "رمز عبور اشتباه است.";

            _adminUserRepo.UpdateLastLogin(user.AdminUserId);

            CurrentUsername = user.Username;
            CurrentRole = user.Role;
            CurrentPermissions = user.Permissions;

            return null;
        }// End Method


        // فقط رمز مدیر کل را بررسی می‌کند و کاربر واردشده را عوض نمی‌کند؛ null = موفق
        public string CheckSuperAdmin(string username, string password)
        {
            AdminUsers user = _adminUserRepo.GetByUsername((username ?? string.Empty).Trim());

            if (user == null || !user.IsActive ||
                !string.Equals((user.PasswordHash ?? string.Empty).Trim(), HashPassword(password), StringComparison.OrdinalIgnoreCase))
                return "نام کاربری یا رمز عبور اشتباه است.";

            if (user.Role != Accounting.DataLayer.Context.AppConstant.RoleSuperAdmin)
                return "فقط مدیر کل اجازه تغییر اتصال دیتابیس را دارد.";

            return null;
        }// End Method

        // خروج از حساب
        public static void Logout()
        {
            CurrentUsername = null;
            CurrentRole = null;
            CurrentPermissions = null;
        }// End Method


        // آیا کاربر فعلی این دسترسی را دارد (مثلاً "license.manage")
        public static bool HasPermission(string permission)
        {
            if (CurrentRole == "SuperAdmin")
                return true;

            if (string.IsNullOrWhiteSpace(CurrentPermissions))
                return false;

            foreach (string item in CurrentPermissions.Split(';'))
            {
                if (string.Equals(item.Trim(), permission, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }// End Method


        // رمز را با SHA256 هش می‌کند (همان هشی که در جدول AdminUsers ذخیره شده)
        public static string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password ?? string.Empty));
                StringBuilder builder = new StringBuilder(bytes.Length * 2);

                foreach (byte b in bytes)
                    builder.Append(b.ToString("X2"));

                return builder.ToString();
            }
        }// End Method

    }// A.End Class
}