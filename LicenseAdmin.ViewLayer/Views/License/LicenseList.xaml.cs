// System
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.ViewLayer.Container;
using LicenseAdmin.ViewLayer.Views.Device;
using LicenseAdmin.ViewLayer.Views.Feature;
using MaterialDesignThemes.Wpf;

namespace LicenseAdmin.ViewLayer.Views.License
{
    /// <summary>
    /// فهرست لایسنس‌ها (طراحی Material Design ، هم‌سبک CustomerList). از MainWindow با ShowDialog باز می‌شود.
    ///
    /// کارهایی که از اینجا انجام می‌شود:
    ///   - جستجو در سریال، کد مشتری، شماره بسته و نام مشتری (خودکار بعد از مکث در تایپ؛ Enter فوری).
    ///   - فیلتر وضعیت با چیپ‌ها: همه / قابل استفاده / قفل‌شده / منقضی / پشتیبانی تمام‌شده.
    ///   - «لایسنس جدید» و «ویرایش» (یا دابل‌کلیک روی ردیف): فرم AddOrEditLicense.
    ///   - «کپی سریال»: سریال لایسنس انتخاب‌شده را برای دادن به مشتری در کلیپ‌بورد می‌گذارد.
    ///   - «دستگاه‌ها» ، «افزونه‌ها» (فقط با دسترسی feature.manage) و «تاریخچه»: پنجره‌های وابسته به لایسنس.
    ///   - «قفل/فعال کردن»: وضعیت لایسنس را بعد از تأیید عوض می‌کند؛ لایسنس قفل‌شده در چک بعدیِ
    ///     نرم‌افزار حسابداری دیگر باز نمی‌شود.
    ///   - «حذف»: لایسنس را با دستگاه‌ها، تاریخچه و تنظیماتش برای همیشه پاک می‌کند (بعد از تأیید).
    ///
    /// ظاهر (هم‌سبک AddOrEditLicense): جهت خود پنجره چپ‌به‌راست است ولی محتوای داخل آن راست‌به‌چپ.
    /// همه‌ی دکمه‌ها (جدید ، ویرایش ، کپی ، دستگاه‌ها ، افزونه‌ها ، تاریخچه ، قفل ، حذف ، بروزرسانی ، خروج)
    /// در یک ردیف بالای صفحه‌اند؛ جستجو و فیلتر وضعیت بالای جدول هستند و کارت‌های خلاصه پایین صفحه.
    /// خواندن لیست در پس‌زمینه انجام می‌شود تا پنجره قفل نکند.
    /// تاریخ‌ها در دیتابیس میلادی‌اند و LicenseService آن‌ها را شمسی تحویل می‌دهد.
    ///
    /// کلیدهای میانبر: Esc (پاک کردن جستجو، اگر خالی بود بستن) ، F5 (بروزرسانی) ، Ctrl+N (لایسنس جدید) ،
    /// Ctrl+F (رفتن به جستجو) ، Delete (حذف لایسنس انتخاب‌شده، فقط وقتی فوکوس روی جدول است).
    /// </summary>
    public partial class LicenseList : Window
    {
        #region Fields

        // وضعیتی که لیست بر اساس آن فیلتر می‌شود
        private enum StatusFilter
        {
            All,
            Usable,
            Locked,
            Expired,
            SupportExpired
        }

        // سرویس لایسنس (تمام کار با دیتابیس از طریق همین سرویس انجام می‌شود)
        private readonly LicenseService _licenseService = new LicenseService();

        // زمان‌سنج تأخیر جستجو؛ با هر تایپ دوباره شروع می‌شود تا برای هر حرف یک بار از دیتابیس نخوانیم
        private readonly DispatcherTimer _searchTimer = new DispatcherTimer();

        // همه لایسنس‌هایی که با متن جستجوی فعلی از دیتابیس خوانده شده‌اند (قبل از فیلتر وضعیت)
        private List<LicenseInfo> _allLicenses = new List<LicenseInfo>();

        // فیلتر وضعیت فعلی
        private StatusFilter _statusFilter = StatusFilter.All;

        // شماره‌ی آخرین درخواست خواندن؛ اگر درخواست قدیمی دیرتر تمام شود، نتیجه‌اش دور ریخته می‌شود
        private int _loadVersion;

        #endregion


        #region Constructor

        /// <summary>
        /// پنجره را می‌سازد: دکمه «افزونه‌ها» را فقط برای کسی که دسترسی «feature.manage» دارد نشان می‌دهد
        /// و زمان‌سنج تأخیر جستجو را تنظیم می‌کند. خواندن لیست بعد از باز شدن پنجره (Window_Loaded) انجام می‌شود.
        /// </summary>
        public LicenseList()
        {
            InitializeComponent();

            btnFeatures.Visibility = AuthenticationService.HasPermission("feature.manage")
                ? Visibility.Visible
                : Visibility.Collapsed;

            _searchTimer.Interval = TimeSpan.FromMilliseconds(350);
            _searchTimer.Tick += SearchTimer_Tick;
        }// End Constructor

        #endregion


        #region Loading

        /// <summary>
        /// لایسنس‌ها (با متن جستجوی فعلی) و تعدادهای کارت‌های بالای لیست را در پس‌زمینه از دیتابیس می‌خواند،
        /// سپس کارت‌ها و جدول را پر می‌کند. هنگام خواندن نوار بارگذاری دیده می‌شود و آیکن بروزرسانی می‌چرخد.
        /// اگر در حین خواندن درخواست جدیدتری شروع شده باشد (مثلاً کاربر دوباره تایپ کرده)،
        /// نتیجه‌ی درخواست قدیمی نادیده گرفته می‌شود. خطای خواندن با پیام نشان داده می‌شود.
        /// </summary>
        private async Task LoadLicensesAsync()
        {
            int version = ++_loadVersion;
            string searchText = txtSearch.Text;

            SetLoading(true);

            try
            {
                List<LicenseInfo> licenses = null;
                int total = 0;
                int active = 0;
                int locked = 0;
                int supportExpired = 0;

                await Task.Run(() =>
                {
                    licenses = _licenseService.Search(searchText);
                    total = _licenseService.GetCount();
                    active = _licenseService.GetActiveCount();
                    locked = _licenseService.GetInactiveCount();
                    supportExpired = _licenseService.GetExpiredSupportCount();
                });

                // درخواست جدیدتری شروع شده؛ این نتیجه قدیمی است
                if (version != _loadVersion)
                    return;

                _allLicenses = licenses;

                txtTotalCount.Text = total.ToString("N0");
                txtActiveCount.Text = active.ToString("N0");
                txtLockedCount.Text = locked.ToString("N0");
                txtSupportExpiredCount.Text = supportExpired.ToString("N0");

                ApplyFilter();
            }
            catch (Exception ex)
            {
                if (version == _loadVersion)
                {
                    CustomMessageBox.Show("خواندن لایسنس‌ها انجام نشد:" + Environment.NewLine +
                        ex.GetBaseException().Message, "خطا",
                        CustomMessageType.Error, CustomMessageButtons.OK);
                }
            }
            finally
            {
                if (version == _loadVersion)
                    SetLoading(false);
            }
        }// End Method


        /// <summary>
        /// فیلتر وضعیت (همه / قابل استفاده / قفل‌شده / منقضی / پشتیبانی تمام‌شده) را روی لایسنس‌های خوانده‌شده
        /// اعمال و در جدول نمایش می‌دهد. ردیفِ انتخاب‌شده‌ی قبلی (اگر هنوز در لیست باشد) دوباره انتخاب می‌شود
        /// تا بعد از بروزرسانی انتخاب کاربر از بین نرود. تعداد ردیف‌ها، حالت خالی و دکمه‌ها هم همین‌جا به‌روز می‌شوند.
        /// </summary>
        private void ApplyFilter()
        {
            LicenseInfo current = gridLicenses.SelectedItem as LicenseInfo;
            int selectedId = current == null ? 0 : current.LicenseId;

            List<LicenseInfo> visible = _allLicenses.Where(l =>
            {
                switch (_statusFilter)
                {
                    case StatusFilter.Usable: return l.IsUsable;
                    case StatusFilter.Locked: return !l.IsActive;
                    case StatusFilter.Expired: return l.IsExpired;
                    case StatusFilter.SupportExpired: return l.IsSupportExpired;
                    default: return true;
                }
            }).ToList();

            gridLicenses.ItemsSource = visible;

            if (selectedId != 0)
                gridLicenses.SelectedItem = visible.FirstOrDefault(l => l.LicenseId == selectedId);

            txtCount.Text = visible.Count.ToString("N0");
            pnlEmpty.Visibility = visible.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

            UpdateButtons();
        }// End Method

        #endregion


        #region Helper Methods

        /// <summary>
        /// حالت «در حال خواندن» را نشان می‌دهد یا برمی‌دارد: نوار بارگذاری بالای جدول دیده می‌شود،
        /// آیکن دکمه‌ی بروزرسانی می‌چرخد و تا پایان خواندن دکمه غیرفعال می‌ماند (تا پشت‌سرهم زده نشود).
        /// </summary>
        private void SetLoading(bool isLoading)
        {
            prgLoading.Visibility = isLoading ? Visibility.Visible : Visibility.Hidden;
            btnRefresh.IsEnabled = !isLoading;

            RotateTransform rotate = (RotateTransform)iconRefresh.RenderTransform;

            if (isLoading)
            {
                DoubleAnimation spin = new DoubleAnimation(0, 360, new Duration(TimeSpan.FromSeconds(0.9)));
                spin.RepeatBehavior = RepeatBehavior.Forever;
                rotate.BeginAnimation(RotateTransform.AngleProperty, spin);
            }
            else
            {
                rotate.BeginAnimation(RotateTransform.AngleProperty, null);
            }
        }// End Method


        /// <summary>
        /// فعال یا غیرفعال بودن دکمه‌های عملیات را بر اساس ردیفِ انتخاب‌شده تنظیم می‌کند
        /// (بدون ردیف انتخاب‌شده همه‌ی آن‌ها غیرفعال‌اند). نوشته و آیکن دکمه‌ی وضعیت هم با وضعیت لایسنس عوض می‌شود
        /// (لایسنس فعال: «قفل کردن» ، لایسنس قفل‌شده: «فعال کردن»).
        /// </summary>
        private void UpdateButtons()
        {
            LicenseInfo license = gridLicenses.SelectedItem as LicenseInfo;
            bool hasSelection = license != null;

            btnEdit.IsEnabled = hasSelection;
            btnCopy.IsEnabled = hasSelection;
            btnDevices.IsEnabled = hasSelection;
            btnFeatures.IsEnabled = hasSelection;
            btnHistory.IsEnabled = hasSelection;
            btnStatus.IsEnabled = hasSelection;
            btnDelete.IsEnabled = hasSelection;

            if (license != null)
            {
                txtStatusCaption.Text = license.IsActive ? "قفل کردن" : "فعال کردن";
                iconStatus.Kind = license.IsActive ? PackIconKind.LockOutline : PackIconKind.LockOpenOutline;
            }
        }// End Method


        /// <summary>
        /// فرم افزودن (license = null) یا ویرایش لایسنس را به‌صورت پنجره‌ی مودال باز می‌کند.
        /// اگر کاربر با موفقیت ذخیره کرد، لیست دوباره خوانده می‌شود.
        /// </summary>
        private async Task OpenLicenseFormAsync(LicenseInfo license)
        {
            AddOrEditLicense window = license == null
                ? new AddOrEditLicense()
                : new AddOrEditLicense(license);

            window.Owner = this;

            if (window.ShowDialog() == true)
                await LoadLicensesAsync();
        }// End Method

        #endregion


        #region Event Handlers

        /// <summary>
        /// بعد از باز شدن پنجره اجرا می‌شود؛ لیست لایسنس‌ها را می‌خواند و مکان‌نما را در کادر جستجو می‌گذارد.
        /// </summary>
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txtSearch.Focus();
            await LoadLicensesAsync();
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
        /// Esc = پاک کردن متن جستجو (اگر خالی بود، بستن پنجره) ؛ F5 = بروزرسانی ؛ Ctrl+N = لایسنس جدید ؛
        /// Ctrl+F = رفتن به کادر جستجو ؛ Delete = حذف لایسنس انتخاب‌شده، فقط وقتی فوکوس روی جدول است
        /// (تا حذف یک حرف در کادر جستجو به‌اشتباه لایسنس را حذف نکند؛ خود حذف هم تأیید می‌گیرد).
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
                await LoadLicensesAsync();
            }
            else if (ctrl && e.Key == Key.N)
            {
                e.Handled = true;
                await OpenLicenseFormAsync(null);
            }
            else if (ctrl && e.Key == Key.F)
            {
                e.Handled = true;
                txtSearch.Focus();
                txtSearch.SelectAll();
            }
            else if (e.Key == Key.Delete && gridLicenses.IsKeyboardFocusWithin && btnDelete.IsEnabled)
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
            await LoadLicensesAsync();
        }// End Event


        /// <summary>
        /// با فشردن Enter در کادر جستجو بدون منتظر ماندن برای زمان‌سنج، فوراً جستجو را اجرا می‌کند.
        /// </summary>
        private async void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter)
                return;

            _searchTimer.Stop();
            await LoadLicensesAsync();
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
            await LoadLicensesAsync();
        }// End Event


        /// <summary>
        /// وقتی کاربر یکی از چیپ‌های فیلتر وضعیت را می‌زند، فیلتر را عوض می‌کند و روی لیست خوانده‌شده
        /// اعمال می‌کند (بدون خواندن دوباره از دیتابیس).
        /// </summary>
        private void rbFilter_Click(object sender, RoutedEventArgs e)
        {
            if (sender == rbUsable)
                _statusFilter = StatusFilter.Usable;
            else if (sender == rbLocked)
                _statusFilter = StatusFilter.Locked;
            else if (sender == rbExpired)
                _statusFilter = StatusFilter.Expired;
            else if (sender == rbSupportExpired)
                _statusFilter = StatusFilter.SupportExpired;
            else
                _statusFilter = StatusFilter.All;

            ApplyFilter();
        }// End Event


        /// <summary>
        /// فرم ثبت لایسنس جدید را باز می‌کند.
        /// </summary>
        private async void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            await OpenLicenseFormAsync(null);
        }// End Event


        /// <summary>
        /// فرم ویرایش لایسنس انتخاب‌شده را باز می‌کند؛ بدون ردیف انتخاب‌شده کاری نمی‌کند.
        /// </summary>
        private async void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            LicenseInfo license = gridLicenses.SelectedItem as LicenseInfo;

            if (license != null)
                await OpenLicenseFormAsync(license);
        }// End Event


        /// <summary>
        /// دابل‌کلیک روی یک ردیف، فرم ویرایش آن لایسنس را باز می‌کند.
        /// دابل‌کلیک روی سرستون‌ها یا فضای خالی جدول نادیده گرفته می‌شود.
        /// </summary>
        private async void gridLicenses_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DataGridRow row = ItemsControl.ContainerFromElement(
                gridLicenses, e.OriginalSource as DependencyObject) as DataGridRow;

            if (row == null)
                return;

            gridLicenses.SelectedItem = row.Item;
            await OpenLicenseFormAsync(row.Item as LicenseInfo);
        }// End Event


        /// <summary>
        /// با تغییر ردیفِ انتخاب‌شده، دکمه‌ها (و نوشته‌ی دکمه‌ی قفل/فعال) را به‌روز می‌کند.
        /// </summary>
        private void gridLicenses_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateButtons();
        }// End Event


        /// <summary>
        /// سریال لایسنس انتخاب‌شده را در کلیپ‌بورد می‌گذارد. برای اینکه کاربر بداند کپی شد،
        /// نوشته‌ی دکمه حدود یک ثانیه و نیم «کپی شد» می‌شود و بعد به حالت اول برمی‌گردد.
        /// اگر برنامه‌ی دیگری کلیپ‌بورد را گرفته باشد، پیام خطا نشان داده می‌شود.
        /// </summary>
        private async void btnCopy_Click(object sender, RoutedEventArgs e)
        {
            LicenseInfo license = gridLicenses.SelectedItem as LicenseInfo;

            if (license == null)
                return;

            try
            {
                Clipboard.SetText(license.LicenseKey);
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("کپی انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
                return;
            }

            txtCopyCaption.Text = "کپی شد";
            iconCopy.Kind = PackIconKind.Check;

            await Task.Delay(1500);

            txtCopyCaption.Text = "کپی سریال";
            iconCopy.Kind = PackIconKind.ContentCopy;
        }// End Event


        /// <summary>
        /// پنجره‌ی دستگاه‌های لایسنس انتخاب‌شده را باز می‌کند (دیدن و غیرفعال/فعال کردن دستگاه‌ها).
        /// </summary>
        private void btnDevices_Click(object sender, RoutedEventArgs e)
        {
            LicenseInfo license = gridLicenses.SelectedItem as LicenseInfo;

            if (license == null)
                return;

            DeviceList window = new DeviceList(license);
            window.Owner = this;
            window.ShowDialog();
        }// End Event


        /// <summary>
        /// پنجره‌ی افزونه‌های لایسنس انتخاب‌شده را باز می‌کند (فقط برای کسی که دسترسی «افزونه‌ها» دارد دیده می‌شود).
        /// </summary>
        private void btnFeatures_Click(object sender, RoutedEventArgs e)
        {
            LicenseInfo license = gridLicenses.SelectedItem as LicenseInfo;

            if (license == null)
                return;

            LicenseFeatureList window = new LicenseFeatureList(license);
            window.Owner = this;
            window.ShowDialog();
        }// End Event


        /// <summary>
        /// پنجره‌ی تاریخچه‌ی فعال‌سازی و لاگ اتصال لایسنس انتخاب‌شده را باز می‌کند.
        /// </summary>
        private void btnHistory_Click(object sender, RoutedEventArgs e)
        {
            LicenseInfo license = gridLicenses.SelectedItem as LicenseInfo;

            if (license == null)
                return;

            LicenseHistory window = new LicenseHistory(license);
            window.Owner = this;
            window.ShowDialog();
        }// End Event


        /// <summary>
        /// لایسنس انتخاب‌شده را بعد از تأیید کاربر قفل یا دوباره فعال می‌کند و لیست را دوباره می‌خواند.
        /// پیام تأیید برای قفل کردن هشدار می‌دهد که نرم‌افزار مشتری در چک بعدی دیگر باز نمی‌شود.
        /// تغییر وضعیت در پس‌زمینه انجام می‌شود؛ خطای احتمالی با پیام نشان داده می‌شود.
        /// </summary>
        private async void btnStatus_Click(object sender, RoutedEventArgs e)
        {
            LicenseInfo license = gridLicenses.SelectedItem as LicenseInfo;

            if (license == null)
                return;

            string question = license.IsActive
                ? "لایسنس «" + license.CustomerName + "» قفل شود؟ نرم‌افزار مشتری در چک بعدی دیگر باز نمی‌شود."
                : "لایسنس «" + license.CustomerName + "» دوباره فعال شود؟";

            MessageBoxResult answer = CustomMessageBox.Show(question, "تأیید",
                CustomMessageType.Question, CustomMessageButtons.YesNo);

            if (answer != MessageBoxResult.Yes)
                return;

            try
            {
                int licenseId = license.LicenseId;
                bool newStatus = !license.IsActive;

                await Task.Run(() => _licenseService.UpdateStatus(licenseId, newStatus));
                await LoadLicensesAsync();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("تغییر وضعیت انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Event


        /// <summary>
        /// لایسنس انتخاب‌شده را بعد از تأیید کاربر برای همیشه حذف می‌کند؛ دستگاه‌ها، تاریخچه، لاگ اتصال،
        /// افزونه‌ها و تنظیمات اختصاصی آن هم پاک می‌شوند (همه در یک تراکنش) و قابل بازگشت نیست.
        /// بعد از حذف، لیست دوباره خوانده می‌شود.
        /// </summary>
        private async void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            LicenseInfo license = gridLicenses.SelectedItem as LicenseInfo;

            if (license == null)
                return;

            string question = "لایسنس «" + license.CustomerName + "» با همهٔ دستگاه‌ها، تاریخچه و تنظیمات آن برای همیشه حذف می‌شود و قابل بازگشت نیست."
                + Environment.NewLine + Environment.NewLine + "ادامه می‌دهید؟";

            MessageBoxResult answer = CustomMessageBox.Show(question, "حذف لایسنس",
                CustomMessageType.Warning, CustomMessageButtons.YesNo);

            if (answer != MessageBoxResult.Yes)
                return;

            try
            {
                int licenseId = license.LicenseId;

                await Task.Run(() => _licenseService.Delete(licenseId));
                await LoadLicensesAsync();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("حذف لایسنس انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Event


        /// <summary>
        /// پنجره را می‌بندد.
        /// </summary>
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }// End Event

        #endregion

    }// A.End Class
}