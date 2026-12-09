// System
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Accounting.ViewLayer.Views.BasicInfoView.PersonManagementView
{
    public enum CustomMessageType
    {
        Information,
        Error,
        Warning,
        Question
    }

    public enum CustomMessageButtons
    {
        OK,
        YesNo,
        YesNoCancel
    }

    /// <summary>
    /// Simple message dialog. Enter confirms, Esc dismisses.
    /// </summary>
    public partial class CustomMessageBox : Window
    {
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

        // Header and border color by type (fixed colors, not theme)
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

        // Enter = Yes/OK, Esc = No/Cancel (or OK if only OK is shown)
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
                // Clipboard may be locked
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