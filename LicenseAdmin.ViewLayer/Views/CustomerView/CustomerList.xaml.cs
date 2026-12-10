// System
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.ViewLayer.Container;

namespace LicenseAdmin.ViewLayer.Views.CustomerView
{
    /// <summary>
    /// فهرست مشتری‌ها (جایگزین CustomerList قدیمی که UserControl بود).
    ///
    /// یک پنجره است که از MainWindow با ShowDialog باز می‌شود و این کارها را دارد:
    ///   - جستجو (با Enter یا دکمه «جستجو») در کد مشتری، شماره بسته، نام، موبایل و تلفن.
    ///   - «مشتری جدید»: AddOrEditCustomer را بدون ورودی باز می‌کند.
    ///   - «ویرایش» یا دوبار کلیک روی ردیف: AddOrEditCustomer را با مشتری انتخاب‌شده باز می‌کند.
    ///   - «غیرفعال/فعال کردن»: وضعیت مشتری را عوض می‌کند (قبلش تأیید می‌گیرد).
    ///
    /// دو دکمه ویرایش و وضعیت فقط وقتی فعال‌اند که یک ردیف انتخاب شده باشد.
    /// بعد از ذخیره در AddOrEditCustomer لیست دوباره خوانده می‌شود.
    /// جزئیات مشتری همان فرم ویرایش است و فرم جداگانه ندارد.
    ///
    /// حالت انتخاب: new CustomerList(true) همین پنجره را برای انتخاب یک مشتری باز می‌کند
    /// (مثلاً هنگام ساخت لایسنس). در این حالت فقط مشتری‌های فعال نشان داده می‌شوند، دکمه‌های
    /// جدید/ویرایش/وضعیت پنهان‌اند و با «انتخاب» یا دوبار کلیک، مشتری در SelectedCustomer
    /// می‌ماند و DialogResult = true می‌شود. این حالت جای CustomerSelection قدیمی را می‌گیرد.
    /// </summary>
    public partial class CustomerList : Window
    {
        #region Fields

        private readonly CustomerService _customerService = new CustomerService();

        // true = پنجره فقط برای انتخاب یک مشتری باز شده است
        private readonly bool _selectMode;

        // مشتری انتخاب‌شده در حالت انتخاب (بعد از DialogResult = true)
        public CustomerInfo SelectedCustomer { get; private set; }

        #endregion


        #region Constructor

        // حالت عادی: مدیریت مشتری‌ها
        public CustomerList() : this(false)
        {
        }// End Constructor


        // پنجره را می‌سازد؛ selectMode = true برای انتخاب یک مشتری فعال
        public CustomerList(bool selectMode)
        {
            InitializeComponent();

            _selectMode = selectMode;

            if (selectMode)
            {
                Title = "انتخاب مشتری";
                txtTitle.Text = "انتخاب مشتری";

                btnNew.Visibility = Visibility.Collapsed;
                btnEdit.Visibility = Visibility.Collapsed;
                btnStatus.Visibility = Visibility.Collapsed;
                btnSelect.Visibility = Visibility.Visible;
            }

            Loaded += (s, e) => LoadCustomers();
        }// End Constructor

        #endregion


        #region Loading Method

        // مشتری‌ها را با متن جستجو می‌خواند (متن خالی = همه) و در گرید می‌گذارد
        private void LoadCustomers()
        {
            try
            {
                var customers = _selectMode
                    ? _customerService.SearchActive(txtSearch.Text)
                    : _customerService.Search(txtSearch.Text);

                gridCustomers.ItemsSource = customers;
                txtCount.Text = "تعداد: " + customers.Count;
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("خواندن مشتری‌ها انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Method

        #endregion


        #region Event Handlers

        // با Enter در کادر جستجو، جستجو انجام می‌شود
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                LoadCustomers();
        }// End Event


        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            LoadCustomers();
        }// End Event


        // جستجو را پاک می‌کند و همه را دوباره می‌خواند
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            LoadCustomers();
        }// End Event


        // فرم مشتری جدید؛ اگر ذخیره شد لیست دوباره خوانده می‌شود
        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            AddOrEditCustomer window = new AddOrEditCustomer();
            window.Owner = this;

            if (window.ShowDialog() == true)
                LoadCustomers();
        }// End Event


        // فرم ویرایش برای مشتری انتخاب‌شده
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            CustomerInfo customer = gridCustomers.SelectedItem as CustomerInfo;

            if (customer == null)
                return;

            AddOrEditCustomer window = new AddOrEditCustomer(customer);
            window.Owner = this;

            if (window.ShowDialog() == true)
                LoadCustomers();
        }// End Event


        // دوبار کلیک روی ردیف = ویرایش (فقط اگر روی یک ردیف کلیک شده باشد)
        private void gridCustomers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject source = e.OriginalSource as DependencyObject;

            while (source != null && !(source is DataGridRow))
                source = System.Windows.Media.VisualTreeHelper.GetParent(source);

            if (source == null)
                return;

            if (_selectMode)
                btnSelect_Click(sender, e);
            else
                btnEdit_Click(sender, e);
        }// End Event


        // با انتخاب ردیف، دکمه‌ها فعال می‌شوند و متن دکمه وضعیت درست می‌شود
        private void gridCustomers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CustomerInfo customer = gridCustomers.SelectedItem as CustomerInfo;

            btnSelect.IsEnabled = customer != null;
            btnEdit.IsEnabled = customer != null;
            btnStatus.IsEnabled = customer != null;

            if (customer != null)
                txtStatusButton.Text = customer.IsActive ? "غیرفعال کردن" : "فعال کردن";
        }// End Event


        // حالت انتخاب: مشتری را نگه می‌دارد و پنجره را می‌بندد
        private void btnSelect_Click(object sender, RoutedEventArgs e)
        {
            SelectedCustomer = gridCustomers.SelectedItem as CustomerInfo;

            if (SelectedCustomer != null)
                DialogResult = true;
        }// End Event


        // وضعیت مشتری را عوض می‌کند (فعال ↔ غیرفعال) بعد از تأیید
        private void btnStatus_Click(object sender, RoutedEventArgs e)
        {
            CustomerInfo customer = gridCustomers.SelectedItem as CustomerInfo;

            if (customer == null)
                return;

            string action = customer.IsActive ? "غیرفعال" : "فعال";

            MessageBoxResult answer = CustomMessageBox.Show(
                "مشتری «" + customer.FullName + "» " + action + " شود؟",
                "تأیید", CustomMessageType.Question, CustomMessageButtons.YesNo);

            if (answer != MessageBoxResult.Yes)
                return;

            try
            {
                _customerService.UpdateStatus(customer.CustomerId, !customer.IsActive);
                LoadCustomers();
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