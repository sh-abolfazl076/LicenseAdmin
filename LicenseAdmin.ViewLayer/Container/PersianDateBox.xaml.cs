// System
using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
// Internal
using LicenseAdmin.BusinessLayer.Utilities;

namespace LicenseAdmin.ViewLayer.Container
{
    /// <summary>
    /// کادر تاریخ با تقویم شمسی (جای PersianDateBox خالی قبلی؛ همان فایل‌ها، فقط محتوا عوض شده است).
    ///
    /// مقدار (SelectedDate) همیشه تاریخ میلادی است و همین در دیتابیس ذخیره می‌شود؛
    /// کاربر فقط تاریخ شمسی می‌بیند و تایپ می‌کند. با IsPersian = false همین کنترل میلادی نشان می‌دهد.
    ///
    /// کارها:
    ///   - تایپ: فقط رقم (فارسی و عربی هم قبول است) و جداکننده‌ها خودکار گذاشته می‌شوند (14050924 ← 1405/09/24).
    ///     با Enter یا خروج از کادر تاریخ خوانده می‌شود؛ متن نادرست به مقدار قبلی برمی‌گردد.
    ///   - تقویم: سه نما (روزها ، ماه‌ها ، سال‌ها). روی نام ماه یا سال بزنید تا نمای آن باز شود.
    ///   - دکمه‌های «امروز» و «پاک کردن» ؛ جمعه‌ها قرمز هستند و هفته از شنبه شروع می‌شود.
    ///
    /// استفاده: SelectedDate (خواندن و نوشتن) و رویداد SelectedDateChanged.
    /// </summary>
    public partial class PersianDateBox : UserControl
    {
        #region Fields

        // نمای باز تقویم
        private enum ViewMode
        {
            Days,
            Months,
            Years
        }

        // بازهٔ سال‌هایی که تقویم نشان می‌دهد (جلوی سال‌های بی‌معنی و خطای محدودهٔ تقویم را می‌گیرد)
        private const int MinYear = 1000;
        private const int MaxYear = 9000;

        // اگر تقویم تازه بسته شده باشد، همان کلیک روی دکمهٔ تقویم دوباره آن را باز نمی‌کند (کلیک دوم = بستن)
        private const int ReopenGuardMs = 300;

        private static readonly string[] PersianMonthNames =
        {
            "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور",
            "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند"
        };

        private static readonly string[] GregorianMonthNames =
        {
            "ژانویه", "فوریه", "مارس", "آوریل", "مه", "ژوئن",
            "ژوئیه", "اوت", "سپتامبر", "اکتبر", "نوامبر", "دسامبر"
        };

        // نام روزهای هفته از شنبه
        private static readonly string[] WeekNames = { "ش", "ی", "د", "س", "چ", "پ", "ج" };

        private System.Globalization.Calendar _calendar = new PersianCalendar();
        private ViewMode _view = ViewMode.Days;

        // ماه و سالی که تقویم الان نشان می‌دهد و اولین سال صفحهٔ سال‌ها
        private int _viewYear;
        private int _viewMonth;
        private int _yearPageStart;

        // وقتی خود کد متن کادر را عوض می‌کند، رویداد تغییر متن نباید کاری بکند
        private bool _isTextUpdating;
        private DateTime _closedAt = DateTime.MinValue;

        #endregion


        #region Properties

        // تاریخ انتخاب‌شده (میلادی). خالی = تاریخی انتخاب نشده
        public static readonly DependencyProperty SelectedDateProperty =
            DependencyProperty.Register(
                "SelectedDate",
                typeof(DateTime?),
                typeof(PersianDateBox),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedDateChanged));

        // true = تاریخ شمسی (پیش‌فرض) ، false = میلادی
        public static readonly DependencyProperty IsPersianProperty =
            DependencyProperty.Register(
                "IsPersian",
                typeof(bool),
                typeof(PersianDateBox),
                new PropertyMetadata(true, OnIsPersianChanged));

        // رویداد تغییر تاریخ (با تایپ ، انتخاب از تقویم ، «امروز» یا «پاک کردن»)
        public static readonly RoutedEvent SelectedDateChangedEvent =
            EventManager.RegisterRoutedEvent(
                "SelectedDateChanged",
                RoutingStrategy.Bubble,
                typeof(RoutedEventHandler),
                typeof(PersianDateBox));

        public DateTime? SelectedDate
        {
            get { return (DateTime?)GetValue(SelectedDateProperty); }
            set { SetValue(SelectedDateProperty, value); }
        }// End Property

        public bool IsPersian
        {
            get { return (bool)GetValue(IsPersianProperty); }
            set { SetValue(IsPersianProperty, value); }
        }// End Property

        public event RoutedEventHandler SelectedDateChanged
        {
            add { AddHandler(SelectedDateChangedEvent, value); }
            remove { RemoveHandler(SelectedDateChangedEvent, value); }
        }// End Event

        #endregion


        #region Constructor

        public PersianDateBox()
        {
            InitializeComponent();

            popCalendar.Closed += (s, e) => _closedAt = DateTime.Now;

            BuildWeekNames();
            UpdateText();
        }// End Constructor

        #endregion


        #region Property Changed

        // مقدار تازه در کادر نوشته می‌شود و رویداد برای فرم فرستاده می‌شود
        private static void OnSelectedDateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            PersianDateBox box = (PersianDateBox)d;

            box.UpdateText();
            box.RaiseEvent(new RoutedEventArgs(SelectedDateChangedEvent, box));
        }// End Event

        // با عوض شدن شمسی/میلادی تقویم و متن کادر دوباره ساخته می‌شود
        private static void OnIsPersianChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            PersianDateBox box = (PersianDateBox)d;

            box._calendar = box.IsPersian ? (System.Globalization.Calendar)new PersianCalendar() : new GregorianCalendar();
            box.UpdateText();
        }// End Event

        #endregion


        #region Text Box

        // متن کادر را از SelectedDate می‌سازد (و نمونهٔ راهنما را هم به‌روز می‌کند)
        private void UpdateText()
        {
            _isTextUpdating = true;
            txtDate.Text = SelectedDate.HasValue ? FormatDate(SelectedDate.Value) : string.Empty;
            _isTextUpdating = false;

            txtHint.Text = "مثلاً " + FormatDate(DateTime.Today);
            txtHint.Visibility = txtDate.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        }// End Method

        // هنگام تایپ فقط رقم نگه داشته می‌شود و / خودکار گذاشته می‌شود
        private void txtDate_TextChanged(object sender, TextChangedEventArgs e)
        {
            txtHint.Visibility = txtDate.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;

            if (_isTextUpdating)
                return;

            string digits = new string(ToLatinDigits(txtDate.Text).Where(char.IsDigit).Take(8).ToArray());
            string formatted = digits;

            if (digits.Length > 6)
                formatted = digits.Substring(0, 4) + "/" + digits.Substring(4, 2) + "/" + digits.Substring(6);
            else if (digits.Length > 4)
                formatted = digits.Substring(0, 4) + "/" + digits.Substring(4);

            if (formatted == txtDate.Text)
                return;

            _isTextUpdating = true;
            txtDate.Text = formatted;
            txtDate.CaretIndex = formatted.Length;
            _isTextUpdating = false;
        }// End Event

        // با خروج از کادر تاریخ خوانده می‌شود
        private void txtDate_LostFocus(object sender, RoutedEventArgs e)
        {
            CommitText();
        }// End Event

        // Enter تاریخ را می‌خواند (پنجره را ذخیره نمی‌کند) و Esc متن را به مقدار قبلی برمی‌گرداند
        private void txtDate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                CommitText();
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                UpdateText();
                e.Handled = true;
            }
        }// End Event

        // متن کادر را به تاریخ تبدیل می‌کند؛ خالی = پاک شدن تاریخ ، نادرست = برگشت به مقدار قبلی
        private void CommitText()
        {
            string text = txtDate.Text.Trim();

            if (text.Length == 0)
            {
                SelectedDate = null;
                return;
            }

            DateTime parsed;

            if (TryParseText(text, out parsed))
                SelectedDate = parsed.Date;

            UpdateText();
        }// End Method

        #endregion


        #region Calendar

        // دکمهٔ تقویم: باز می‌کند (اگر باز بود می‌بندد)
        private void btnOpen_Click(object sender, RoutedEventArgs e)
        {
            if (popCalendar.IsOpen)
            {
                popCalendar.IsOpen = false;
                return;
            }

            if ((DateTime.Now - _closedAt).TotalMilliseconds < ReopenGuardMs)
                return;

            // تقویم روی ماه تاریخ انتخاب‌شده باز می‌شود (یا ماه امروز)
            SetViewDate(SelectedDate ?? DateTime.Today);
            _view = ViewMode.Days;
            BuildView();

            popCalendar.IsOpen = true;
        }// End Event

        // پیکان‌ها: یک ماه (روزها) ، یک سال (ماه‌ها) یا ۱۲ سال (سال‌ها)
        private void btnStep_Click(object sender, RoutedEventArgs e)
        {
            int step = int.Parse((string)((Button)sender).Tag, CultureInfo.InvariantCulture);

            if (_view == ViewMode.Days)
            {
                _viewMonth += step;

                if (_viewMonth < 1)
                {
                    _viewMonth = 12;
                    _viewYear--;
                }
                else if (_viewMonth > 12)
                {
                    _viewMonth = 1;
                    _viewYear++;
                }
            }
            else if (_view == ViewMode.Months)
            {
                _viewYear += step;
            }
            else
            {
                _yearPageStart += step * 12;
            }

            _viewYear = Math.Max(MinYear, Math.Min(MaxYear, _viewYear));
            _yearPageStart = Math.Max(MinYear, Math.Min(MaxYear - 11, _yearPageStart));

            BuildView();
        }// End Event

        // روی نام ماه یا سال: نمای ماه‌ها یا سال‌ها باز می‌شود
        private void btnTitle_Click(object sender, RoutedEventArgs e)
        {
            if ((string)((Button)sender).Tag == "Months")
            {
                _view = ViewMode.Months;
            }
            else
            {
                _view = ViewMode.Years;
                _yearPageStart = Math.Max(MinYear, Math.Min(MaxYear - 11, _viewYear - 4));
            }

            BuildView();
        }// End Event

        // یک روز انتخاب شد
        private void day_Click(object sender, RoutedEventArgs e)
        {
            SelectedDate = ((DateTime)((Button)sender).Tag).Date;
            popCalendar.IsOpen = false;
        }// End Event

        // یک ماه انتخاب شد ؛ دوباره نمای روزها
        private void month_Click(object sender, RoutedEventArgs e)
        {
            _viewMonth = (int)((Button)sender).Tag;
            _view = ViewMode.Days;
            BuildView();
        }// End Event

        // یک سال انتخاب شد ؛ دوباره نمای روزها (ماه همان می‌ماند)
        private void year_Click(object sender, RoutedEventArgs e)
        {
            _viewYear = (int)((Button)sender).Tag;
            _view = ViewMode.Days;
            BuildView();
        }// End Event

        private void btnToday_Click(object sender, RoutedEventArgs e)
        {
            SelectedDate = DateTime.Today;
            popCalendar.IsOpen = false;
        }// End Event

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            SelectedDate = null;
            popCalendar.IsOpen = false;
        }// End Event

        #endregion


        #region Build View

        // نمای فعلی را می‌سازد و عنوان و پیکان‌ها را درست می‌کند
        private void BuildView()
        {
            string[] monthNames = IsPersian ? PersianMonthNames : GregorianMonthNames;

            pnlDays.Visibility = _view == ViewMode.Days ? Visibility.Visible : Visibility.Collapsed;
            ugMonths.Visibility = _view == ViewMode.Months ? Visibility.Visible : Visibility.Collapsed;
            ugYears.Visibility = _view == ViewMode.Years ? Visibility.Visible : Visibility.Collapsed;

            // عنوان: روزها = ماه و سال ، ماه‌ها = فقط سال ، سال‌ها = بازهٔ سال‌های صفحه
            btnMonthTitle.Visibility = _view == ViewMode.Days ? Visibility.Visible : Visibility.Collapsed;
            btnYearTitle.Visibility = _view == ViewMode.Years ? Visibility.Collapsed : Visibility.Visible;
            txtRangeTitle.Visibility = _view == ViewMode.Years ? Visibility.Visible : Visibility.Collapsed;

            txtMonthTitle.Text = monthNames[_viewMonth - 1];
            txtYearTitle.Text = _viewYear.ToString(CultureInfo.InvariantCulture);
            txtRangeTitle.Text = _yearPageStart.ToString(CultureInfo.InvariantCulture) + " - " + (_yearPageStart + 11).ToString(CultureInfo.InvariantCulture);

            if (_view == ViewMode.Days)
                BuildDays();
            else if (_view == ViewMode.Months)
                BuildMonths(monthNames);
            else
                BuildYears();
        }// End Method

        // نام روزهای هفته (یک بار ساخته می‌شود)
        private void BuildWeekNames()
        {
            for (int i = 0; i < WeekNames.Length; i++)
            {
                ugWeek.Children.Add(new TextBlock
                {
                    Text = WeekNames[i],
                    FontSize = 12,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Foreground = (Brush)FindResource(i == 6 ? "PdDangerBrush" : "PdSecondaryTextBrush")
                });
            }
        }// End Method

        // ۴۲ روز (۶ هفته) ؛ روزهای ماه قبل و بعد کم‌رنگ‌اند
        private void BuildDays()
        {
            ugDays.Children.Clear();

            DateTime first = _calendar.ToDateTime(_viewYear, _viewMonth, 1, 0, 0, 0, 0);

            // شنبه ستون اول است
            int offset = ((int)first.DayOfWeek + 1) % 7;
            DateTime start = first.AddDays(-offset);
            DateTime today = DateTime.Today;

            for (int i = 0; i < 42; i++)
            {
                DateTime day = start.AddDays(i);
                bool inMonth = _calendar.GetMonth(day) == _viewMonth && _calendar.GetYear(day) == _viewYear;
                bool isSelected = SelectedDate.HasValue && SelectedDate.Value.Date == day.Date;

                Button button = new Button
                {
                    Content = _calendar.GetDayOfMonth(day).ToString(CultureInfo.InvariantCulture),
                    Tag = day,
                    Style = (Style)FindResource(isSelected ? "DaySelected" : "DayCell")
                };
                button.Click += day_Click;

                if (!isSelected)
                {
                    if (!inMonth)
                        button.Opacity = 0.35;

                    if (day.DayOfWeek == DayOfWeek.Friday)
                        button.Foreground = (Brush)FindResource("PdDangerBrush");

                    // امروز: دور عدد کادر آبی دارد
                    if (day.Date == today)
                    {
                        button.BorderBrush = (Brush)FindResource("PdAccentBrush");
                        button.BorderThickness = new Thickness(1.5);
                    }
                }

                ugDays.Children.Add(button);
            }
        }// End Method

        // ۱۲ ماه (ماه انتخاب‌شدهٔ همین سال پررنگ است)
        private void BuildMonths(string[] monthNames)
        {
            ugMonths.Children.Clear();

            for (int month = 1; month <= 12; month++)
            {
                bool isSelected = SelectedDate.HasValue
                    && _calendar.GetYear(SelectedDate.Value) == _viewYear
                    && _calendar.GetMonth(SelectedDate.Value) == month;

                Button button = new Button
                {
                    Content = monthNames[month - 1],
                    Tag = month,
                    Style = (Style)FindResource(isSelected ? "BigSelected" : "BigCell")
                };
                button.Click += month_Click;

                ugMonths.Children.Add(button);
            }
        }// End Method

        // ۱۲ سال یک صفحه (سال انتخاب‌شده پررنگ و سال امروز با کادر)
        private void BuildYears()
        {
            ugYears.Children.Clear();

            int selectedYear = SelectedDate.HasValue ? _calendar.GetYear(SelectedDate.Value) : -1;
            int todayYear = _calendar.GetYear(DateTime.Today);

            for (int year = _yearPageStart; year < _yearPageStart + 12; year++)
            {
                Button button = new Button
                {
                    Content = year.ToString(CultureInfo.InvariantCulture),
                    Tag = year,
                    Style = (Style)FindResource(year == selectedYear ? "BigSelected" : "BigCell")
                };
                button.Click += year_Click;

                if (year != selectedYear && year == todayYear)
                {
                    button.BorderBrush = (Brush)FindResource("PdAccentBrush");
                    button.BorderThickness = new Thickness(1.5);
                }

                ugYears.Children.Add(button);
            }
        }// End Method

        #endregion


        #region Helper Methods

        // ماه و سال نمایش تقویم را از یک تاریخ می‌گیرد (داخل بازهٔ مجاز)
        private void SetViewDate(DateTime date)
        {
            _viewYear = Math.Max(MinYear, Math.Min(MaxYear, _calendar.GetYear(date)));
            _viewMonth = _calendar.GetMonth(date);
        }// End Method

        // تاریخ را به متن کادر تبدیل می‌کند: شمسی با PersianHelper و میلادی yyyy/MM/dd
        private string FormatDate(DateTime date)
        {
            if (IsPersian)
                return PersianHelper.ToPersian(date);

            return date.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
        }// End Method

        // متن را به تاریخ میلادی تبدیل می‌کند. شمسی با PersianHelper ، میلادی با سال/ماه/روز
        private bool TryParseText(string text, out DateTime date)
        {
            if (IsPersian)
                return PersianHelper.TryParsePersian(text, out date);

            date = DateTime.MinValue;

            string[] parts = ToLatinDigits(text.Trim()).Split(new[] { '/', '-', '.' }, StringSplitOptions.RemoveEmptyEntries);
            int year, month, day;

            if (parts.Length != 3
                || !int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out year)
                || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out month)
                || !int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out day))
                return false;

            if (year < MinYear || year > MaxYear || month < 1 || month > 12 || day < 1 || day > DateTime.DaysInMonth(year, month))
                return false;

            date = new DateTime(year, month, day);
            return true;
        }// End Method

        // رقم فارسی و عربی را انگلیسی می‌کند
        private static string ToLatinDigits(string text)
        {
            StringBuilder builder = new StringBuilder(text.Length);

            foreach (char c in text)
            {
                if (c >= '\u06F0' && c <= '\u06F9')
                    builder.Append((char)('0' + (c - '\u06F0')));
                else if (c >= '\u0660' && c <= '\u0669')
                    builder.Append((char)('0' + (c - '\u0660')));
                else
                    builder.Append(c);
            }

            return builder.ToString();
        }// End Method

        #endregion

    }// A.End Class
}