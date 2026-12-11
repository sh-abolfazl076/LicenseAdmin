// System
using System;

namespace LicenseAdmin.BusinessLayer.Models
{
    /// <summary>
    /// اطلاعات یک کاربر پنل برای نمایش در فرم‌ها (لیست و افزودن/ویرایش).
    ///
    /// فقط داده نگه می‌دارد و توسط UserService از روی جدول AdminUsers پر می‌شود.
    ///   Role            -> SuperAdmin / Admin / Support (مقدار دیتابیس)؛ RoleText همان به فارسی.
    ///   Permissions     -> دسترسی‌ها با ; جدا شده‌اند؛ PermissionsText همان به فارسی.
    ///   Password        -> رمز نوشته‌شده در فرم (فقط هنگام ذخیره؛ هرگز از دیتابیس پر نمی‌شود).
    ///   IsSelf          -> این همان کاربری است که الان وارد شده.
    ///   StatusText      -> «فعال» یا «غیرفعال».
    /// </summary>
    public class UserInfo
    {
        public int AdminUserId { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }
        public string Permissions { get; set; }
        public bool IsActive { get; set; }
        public string Password { get; set; }

        public string RoleText { get; set; }
        public string PermissionsText { get; set; }
        public string StatusText { get; set; }
        public string CreatedAtText { get; set; }
        public string LastLoginText { get; set; }
        public bool IsSelf { get; set; }

    }// A.End Class
}