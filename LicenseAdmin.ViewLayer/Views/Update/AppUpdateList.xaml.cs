// System
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Accounting.BusinessLayer.Services.Update;


// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.ViewLayer.Container;

namespace LicenseAdmin.ViewLayer.Views.Update
{
    /// <summary>
    /// فهرست نسخه‌ها با جستجو و فیلتر. میانبرها: Ctrl+N ، F5 ، Esc.
    /// </summary>
    public partial class AppUpdateList : Window
    {
        #region Fields

        private readonly AppUpdateService _service = new AppUpdateService();
        private List<AppUpdateInfo> _all = new List<AppUpdateInfo>();

        #endregion


        #region Constructor

        public AppUpdateList()
        {
            InitializeComponent();
        }// End Constructor

        #endregion


        #region Loading Method

        private void LoadUpdates()
        {
            try
            {
                _all = _service.GetAll();
                txtTotalCount.Text = _all.Count.ToString();
                txtActiveCount.Text = _all.Count(x => x.IsActive).ToString();
                txtMandatoryCount.Text = _all.Count(x => x.IsMandatory).ToString();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("خواندن نسخه‌ها انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Method

        private void ApplyFilter()
        {
            string text = txtSearch.Text.Trim();

            var visible = _all.Where(x => (x.FromVersion + " " + x.ToVersion + " " + x.Title).IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0
                && (rbActive.IsChecked != true || x.IsActive)
                && (rbInactive.IsChecked != true || !x.IsActive)).ToList();

            gridUpdates.ItemsSource = visible;
            txtCount.Text = visible.Count.ToString();
            pnlEmpty.Visibility = visible.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }// End Method

        #endregion


        #region Event Handlers

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadUpdates();
        }// End Event

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
                Close();
            else if (e.Key == Key.F5)
                LoadUpdates();
            else if (e.Key == Key.N && Keyboard.Modifiers == ModifierKeys.Control)
                OpenForm(null);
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
        }// End Event

        private void rbFilter_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilter();
        }// End Event

        private void gridUpdates_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnEdit.IsEnabled = btnStatus.IsEnabled = gridUpdates.SelectedItem != null;
        }// End Event

        private void gridUpdates_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var item = gridUpdates.SelectedItem as AppUpdateInfo;

            if (item != null)
                OpenForm(item);
        }// End Event

        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            OpenForm(null);
        }// End Event

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            OpenForm(gridUpdates.SelectedItem as AppUpdateInfo);
        }// End Event

        private void btnStatus_Click(object sender, RoutedEventArgs e)
        {
            var item = gridUpdates.SelectedItem as AppUpdateInfo;

            if (item == null || CustomMessageBox.Show("وضعیت نسخه‌ی " + item.ToVersion + " تغییر کند؟", "تأیید",
                    CustomMessageType.Question, CustomMessageButtons.YesNo) != MessageBoxResult.Yes)
                return;

            try
            {
                item.IsActive = !item.IsActive;
                string error = _service.Save(item);

                if (error != null)
                    CustomMessageBox.Show(error, "هشدار", CustomMessageType.Warning, CustomMessageButtons.OK);
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("تغییر وضعیت انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }

            LoadUpdates();
        }// End Event

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadUpdates();
        }// End Event

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }// End Event

        #endregion


        #region Helper Methods

        // null = نسخه‌ی جدید
        private void OpenForm(AppUpdateInfo item)
        {
            var window = new AddOrEditAppUpdate(item) { Owner = this };

            if (window.ShowDialog() == true)
                LoadUpdates();
        }// End Method

        #endregion

    }// A.End Class
}