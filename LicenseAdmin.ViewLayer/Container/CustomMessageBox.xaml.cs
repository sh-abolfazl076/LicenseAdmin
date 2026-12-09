// System
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace LicenseAdmin.ViewLayer.Container
{
    /// <summary>
    /// نوع پیام؛ رنگ نوار بالای پنجره پیام را مشخص می‌کند.
    /// </summary>
    public enum CustomMessageType
    {
        Information,
        Error,
        Warning,
        Question
    }

    /// <summary>
    /// دکمه‌هایی که در پنجره پیام نشان داده می‌شوند.
    /// </summary>
    public enum CustomMessageButtons
    {
        OK,
        YesNo,
        YesNoCancel
    }

    /// <summary>
    /// پنجره پیام مشترک (جایگزین MessageBox) ؛ همان کلاس CustomMessageBox نرم‌افزار
    /// حسابداری، بدون تغییر در منطق.
    ///
    /// استفاده:
    ///   CustomMessageBox.Show("متن پیام", "عنوان", CustomMessageType.Warning, CustomMessageButtons.OK);
    ///   if (CustomMessageBox.Show("حذف شود؟", "تأیید", CustomMessageType.Question,
    ///       CustomMessageButtons.YesNo) == MessageBoxResult.Yes) { ... }
    ///
    /// رنگ نوار بالا بر اساس نوع پیام عوض می‌شود (خطا قرمز، هشدار نارنجی، سؤال بنفش،
    /// اطلاعات آبی). کلید Enter = بله/تأیید و کلید Esc = خیر/انصراف (یا تأیید اگر
    /// فقط دکمه تأیید باشد). دکمه کپی، متن پیام را در کلیپ‌بورد می‌گذارد.
    /// پنجره فعال برنامه، مالک پنجره پیام می‌شود تا وسط آن باز شود.
    /// </summary>
    public partial class CustomMessageBox : Window
    {
        // نتیجه‌ای که کاربر انتخاب کرده است
        public MessageBoxResult Result { get; private set; } = MessageBoxResult.None;

        public CustomMessageBox(
            string message,
            string title,
            CustomMessageType type,
            CustomMessageButtons buttons)
        {
            InitializeComponent();

            Topmost = true;
            ShowInTaskbar = false;

            txtMessage.Text = message ?? string.Empty;
            txtTitle.Text = title ?? string.Empty;

            SetType(type);
            SetButtons(buttons);

            PreviewKeyDown += CustomMessageBox_PreviewKeyDown;
            Loaded += (s, e) => FocusDefaultButton();
        }// End Constructor

        // رنگ نوار بالا و کادر بر اساس نوع پیام
        private void SetType(CustomMessageType type)
        {
            Brush brush;

            switch (type)
            {
                case CustomMessageType.Error:
                    brush = Brushes.Red;
                    break;
                case CustomMessageType.Warning:
                    brush = Brushes.Orange;
                    break;
                case CustomMessageType.Question:
                    brush = Brushes.MediumPurple;
                    break;
                default:
                    brush = new SolidColorBrush(
                        (Color)ColorConverter.ConvertFromString("#2456A6"));
                    break;
            }

            MainBorder.BorderBrush = brush;
            HeaderBar.Background = brush;
        }// End Method

        // فقط دکمه‌های لازم را نشان می‌دهد
        private void SetButtons(CustomMessageButtons buttons)
        {
            btnOk.Visibility = Visibility.Collapsed;
            btnYes.Visibility = Visibility.Collapsed;
            btnNo.Visibility = Visibility.Collapsed;
            btnCancel.Visibility = Visibility.Collapsed;

            switch (buttons)
            {
                case CustomMessageButtons.OK:
                    btnOk.Visibility = Visibility.Visible;
                    break;

                case CustomMessageButtons.YesNo:
                    btnYes.Visibility = Visibility.Visible;
                    btnNo.Visibility = Visibility.Visible;
                    break;

                case CustomMessageButtons.YesNoCancel:
                    btnYes.Visibility = Visibility.Visible;
                    btnNo.Visibility = Visibility.Visible;
                    btnCancel.Visibility = Visibility.Visible;
                    break;
            }
        }// End Method

        // Enter = بله/تأیید ، Esc = خیر/انصراف (یا تأیید اگر فقط تأیید باشد)
        private void CustomMessageBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (btnYes.IsVisible)
                    BtnYes_Click(btnYes, new RoutedEventArgs());
                else if (btnOk.IsVisible)
                    BtnOk_Click(btnOk, new RoutedEventArgs());
                e.Handled = true;
                return;
            }

            if (e.Key == Key.Escape)
            {
                if (btnCancel.IsVisible)
                    BtnCancel_Click(btnCancel, new RoutedEventArgs());
                else if (btnNo.IsVisible)
                    BtnNo_Click(btnNo, new RoutedEventArgs());
                else if (btnOk.IsVisible)
                    BtnOk_Click(btnOk, new RoutedEventArgs());
                e.Handled = true;
            }
        }// End Event

        private void FocusDefaultButton()
        {
            if (btnYes.IsVisible)
                btnYes.Focus();
            else if (btnOk.IsVisible)
                btnOk.Focus();
        }// End Method

        // متن پیام را در کلیپ‌بورد می‌گذارد
        private void BtnCopy_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string text = string.IsNullOrWhiteSpace(txtTitle.Text)
                    ? txtMessage.Text
                    : txtTitle.Text + Environment.NewLine + Environment.NewLine + txtMessage.Text;

                if (!string.IsNullOrEmpty(text))
                    Clipboard.SetText(text);
            }
            catch
            {
                // ممکن است کلیپ‌بورد قفل باشد
            }
        }// End Event

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            Result = MessageBoxResult.OK;
            DialogResult = true;
        }// End Event

        private void BtnYes_Click(object sender, RoutedEventArgs e)
        {
            Result = MessageBoxResult.Yes;
            DialogResult = true;
        }// End Event

        private void BtnNo_Click(object sender, RoutedEventArgs e)
        {
            Result = MessageBoxResult.No;
            DialogResult = false;
        }// End Event

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Result = MessageBoxResult.Cancel;
            DialogResult = false;
        }// End Event

        // پیام را نشان می‌دهد و انتخاب کاربر را برمی‌گرداند
        public static MessageBoxResult Show(
            string message,
            string title,
            CustomMessageType type,
            CustomMessageButtons buttons)
        {
            var msg = new CustomMessageBox(message, title, type, buttons);

            Window active = Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(w => w.IsActive);

            if (active != null)
                msg.Owner = active;

            msg.ShowDialog();
            return msg.Result;
        }// End Method

    }// A.End Class
}