// System
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

// Internal
using Accounting.DataLayer.Context;
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.ViewLayer.Container;

namespace LicenseAdmin.ViewLayer.Views.UserView
{
    /// <summary>
    /// فرم افزودن یا ویرایش یک کاربر پنل.
    ///
    /// یک فرم برای دو کار:
    ///   - new AddOrEditUser()        -> کاربر جدید (نام کاربری، نقش، رمز و دسترسی‌ها).
    ///   - new AddOrEditUser(user)    -> ویرایش؛ نام کاربری ثابت است، رمز خالی = بدون تغییر.
    ///
    /// نقش «مدیر کل» همه دسترسی‌ها را دارد (چک‌باکس‌ها تیک‌خورده و قفل می‌شوند)؛ «مدیر» و «پشتیبان»
    /// فقط دسترسی‌های تیک‌خورده را دارند. اگر کاربر در حال ویرایش خود شما باشید، نقش، وضعیت
    /// و دسترسی‌ها قفل‌اند و فقط رمز عوض می‌شود.
    ///
    /// قانون‌ها در UserService.Save بررسی می‌شوند و اگر مشکلی باشد همان متن نشان داده می‌شود.
    /// بعد از ذخیره موفق DialogResult = true می‌شود. پیام موفقیت نشان داده نمی‌شود.
    /// </summary>
    public partial class AddOrEditUser : Window
    {
        #region Fields

        private readonly UserService _userService = new UserService();

        // کاربر در حال ویرایش (در حالت افزودن null است)
        private readonly UserInfo _user;

        // کاربر در حال ویرایش همان کسی است که وارد شده
        private readonly bool _isSelf;

        #endregion


        #region Constructor

        // حالت افزودن
        public AddOrEditUser()
        {
            InitializeComponent();

            Title = "کاربر جدید";
            cmbRole.SelectedIndex = 1;
        }// End Constructor


        // حالت ویرایش
        public AddOrEditUser(UserInfo user)
        {
            InitializeComponent();

            _user = user;
            _isSelf = user.IsSelf;
            Title = "ویرایش کاربر";

            txtUsername.Text = user.Username;
            txtUsername.IsReadOnly = true;
            lblPassword.Text = "رمز جدید (خالی = بدون تغییر)";
            chkActive.IsChecked = user.IsActive;

            // دسترسی‌های ذخیره‌شده را تیک می‌زند (قبل از انتخاب نقش، تا انتخاب نقش روی آن‌ها اثر درست بگذارد)
            string[] keys = (user.Permissions ?? string.Empty).Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (CheckBox box in panelPermissions.Children.OfType<CheckBox>())
                box.IsChecked = keys.Contains((string)box.Tag);

            foreach (ComboBoxItem item in cmbRole.Items)
            {
                if ((string)item.Tag == user.Role)
                    cmbRole.SelectedItem = item;
            }

            // کاربر نقش و وضعیت و دسترسی خودش را عوض نمی‌کند
            if (_isSelf)
            {
                txtHint.Text = "این حساب خود شماست؛ فقط رمز قابل تغییر است";
                cmbRole.IsEnabled = false;
                chkActive.IsEnabled = false;
                panelPermissions.IsEnabled = false;
            }
        }// End Constructor

        #endregion


        #region Event Handlers

        // مدیر کل همه دسترسی‌ها را دارد: چک‌باکس‌ها تیک می‌خورند و قفل می‌شوند
        private void cmbRole_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBoxItem item = cmbRole.SelectedItem as ComboBoxItem;

            if (item == null || panelPermissions == null)
                return;

            bool isSuper = (string)item.Tag == AppConstant.RoleSuperAdmin;

            if (isSuper)
            {
                foreach (CheckBox box in panelPermissions.Children.OfType<CheckBox>())
                    box.IsChecked = true;
            }

            panelPermissions.IsEnabled = !isSuper && !_isSelf;
        }// End Event


        // اطلاعات فرم را برمی‌دارد و ذخیره می‌کند
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (pwdPassword.Password != pwdRepeat.Password)
            {
                CustomMessageBox.Show("رمز و تکرار آن یکی نیستند.", "هشدار",
                    CustomMessageType.Warning, CustomMessageButtons.OK);
                pwdRepeat.Focus();
                return;
            }

            ComboBoxItem roleItem = cmbRole.SelectedItem as ComboBoxItem;

            UserInfo info = new UserInfo
            {
                AdminUserId = _user == null ? 0 : _user.AdminUserId,
                Username = txtUsername.Text.Trim(),
                Role = roleItem == null ? null : (string)roleItem.Tag,
                Password = pwdPassword.Password,
                IsActive = chkActive.IsChecked == true,
                Permissions = string.Join(";", panelPermissions.Children.OfType<CheckBox>()
                    .Where(x => x.IsChecked == true).Select(x => (string)x.Tag))
            };

            try
            {
                // null یعنی ذخیره شد ، وگرنه دلیل ذخیره نشدن
                string error = _userService.Save(info);

                if (error != null)
                {
                    CustomMessageBox.Show(error, "هشدار", CustomMessageType.Warning, CustomMessageButtons.OK);
                    return;
                }

                DialogResult = true;
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("ذخیره‌سازی انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Event


        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }// End Event

        #endregion

    }// A.End Class
}