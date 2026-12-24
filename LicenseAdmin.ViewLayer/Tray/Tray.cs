// System
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;

using System.Windows;
using Forms = System.Windows.Forms;
using System.ServiceProcess;

// Internal
using LicenseAdmin.BusinessLayer.Services;

namespace LicenseAdmin.ViewLayer.Tray
{
    /// <summary>
    /// آیکن کنار ساعت: باز کردن پنل، نمایش وضعیت سرویس و شروع/توقف آن.
    /// </summary>
    public sealed class TrayIcon : IDisposable
    {
        private readonly Forms.NotifyIcon _icon;
        private readonly Forms.ToolStripMenuItem _status = new Forms.ToolStripMenuItem { Enabled = false };
        private readonly Forms.ToolStripMenuItem _start;
        private readonly Forms.ToolStripMenuItem _stop;

        public TrayIcon()
        {
            _start = new Forms.ToolStripMenuItem("شروع سرویس", null, (s, e) => RunServiceCommand("start"));
            _stop = new Forms.ToolStripMenuItem("توقف سرویس", null, (s, e) => RunServiceCommand("stop"));

            var menu = new Forms.ContextMenuStrip { RightToLeft = Forms.RightToLeft.Yes };

            menu.Items.Add("باز کردن پنل", null, (s, e) => ShowPanel());
            menu.Items.Add(new Forms.ToolStripSeparator());
            menu.Items.Add(_status);
            menu.Items.Add(_start);
            menu.Items.Add(_stop);
            menu.Items.Add(new Forms.ToolStripSeparator());
            menu.Items.Add("خروج از پنل", null, (s, e) => Application.Current.Shutdown());
            menu.Opening += (s, e) => RefreshStatus();

            _icon = new Forms.NotifyIcon
            {
                Icon = LoadIcon(),
                Text = "LicenseAdmin",
                ContextMenuStrip = menu,
                Visible = true
            };

            _icon.DoubleClick += (s, e) => ShowPanel();
        }// End Constructor

        // آیکن برنامه در اندازه مناسب کنار ساعت
        private static Icon LoadIcon()
        {
            var uri = new Uri("pack://application:,,,/Icons/app.ico");

            using (var stream = Application.GetResourceStream(uri).Stream)
            {
                return new Icon(stream, Forms.SystemInformation.SmallIconSize);
            }
        }// End Method

        // پنجره اصلی را دوباره نمایش می‌دهد
        private static void ShowPanel()
        {
            Window window = Application.Current.MainWindow;

            if (window == null) return;

            window.Show();

            if (window.WindowState == WindowState.Minimized)
                window.WindowState = WindowState.Normal;

            window.Activate();
        }// End Method

        // وضعیت سرویس هنگام باز شدن منو خوانده می‌شود
        private void RefreshStatus()
        {
            try
            {
                using (var service = new ServiceController(LicenseApiHost.ServiceName))
                {
                    ServiceControllerStatus status = service.Status;

                    _status.Text = status == ServiceControllerStatus.Running ? "سرویس: روشن"
                        : status == ServiceControllerStatus.Stopped ? "سرویس: خاموش"
                        : "سرویس: در حال تغییر";
                    _start.Enabled = status == ServiceControllerStatus.Stopped;
                    _stop.Enabled = status == ServiceControllerStatus.Running;
                }
            }
            catch (InvalidOperationException)
            {
                _status.Text = "سرویس: نصب نشده";
                _start.Enabled = false;
                _stop.Enabled = false;
            }
        }// End Method

        // شروع و توقف سرویس به دسترسی Administrator نیاز دارد
        private static void RunServiceCommand(string command)
        {
            try
            {
                Process.Start(new ProcessStartInfo("sc.exe", command + " " + LicenseApiHost.ServiceName)
                {
                    Verb = "runas",
                    UseShellExecute = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                });
            }
            catch (Win32Exception)
            {
                // کاربر پنجره تأیید دسترسی را بسته است
            }
        }// End Method

        public void Dispose()
        {
            _icon.Visible = false;
            _icon.Dispose();
        }// End Method

    }// A.End Class
}