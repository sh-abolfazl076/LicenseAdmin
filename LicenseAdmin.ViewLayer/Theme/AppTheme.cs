// System
using System.Windows;
using System.Windows.Input;

namespace LicenseAdmin.ViewLayer.Theme
{
    /// <summary>
    /// کد پشت تم مشترک (AppTheme.xaml).
    ///
    /// تم مشترک قالب پنجره (AppWindow) را دارد که نوار عنوان و دکمه بستن دارد.
    /// چون پنجره‌ها کادر ویندوز ندارند، این کلاس سه کار را برای همه پنجره‌ها
    /// یک‌جا انجام می‌دهد تا در هر پنجره تکرار نشود:
    ///   - کشیدن نوار عنوان = جابه‌جا کردن پنجره
    ///   - دکمه بستن = بستن پنجره
    ///   - کلید Esc = بستن پنجره
    /// </summary>
    public partial class AppTheme : ResourceDictionary
    {
        public AppTheme()
        {
            InitializeComponent();
        }// End Constructor


        // کشیدن نوار عنوان، پنجره را جابه‌جا می‌کند
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Window window = Window.GetWindow((DependencyObject)sender);

            if (window != null && e.ButtonState == MouseButtonState.Pressed)
                window.DragMove();
        }// End Event


        // دکمه بستن نوار عنوان
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Window window = Window.GetWindow((DependencyObject)sender);

            if (window != null)
                window.Close();
        }// End Event


        // کلید Esc پنجره را می‌بندد
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Escape)
                return;

            Window window = sender as Window;

            if (window != null)
            {
                e.Handled = true;
                window.Close();
            }
        }// End Event

    }// A.End Class
}