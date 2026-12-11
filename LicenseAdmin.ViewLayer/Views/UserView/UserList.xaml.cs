// System
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.ViewLayer.Container;

namespace LicenseAdmin.ViewLayer.Views.UserView
{
    /// <summary>
    /// فهرست کاربران پنل مدیریت (جدول AdminUsers) — فقط برای کسی که دسترسی «مدیریت کاربران» دارد.
    ///
    /// پنجره از MainWindow با ShowDialog باز می‌شود و این کارها را دارد:
    ///   - جستجو (با Enter یا دکمه «جستجو») در نام کاربری.
    ///   - «کاربر جدید»: AddOrEditUser را بدون ورودی باز می‌کند.
    ///   - «ویرایش» یا دوبار کلیک روی ردیف: نقش، دسترسی‌ها، وضعیت و رمز کاربر انتخاب‌شده.
    ///   - «غیرفعال/فعال کردن»: ورود کاربر را قطع یا وصل می‌کند (قبلش تأیید می‌گیرد).
    ///
    /// کاربر حذف نمی‌شود، فقط غیرفعال می‌شود. قانون‌ها (خودت را غیرفعال نکنی، دست‌کم یک مدیر کل
    /// فعال بماند، ...) در UserService بررسی می‌شوند و همان متن نشان داده می‌شود.
    /// </summary>
    public partial class UserList : Window
    {
        #region Fields

        private readonly UserService _userService = new UserService();

        #endregion


        #region Constructor

        public UserList()
        {
            InitializeComponent();

            Loaded += (s, e) => LoadUsers();
        }// End Constructor

        #endregion


        #region Loading Method

        // کاربران را با متن جستجو می‌خواند (متن خالی = همه) و در گرید می‌گذارد
        private void LoadUsers()
        {
            try
            {
                var users = _userService.Search(txtSearch.Text);

                gridUsers.ItemsSource = users;
                txtCount.Text = "تعداد: " + users.Count;
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("خواندن کاربران انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Method

        #endregion


        #region Event Handlers

        // با Enter در کادر جستجو، جستجو انجام می‌شود
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                LoadUsers();
        }// End Event


        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }// End Event


        // جستجو را پاک می‌کند و همه را دوباره می‌خواند
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            LoadUsers();
        }// End Event


        // فرم کاربر جدید؛ اگر ذخیره شد لیست دوباره خوانده می‌شود
        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            AddOrEditUser window = new AddOrEditUser();
            window.Owner = this;

            if (window.ShowDialog() == true)
                LoadUsers();
        }// End Event


        // فرم ویرایش برای کاربر انتخاب‌شده
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            UserInfo user = gridUsers.SelectedItem as UserInfo;

            if (user == null)
                return;

            AddOrEditUser window = new AddOrEditUser(user);
            window.Owner = this;

            if (window.ShowDialog() == true)
                LoadUsers();
        }// End Event


        // دوبار کلیک روی ردیف = ویرایش (فقط اگر روی یک ردیف کلیک شده باشد)
        private void gridUsers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject source = e.OriginalSource as DependencyObject;

            while (source != null && !(source is DataGridRow))
                source = System.Windows.Media.VisualTreeHelper.GetParent(source);

            if (source == null)
                return;

            btnEdit_Click(sender, e);
        }// End Event


        // با انتخاب ردیف، دکمه‌ها فعال می‌شوند و متن دکمه وضعیت درست می‌شود
        private void gridUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UserInfo user = gridUsers.SelectedItem as UserInfo;

            btnEdit.IsEnabled = user != null;
            btnStatus.IsEnabled = user != null;

            if (user != null)
                txtStatusButton.Text = user.IsActive ? "غیرفعال کردن" : "فعال کردن";
        }// End Event


        // وضعیت کاربر را عوض می‌کند (فعال ↔ غیرفعال) بعد از تأیید
        private void btnStatus_Click(object sender, RoutedEventArgs e)
        {
            UserInfo user = gridUsers.SelectedItem as UserInfo;

            if (user == null)
                return;

            string action = user.IsActive ? "غیرفعال" : "فعال";

            MessageBoxResult answer = CustomMessageBox.Show(
                "کاربر «" + user.Username + "» " + action + " شود؟",
                "تأیید", CustomMessageType.Question, CustomMessageButtons.YesNo);

            if (answer != MessageBoxResult.Yes)
                return;

            try
            {
                string error = _userService.UpdateStatus(user.AdminUserId, !user.IsActive);

                if (error != null)
                {
                    CustomMessageBox.Show(error, "هشدار", CustomMessageType.Warning, CustomMessageButtons.OK);
                    return;
                }

                LoadUsers();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("تغییر وضعیت انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Event

        #endregion

    }// A.End Class
}