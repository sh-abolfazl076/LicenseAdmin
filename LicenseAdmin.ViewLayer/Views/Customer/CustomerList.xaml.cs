// System
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.ViewLayer.Container;
using MaterialDesignThemes.Wpf;

namespace LicenseAdmin.ViewLayer.Views.Customer
{
    /// <summary>
    /// پنجره مدیریت مشتری‌ها و انتخاب مشتری برای فرم‌های دیگر (طراحی Material Design).
    ///
    /// دو حالت دارد:
    ///   حالت عادی (new CustomerList())      -> لیست کامل با افزودن، ویرایش، حذف و فعال/غیرفعال کردن.
    ///   حالت انتخاب (new CustomerList(true)) -> فقط مشتری‌های فعال؛ کاربر یکی را انتخاب می‌کند و
    ///                                          نتیجه در SelectedCustomer می‌ماند (DialogResult = true).
    ///
    /// نحوه کار:
    ///   - خواندن لیست و کارت‌های خلاصه در پس‌زمینه انجام می‌شود تا پنجره هنگام خواندن از دیتابیس قفل نکند.
    ///   - جستجو با کمی تأخیر (بعد از ۳۵۰ میلی‌ثانیه مکث در تایپ) خودکار اجرا می‌شود؛ Enter فوری اجرا می‌کند.
    ///   - فیلتر وضعیت (همه / فعال / غیرفعال) روی لیست خوانده‌شده اعمال می‌شود و دوباره از دیتابیس نمی‌خواند.
    ///
    /// کلیدهای میانبر: Esc (پاک کردن جستجو، اگر خالی بود بستن) ، F5 (بروزرسانی) ، Ctrl+N (مشتری جدید) ،
    /// Ctrl+F (رفتن به جستجو) ، Delete (حذف مشتری انتخاب‌شده، فقط وقتی فوکوس روی جدول است).
    /// </summary>
    public partial class CustomerList : Window
    {
        #region Fields

        // وضعیتی که لیست بر اساس آن فیلتر می‌شود
        private enum StatusFilter
        {
            All,
            Active,
            Inactive
        }

        // سرویس مشتری (تمام کار با دیتابیس از طریق همین سرویس انجام می‌شود)
        private readonly CustomerService _customerService = new CustomerService();

        // آیا پنجره برای انتخاب مشتری باز شده است؟
        private readonly bool _selectMode;

        // زمان‌سنج تأخیر جستجو؛ با هر تایپ دوباره شروع می‌شود تا برای هر حرف یک بار از دیتابیس نخوانیم
        private readonly DispatcherTimer _searchTimer = new DispatcherTimer();

        // همه مشتری‌هایی که با متن جستجوی فعلی از دیتابیس خوانده شده‌اند (قبل از فیلتر وضعیت)
        private List<CustomerInfo> _allCustomers = new List<CustomerInfo>();

        // فیلتر وضعیت فعلی
        private StatusFilter _statusFilter = StatusFilter.All;

        // شماره‌ی آخرین درخواست خواندن؛ اگر درخواست قدیمی دیرتر تمام شود، نتیجه‌اش دور ریخته می‌شود
        private int _loadVersion;

        // مشتری انتخاب‌شده در حالت انتخاب (برای فرم فراخواننده)
        public CustomerInfo SelectedCustomer { get; private set; }

        #endregion


        #region Constructor

        /// <summary>
        /// سازنده‌ی بدون ورودی؛ پنجره را در حالت عادی (مدیریت مشتری‌ها) باز می‌کند.
        /// </summary>
        public CustomerList() : this(false)
        {
        }// End Constructor


        /// <summary>
        /// پنجره را در حالت مدیریت (selectMode = false) یا انتخاب مشتری (selectMode = true) آماده می‌کند.
        /// در حالت انتخاب عنوان‌ها عوض می‌شوند، دکمه‌های افزودن/ویرایش/حذف/وضعیت و کارت‌های خلاصه
        /// و فیلتر وضعیت پنهان می‌شوند و دکمه «انتخاب» نمایش داده می‌شود.
        /// همچنین زمان‌سنج تأخیر جستجو تنظیم می‌شود.
        /// </summary>
        public CustomerList(bool selectMode)
        {
            InitializeComponent();
            _selectMode = selectMode;

            _searchTimer.Interval = TimeSpan.FromMilliseconds(350);
            _searchTimer.Tick += SearchTimer_Tick;

            if (_selectMode)
            {
                Title = "انتخاب مشتری";
                txtTitle.Text = "انتخاب مشتری";
                txtSubtitle.Text = "مشتری مورد نظر را انتخاب کنید (فقط مشتری‌های فعال)";

                btnNew.Visibility = Visibility.Collapsed;
                btnEdit.Visibility = Visibility.Collapsed;
                btnDelete.Visibility = Visibility.Collapsed;
                btnStatus.Visibility = Visibility.Collapsed;
                btnSelect.Visibility = Visibility.Visible;

                pnlSummary.Visibility = Visibility.Collapsed;
                pnlFilter.Visibility = Visibility.Collapsed;
            }
        }// End Constructor

        #endregion


        #region Loading

        /// <summary>
        /// مشتری‌ها (با متن جستجوی فعلی) و در حالت عادی تعداد کل/فعال/غیرفعال را در پس‌زمینه از دیتابیس
        /// می‌خواند، سپس لیست و کارت‌ها را پر می‌کند. هنگام خواندن نوار بارگذاری بالای جدول دیده می‌شود.
        /// اگر در حین خواندن درخواست جدیدتری شروع شده باشد (مثلاً کاربر دوباره تایپ کرده)،
        /// نتیجه‌ی درخواست قدیمی نادیده گرفته می‌شود. خطای خواندن با پیام نشان داده می‌شود.
        /// </summary>
        private async Task LoadCustomersAsync()
        {
            int version = ++_loadVersion;
            string searchText = txtSearch.Text;
            bool selectMode = _selectMode;

            prgLoading.Visibility = Visibility.Visible;

            try
            {
                List<CustomerInfo> customers = null;
                int total = 0;
                int active = 0;
                int inactive = 0;

                await Task.Run(() =>
                {
                    customers = selectMode
                        ? _customerService.SearchActive(searchText)
                        : _customerService.Search(searchText);

                    if (!selectMode)
                    {
                        total = _customerService.GetCount();
                        active = _customerService.GetActiveCount();
                        inactive = _customerService.GetInactiveCount();
                    }
                });

                // درخواست جدیدتری شروع شده؛ این نتیجه قدیمی است
                if (version != _loadVersion)
                    return;

                _allCustomers = customers;

                txtTotalCount.Text = total.ToString("N0");
                txtActiveCount.Text = active.ToString("N0");
                txtInactiveCount.Text = inactive.ToString("N0");

                ApplyFilter();
            }
            catch (Exception ex)
            {
                if (version == _loadVersion)
                {
                    CustomMessageBox.Show("خواندن مشتری‌ها انجام نشد:" + Environment.NewLine +
                        ex.GetBaseException().Message, "خطا",
                        CustomMessageType.Error, CustomMessageButtons.OK);
                }
            }
            finally
            {
                if (version == _loadVersion)
                    prgLoading.Visibility = Visibility.Hidden;
            }
        }// End Method


        /// <summary>
        /// فیلتر وضعیت (همه / فعال / غیرفعال) را روی مشتری‌های خوانده‌شده اعمال و در جدول نمایش می‌دهد.
        /// ردیفِ انتخاب‌شده‌ی قبلی (اگر هنوز در لیست باشد) دوباره انتخاب می‌شود تا بعد از بروزرسانی
        /// انتخاب کاربر از بین نرود. تعداد ردیف‌ها، حالت خالی و وضعیت دکمه‌ها هم همین‌جا به‌روز می‌شوند.
        /// </summary>
        private void ApplyFilter()
        {
            CustomerInfo current = gridCustomers.SelectedItem as CustomerInfo;
            int selectedId = current == null ? 0 : current.CustomerId;

            List<CustomerInfo> visible = _allCustomers
                .Where(c => _statusFilter == StatusFilter.All
                         || (_statusFilter == StatusFilter.Active ? c.IsActive : !c.IsActive))
                .ToList();

            gridCustomers.ItemsSource = visible;

            if (selectedId != 0)
                gridCustomers.SelectedItem = visible.FirstOrDefault(c => c.CustomerId == selectedId);

            txtCount.Text = visible.Count.ToString("N0");
            pnlEmpty.Visibility = visible.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

            UpdateButtons();
        }// End Method

        #endregion


        #region Helper Methods

        /// <summary>
        /// فعال یا غیرفعال بودن دکمه‌ها را بر اساس ردیفِ انتخاب‌شده تنظیم می‌کند.
        /// بدون انتخاب، دکمه‌های ویرایش، حذف، وضعیت و انتخاب غیرفعال‌اند.
        /// نوشته و آیکن دکمه‌ی وضعیت هم با وضعیت مشتری عوض می‌شود
        /// (مشتری فعال: «غیرفعال کردن» ، مشتری غیرفعال: «فعال کردن»).
        /// </summary>
        private void UpdateButtons()
        {
            CustomerInfo customer = gridCustomers.SelectedItem as CustomerInfo;
            bool hasSelection = customer != null;

            btnSelect.IsEnabled = hasSelection;
            btnEdit.IsEnabled = hasSelection;
            btnDelete.IsEnabled = hasSelection;
            btnStatus.IsEnabled = hasSelection;

            if (customer != null)
            {
                txtStatusCaption.Text = customer.IsActive ? "غیرفعال کردن" : "فعال کردن";
                iconStatus.Kind = customer.IsActive
                    ? PackIconKind.AccountCancelOutline
                    : PackIconKind.AccountCheckOutline;
            }
        }// End Method


        /// <summary>
        /// فرم افزودن (customer = null) یا ویرایش مشتری را به‌صورت پنجره‌ی مودال باز می‌کند.
        /// اگر کاربر با موفقیت ذخیره کرد، لیست دوباره خوانده می‌شود.
        /// </summary>
        private async Task OpenCustomerFormAsync(CustomerInfo customer)
        {
            AddOrEditCustomer window = customer == null
                ? new AddOrEditCustomer()
                : new AddOrEditCustomer(customer);

            window.Owner = this;

            if (window.ShowDialog() == true)
                await LoadCustomersAsync();
        }// End Method


        /// <summary>
        /// مشتریِ انتخاب‌شده در جدول را در SelectedCustomer می‌گذارد و پنجره را با نتیجه‌ی «تأیید» می‌بندد.
        /// فقط در حالت انتخاب مشتری استفاده می‌شود و اگر ردیفی انتخاب نشده باشد کاری نمی‌کند.
        /// </summary>
        private void SelectCustomer()
        {
            SelectedCustomer = gridCustomers.SelectedItem as CustomerInfo;

            if (SelectedCustomer != null)
                DialogResult = true;
        }// End Method

        #endregion


        #region Event Handlers

        /// <summary>
        /// بعد از باز شدن پنجره اجرا می‌شود؛ لیست مشتری‌ها را می‌خواند و مکان‌نما را در کادر جستجو می‌گذارد.
        /// </summary>
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txtSearch.Focus();
            await LoadCustomersAsync();
        }// End Event


        /// <summary>
        /// هنگام بسته شدن پنجره زمان‌سنج جستجو را متوقف می‌کند تا بعد از بسته شدن پنجره اجرا نشود.
        /// </summary>
        private void Window_Closed(object sender, EventArgs e)
        {
            _searchTimer.Stop();
        }// End Event


        /// <summary>
        /// کلیدهای میانبر پنجره را مدیریت می‌کند:
        /// Esc = پاک کردن متن جستجو (اگر خالی بود، بستن پنجره) ؛ F5 = بروزرسانی ؛
        /// Ctrl+N = مشتری جدید (فقط حالت عادی) ؛ Ctrl+F = رفتن به کادر جستجو ؛
        /// Delete = حذف مشتری انتخاب‌شده، فقط وقتی فوکوس روی جدول است
        /// (تا حذف یک حرف در کادر جستجو به‌اشتباه مشتری را حذف نکند).
        /// </summary>
        private async void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            bool ctrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;

            if (e.Key == Key.Escape)
            {
                e.Handled = true;

                if (txtSearch.Text.Length > 0)
                    txtSearch.Clear();
                else
                    Close();
            }
            else if (e.Key == Key.F5)
            {
                e.Handled = true;
                await LoadCustomersAsync();
            }
            else if (ctrl && e.Key == Key.N && !_selectMode)
            {
                e.Handled = true;
                await OpenCustomerFormAsync(null);
            }
            else if (ctrl && e.Key == Key.F)
            {
                e.Handled = true;
                txtSearch.Focus();
                txtSearch.SelectAll();
            }
            else if (e.Key == Key.Delete && !_selectMode && gridCustomers.IsKeyboardFocusWithin && btnDelete.IsEnabled)
            {
                e.Handled = true;
                btnDelete_Click(sender, e);
            }
        }// End Event


        /// <summary>
        /// با هر تغییر متن جستجو زمان‌سنج را دوباره شروع می‌کند؛ جستجو بعد از ۳۵۰ میلی‌ثانیه مکث در تایپ
        /// اجرا می‌شود (نه با هر حرف).
        /// </summary>
        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            _searchTimer.Stop();
            _searchTimer.Start();
        }// End Event


        /// <summary>
        /// وقتی مهلت تایپ تمام شد، زمان‌سنج را می‌ایستاند و لیست را با متن جستجوی فعلی دوباره می‌خواند.
        /// </summary>
        private async void SearchTimer_Tick(object sender, EventArgs e)
        {
            _searchTimer.Stop();
            await LoadCustomersAsync();
        }// End Event


        /// <summary>
        /// با فشردن Enter در کادر جستجو بدون منتظر ماندن برای زمان‌سنج، فوراً جستجو را اجرا می‌کند.
        /// </summary>
        private async void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter)
                return;

            _searchTimer.Stop();
            await LoadCustomersAsync();
        }// End Event


        /// <summary>
        /// متن جستجو را پاک می‌کند و مکان‌نما را به کادر جستجو برمی‌گرداند
        /// (خالی شدن متن خودش جستجوی جدید را از طریق زمان‌سنج اجرا می‌کند).
        /// </summary>
        private void btnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            txtSearch.Focus();
        }// End Event


        /// <summary>
        /// لیست و کارت‌های خلاصه را با همان متن جستجوی فعلی دوباره از دیتابیس می‌خواند.
        /// </summary>
        private async void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            await LoadCustomersAsync();
        }// End Event


        /// <summary>
        /// وقتی کاربر یکی از چیپ‌های فیلتر وضعیت (همه / فعال / غیرفعال) را می‌زند،
        /// فیلتر را عوض می‌کند و روی لیست خوانده‌شده اعمال می‌کند (بدون خواندن دوباره از دیتابیس).
        /// </summary>
        private void rbFilter_Click(object sender, RoutedEventArgs e)
        {
            if (sender == rbActive)
                _statusFilter = StatusFilter.Active;
            else if (sender == rbInactive)
                _statusFilter = StatusFilter.Inactive;
            else
                _statusFilter = StatusFilter.All;

            ApplyFilter();
        }// End Event


        /// <summary>
        /// فرم ثبت مشتری جدید را باز می‌کند.
        /// </summary>
        private async void btnNew_Click(object sender, RoutedEventArgs e)
        {
            await OpenCustomerFormAsync(null);
        }// End Event


        /// <summary>
        /// فرم ویرایش مشتری انتخاب‌شده را باز می‌کند؛ بدون ردیف انتخاب‌شده کاری نمی‌کند.
        /// </summary>
        private async void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            CustomerInfo customer = gridCustomers.SelectedItem as CustomerInfo;

            if (customer != null)
                await OpenCustomerFormAsync(customer);
        }// End Event


        /// <summary>
        /// دابل‌کلیک روی یک ردیف: در حالت انتخاب، مشتری را برمی‌گرداند و در حالت عادی فرم ویرایش را باز می‌کند.
        /// دابل‌کلیک روی سرستون‌ها یا فضای خالی جدول نادیده گرفته می‌شود.
        /// </summary>
        private async void gridCustomers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DataGridRow row = ItemsControl.ContainerFromElement(
                gridCustomers, e.OriginalSource as DependencyObject) as DataGridRow;

            if (row == null)
                return;

            gridCustomers.SelectedItem = row.Item;

            if (_selectMode)
                SelectCustomer();
            else
                await OpenCustomerFormAsync(row.Item as CustomerInfo);
        }// End Event


        /// <summary>
        /// با تغییر ردیفِ انتخاب‌شده، دکمه‌ها (و نوشته‌ی دکمه‌ی فعال/غیرفعال) را به‌روز می‌کند.
        /// </summary>
        private void gridCustomers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateButtons();
        }// End Event


        /// <summary>
        /// دکمه‌ی «انتخاب» (حالت انتخاب مشتری): مشتریِ انتخاب‌شده را به فرم فراخواننده برمی‌گرداند.
        /// </summary>
        private void btnSelect_Click(object sender, RoutedEventArgs e)
        {
            SelectCustomer();
        }// End Event


        /// <summary>
        /// وضعیت فعال/غیرفعال مشتری انتخاب‌شده را بعد از تأیید کاربر برعکس می‌کند و لیست را دوباره می‌خواند.
        /// تغییر وضعیت در پس‌زمینه انجام می‌شود؛ خطای احتمالی با پیام نشان داده می‌شود.
        /// </summary>
        private async void btnStatus_Click(object sender, RoutedEventArgs e)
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
                int customerId = customer.CustomerId;
                bool newStatus = !customer.IsActive;

                await Task.Run(() => _customerService.UpdateStatus(customerId, newStatus));
                await LoadCustomersAsync();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("تغییر وضعیت انجام نشد:" + Environment.NewLine +
                    ex.GetBaseException().Message, "خطا",
                    CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Event


        /// <summary>
        /// مشتری انتخاب‌شده را بعد از تأیید کاربر حذف می‌کند.
        /// قانون حذف در CustomerService است: مشتری‌ای که لایسنس یا پیام دارد حذف نمی‌شود
        /// و دلیلش (که سرویس برمی‌گرداند) در یک پیام هشدار نشان داده می‌شود.
        /// بعد از حذف موفق، لیست دوباره خوانده می‌شود.
        /// </summary>
        private async void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            CustomerInfo customer = gridCustomers.SelectedItem as CustomerInfo;

            if (customer == null)
                return;

            MessageBoxResult answer = CustomMessageBox.Show(
                "آیا از حذف مشتری «" + customer.FullName + "» مطمئن هستید؟" +
                Environment.NewLine + "این عملیات قابل بازگشت نیست.",
                "تأیید حذف", CustomMessageType.Question, CustomMessageButtons.YesNo);

            if (answer != MessageBoxResult.Yes)
                return;

            try
            {
                int customerId = customer.CustomerId;
                string error = await Task.Run(() => _customerService.Delete(customerId));

                if (error != null)
                {
                    CustomMessageBox.Show(error, "امکان حذف وجود ندارد",
                        CustomMessageType.Warning, CustomMessageButtons.OK);
                    return;
                }

                await LoadCustomersAsync();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("حذف مشتری انجام نشد:" + Environment.NewLine +
                    ex.GetBaseException().Message, "خطا",
                    CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Event


        /// <summary>
        /// پنجره را می‌بندد (در حالت انتخاب، بدون انتخاب مشتری).
        /// </summary>
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }// End Event

        #endregion

    }// A.End Class
}