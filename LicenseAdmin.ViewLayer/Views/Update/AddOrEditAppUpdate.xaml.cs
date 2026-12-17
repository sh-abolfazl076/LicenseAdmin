// System
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using Accounting.BusinessLayer.Services.Update;


// Internal
using LicenseAdmin.BusinessLayer.Models;
using LicenseAdmin.BusinessLayer.Services;
using LicenseAdmin.ViewLayer.Container;

namespace LicenseAdmin.ViewLayer.Views.Update
{
    /// <summary>
    /// فرم انتشار نسخه‌ی جدید نرم‌افزار. ورودی‌ها را بررسی می‌کند و AppUpdateInfo می‌سازد.
    /// بدون ورودی = نسخه‌ی جدید ؛ با ورودی = ویرایش.
    /// </summary>
    public partial class AddOrEditAppUpdate : Window
    {
        #region Fields

        private readonly AppUpdateService _service = new AppUpdateService();

        // صفر یعنی نسخه‌ی جدید
        private readonly int _updateId;

        #endregion


        #region Constructor

        public AddOrEditAppUpdate(AppUpdateInfo item = null)
        {
            InitializeComponent();
            dpReleaseDate.SelectedDate = DateTime.Today;

            if (item == null)
                return;

            _updateId = item.UpdateId;
            txtFromVersion.Text = item.FromVersion;
            txtToVersion.Text = item.ToVersion;
            txtTitle.Text = item.Title;
            dpReleaseDate.SelectedDate = item.ReleaseDate;
            txtDownloadUrl.Text = item.DownloadUrl;
            txtFileSize.Text = item.FileSizeMb.ToString();
            txtHash.Text = item.Sha256;
            txtChanges.Text = item.Changes;
            txtPackage.Text = item.PackageNumber;
            rbSupport.IsChecked = item.Target == "Support";
            rbCustomer.IsChecked = item.Target == "Customer";
            chkMandatory.IsChecked = item.IsMandatory;
            chkActive.IsChecked = item.IsActive;

            foreach (var tag in new[] { chkFeature, chkFix, chkImprove, chkSecurity, chkDatabase })
                tag.IsChecked = (item.Tags ?? string.Empty).Contains(tag.Content.ToString());
        }// End Constructor

        #endregion


        #region Private Validations

        // متن اولین خطا را برمی‌گرداند ؛ null یعنی همه‌چیز درست است
        private string GetError()
        {
            Version from, to;
            Uri url;
            decimal size;

            if (!Version.TryParse(txtFromVersion.Text.Trim(), out from))
                return "نسخه‌ی قبلی درست نیست (مثال: 0.1).";

            if (!Version.TryParse(txtToVersion.Text.Trim(), out to))
                return "نسخه‌ی جدید درست نیست (مثال: 0.2).";

            if (to <= from)
                return "نسخه‌ی جدید باید بزرگ‌تر از نسخه‌ی قبلی باشد.";

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
                return "عنوان بروزرسانی را بنویسید.";

            if (dpReleaseDate.SelectedDate == null)
                return "تاریخ انتشار را انتخاب کنید.";

            // فقط https ، تا فایل بین راه دستکاری نشود
            if (!Uri.TryCreate(txtDownloadUrl.Text.Trim(), UriKind.Absolute, out url) || url.Scheme != Uri.UriSchemeHttps)
                return "لینک دانلود باید یک آدرس https درست باشد.";

            if (txtFileSize.Text.Trim().Length > 0 && (!decimal.TryParse(txtFileSize.Text.Trim(), out size) || size <= 0))
                return "حجم فایل باید عددی بزرگ‌تر از صفر باشد.";

            if (txtHash.Text.Trim().Length > 0 && !Regex.IsMatch(txtHash.Text.Trim(), "^[0-9a-fA-F]{64}$"))
                return "کد SHA-256 باید ۶۴ نویسه‌ی هگز باشد.";

            if (string.IsNullOrWhiteSpace(txtChanges.Text))
                return "تغییرات این نسخه را بنویسید.";

            if (rbCustomer.IsChecked == true && string.IsNullOrWhiteSpace(txtPackage.Text))
                return "شماره بسته‌ی مشتری را بنویسید.";

            return null;
        }// End Method

        #endregion


        #region Event Handlers

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.S && Keyboard.Modifiers == ModifierKeys.Control)
            {
                btnSave_Click(sender, e);
                e.Handled = true;
            }
        }// End Event


        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string error = GetError();

            if (error != null)
            {
                CustomMessageBox.Show(error, "هشدار", CustomMessageType.Warning, CustomMessageButtons.OK);
                return;
            }

            var tags = new[] { chkFeature, chkFix, chkImprove, chkSecurity, chkDatabase };
            decimal size;

            var update = new AppUpdateInfo
            {
                UpdateId = _updateId,
                FromVersion = txtFromVersion.Text.Trim(),
                ToVersion = txtToVersion.Text.Trim(),
                Title = txtTitle.Text.Trim(),
                ReleaseDate = dpReleaseDate.SelectedDate.Value,
                DownloadUrl = txtDownloadUrl.Text.Trim(),
                FileSizeMb = decimal.TryParse(txtFileSize.Text.Trim(), out size) ? size : (decimal?)null,
                Sha256 = txtHash.Text.Trim(),
                Tags = string.Join("، ", tags.Where(t => t.IsChecked == true).Select(t => t.Content.ToString())),
                Changes = txtChanges.Text.Trim(),
                Target = rbSupport.IsChecked == true ? "Support" : rbCustomer.IsChecked == true ? "Customer" : "Everyone",
                PackageNumber = rbCustomer.IsChecked == true ? txtPackage.Text.Trim() : null,
                IsMandatory = chkMandatory.IsChecked == true,
                IsActive = chkActive.IsChecked == true
            };

            try
            {
                string saveError = _service.Save(update);

                if (saveError != null)
                {
                    CustomMessageBox.Show(saveError, "هشدار", CustomMessageType.Warning, CustomMessageButtons.OK);
                    return;
                }

                DialogResult = true;
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("ذخیره انجام نشد:" + Environment.NewLine + ex.GetBaseException().Message,
                    "خطا", CustomMessageType.Error, CustomMessageButtons.OK);
            }
        }// End Event


        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }// End Event

        #endregion

    }// A.End Class
}