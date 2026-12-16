// System
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MaterialDesignThemes.Wpf;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.ViewLayer.Container;

namespace LicenseAdmin.ViewLayer.Views.User
{
    /// <summary>
    /// فهرست کاربران پنل مدیریت (جدول AdminUsers) — فقط برای کسی که دسترسی «مدیریت کاربران» دارد.
    ///
    /// پنجره از MainWindow با ShowDialog باز می‌شود و این کارها را دارد:
    ///   - جستجوی زنده در نام کاربری ، و فیلتر با چیپ‌ها.
    ///   - میانبرها: Ctrl+N ، Ctrl+F ، F5 ، Esc.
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

        // همه‌ی کاربران ؛ جستجو و فیلتر روی همین لیست انجام می‌شود
        private List<UserInfo> _allUsers = new List<UserInfo>();

        #endregion


        #region Constructor

        public UserList()
        {
            InitializeComponent();
        }// End Constructor

        #endregion


        #region Filters Methods

        // جستجو و چیپ انتخاب‌شده را روی لیست اعمال می‌کند
        private void ApplyFilter()
        {
            UserInfo current = gridUsers.SelectedItem as UserInfo;
            string text = txtSearch.Text.Trim();

            List<UserInfo> visible = _allUsers.Where(f =>
                Contains(f.Username, text)
                && (rbActive.IsChecked != true || f.IsActive)
                && (rbInactive.IsChecked != true || !f.IsActive)
                && (rbSuper.IsChecked != true || f.RoleText == "مدیر کل"))
                .ToList();

            gridUsers.ItemsSource = visible;

            // ردیف قبلی دوباره انتخاب می‌شود
            if (current != null)
                gridUsers.SelectedItem = visible.FirstOrDefault(f => f.AdminUserId == current.AdminUserId);

            txtCount.Text = visible.Count.ToString();
            pnlEmpty.Visibility = visible.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }// End Method

        #endregion


        #region Loading Method

        // همه‌ی کاربران را می‌خواند و آمار و جدول را پر می‌کند
        private void LoadUsers()
        {
            try
            {
                _allUsers = _userService.Search(string.Empty);

                txtTotalCount.Text = _allUsers.Count.ToString();
                txtActiveCount.Text = _allUsers.Count(f => f.IsActive).ToString();
                txtInactiveCount.Text = _allUsers.Count(f => !f.IsActive).ToString();
                txtSuperCount.Text = _allUsers.Count(f => f.RoleText == "مدیر کل").ToString();

                ApplyFilter();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("خواندن کاربران انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Method

        #endregion


        #region Event Handlers

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }// End Event


        // میانبرهای صفحه‌کلید
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            bool ctrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;

            if (e.Key == Key.Escape)
            {
                if (txtSearch.Text.Length > 0)
                    txtSearch.Clear();
                else
                    Close();
            }
            else if (e.Key == Key.F5)
                LoadUsers();
            else if (ctrl && e.Key == Key.N)
                btnNew_Click(sender, e);
            else if (ctrl && e.Key == Key.F)
                txtSearch.Focus();
            else
                return;

            e.Handled = true;
        }// End Event


        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }// End Event


        private void btnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            txtSearch.Focus();
        }// End Event


        private void rbFilter_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilter();
        }// End Event


        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }// End Event


        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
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
                source = VisualTreeHelper.GetParent(source);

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

            bool activate = user != null && !user.IsActive;
            txtStatusButton.Text = activate ? "فعال کردن" : "غیرفعال کردن";
            iconStatus.Kind = activate ? PackIconKind.LockOpenOutline : PackIconKind.LockOutline;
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


        #region Helper Methods

        // متن خالی با همه‌چیز جور است ؛ حروف بزرگ و کوچک فرقی ندارد
        private static bool Contains(string value, string text)
        {
            return (value ?? string.Empty).IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
        }// End Method

        #endregion

    }// A.End Class
}