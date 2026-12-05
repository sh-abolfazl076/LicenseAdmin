// System
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;

namespace LicenseAdmin.ViewLayer.Views.LicenseView
{
    /// <summary>
    /// © 2025-2026 Abolfazl SH.M - All Rights Reserved
    ///
    /// صفحه لیست لایسنس‌ها
    /// امکان جستجو، مشاهده جزئیات و تغییر وضعیت لایسنس‌ها را فراهم می‌کند.
    /// </summary>
    public partial class LicenseList : UserControl
    {
        #region Fields

        // سرویس مدیریت لایسنس
        private readonly LicenseService _licenseService;

        #endregion


        #region Constructor

        // کنترل را می‌سازد و لیست لایسنس‌ها را بارگذاری می‌کند.
        public LicenseList()
        {
            InitializeComponent();

            _licenseService = new LicenseService();
            LoadLicenses();
        }

        #endregion


        #region Event Handlers

        // با کلیک روی دکمه جستجو، لیست را فیلتر می‌کند.
        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            SearchLicenses();
        }

        // با کلیک روی دکمه بروزرسانی، فیلتر را پاک و لیست کامل را دوباره می‌خواند.
        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Clear();
            LoadLicenses();
        }

        // وقتی متن جستجو پاک شد، لیست کامل نمایش داده می‌شود.
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                LoadLicenses();
            }
        }

        // جزئیات لایسنس انتخاب‌شده را در پنجره جداگانه نمایش می‌دهد.
        private void DetailsButton_Click(object sender, RoutedEventArgs e)
        {
            LicenseInfo license = LicensesGrid.SelectedItem as LicenseInfo;

            if (license == null)
            {
                ShowWarning("ابتدا یک لایسنس را انتخاب کنید.", "جزئیات لایسنس");
                return;
            }

            LicenseDetails details = new LicenseDetails(license);

            Window window = new Window
            {
                Title = "جزئیات لایسنس",
                Content = details,
                Width = 820,
                Height = 680,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.CanResize,
                FlowDirection = FlowDirection.RightToLeft
            };

            window.ShowDialog();
        }

        // وضعیت لایسنس انتخاب‌شده را بین فعال و غیرفعال تغییر می‌دهد.
        private void ChangeStatusButton_Click(object sender, RoutedEventArgs e)
        {
            LicenseInfo license = LicensesGrid.SelectedItem as LicenseInfo;

            if (license == null)
            {
                ShowWarning("ابتدا یک لایسنس را انتخاب کنید.", "تغییر وضعیت");
                return;
            }

            string currentStatus = license.IsActive ? "فعال" : "غیرفعال";
            string newStatus = license.IsActive ? "غیرفعال" : "فعال";

            MessageBoxResult result = MessageBox.Show(
                Window.GetWindow(this),
                "وضعیت فعلی: " + currentStatus + "\n\n" +
                "آیا می‌خواهید وضعیت به «" + newStatus + "» تغییر کند؟",
                "تغییر وضعیت لایسنس",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question,
                MessageBoxResult.No,
                MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);

            if (result != MessageBoxResult.Yes)
                return;

            _licenseService.UpdateStatus(license.LicenseId, !license.IsActive);

            LoadLicenses();

            MessageBox.Show(
                Window.GetWindow(this),
                "وضعیت لایسنس با موفقیت تغییر کرد.",
                "تغییر وضعیت",
                MessageBoxButton.OK,
                MessageBoxImage.Information,
                MessageBoxResult.OK,
                MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
        }

        #endregion


        #region Helper Methods

        // همه لایسنس‌ها را از سرویس می‌گیرد و در جدول نمایش می‌دهد.
        private void LoadLicenses()
        {
            List<LicenseInfo> licenses = _licenseService.GetAll();
            LicensesGrid.ItemsSource = licenses;
        }

        // لایسنس‌ها را بر اساس متن جستجو فیلتر می‌کند.
        private void SearchLicenses()
        {
            string searchText = SearchTextBox.Text.Trim();
            List<LicenseInfo> licenses = _licenseService.Search(searchText);
            LicensesGrid.ItemsSource = licenses;
        }

        // پیام هشدار راست‌چین نمایش می‌دهد.
        private void ShowWarning(string message, string title)
        {
            MessageBox.Show(
                Window.GetWindow(this),
                message,
                title,
                MessageBoxButton.OK,
                MessageBoxImage.Warning,
                MessageBoxResult.OK,
                MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
        }

        #endregion
    }
}