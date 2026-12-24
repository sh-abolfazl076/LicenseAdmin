// System
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Runtime.Serialization.Json;
using System.Data.SqlClient;
using System.Data.Entity.Core.EntityClient;
using System.Security.Cryptography;

// Internal
using Accounting.DataLayer.EntityModel;

namespace LicenseAdmin.DataLayer.Context
{
    /// <summary>
    /// اطلاعات اتصال دیتابیس که توسط کاربر وارد شده است.
    /// </summary>
    public class ConnectionSetting
    {
        public string Server { get; set; }
        public string Database { get; set; }
        public string User { get; set; }
        public string Password { get; set; }

    }// A.End Class

    /// <summary>
    /// نگهداری اتصال فعال، ساخت DbContext و ذخیره رمزنگاری‌شده تنظیمات.
    /// </summary>
    public class ApplicationStore
    {
        #region Singleton

        private static readonly Lazy<ApplicationStore> _instance =
            new Lazy<ApplicationStore>(() => new ApplicationStore());

        public static ApplicationStore Instance => _instance.Value;

        private ApplicationStore() { }// End Constructor

        #endregion

        #region Fields

        // فایل تنظیمات کنار فایل اجرایی برنامه
        private static readonly string _filePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "connection.json");

        // زمان آخرین تغییر فایلی که خوانده شده است
        private DateTime _loadedFileTime;

        private readonly object _sync = new object();

        #endregion

        #region Properties

        public ConnectionSetting Connection { get; private set; } = new ConnectionSetting();

        #endregion

        #region Database

        // ساخت Context با اتصال فعال
        public LicenseServerDbEntities CreateContext()
        {
            ReloadIfChanged();

            return new LicenseServerDbEntities(BuildConnectionString(Connection, 15));
        }// End Method

        // تست اتصال و درست بودن دیتابیس؛ null = موفق ، وگرنه متن خطا
        public string TestConnection(ConnectionSetting setting)
        {
            try
            {
                using (var db = new LicenseServerDbEntities(BuildConnectionString(setting, 5)))
                {
                    if (!db.AdminUsers.Any())
                        return "در این دیتابیس هیچ کاربر مدیری ثبت نشده است.";
                }

                return null;
            }
            catch (Exception ex)
            {
                return ex.GetBaseException().Message;
            }
        }// End Method

        #endregion

        #region Settings File

        // خواندن تنظیمات از فایل JSON؛ اگر نبود یا خراب بود false
        public bool Load()
        {
            try
            {
                if (!File.Exists(_filePath)) return false;

                using (var stream = new MemoryStream(File.ReadAllBytes(_filePath)))
                {
                    var serializer = new DataContractJsonSerializer(typeof(ConnectionSetting));
                    var setting = (ConnectionSetting)serializer.ReadObject(stream);

                    setting.Password = Decrypt(setting.Password);
                    Connection = setting;
                }

                _loadedFileTime = File.GetLastWriteTimeUtc(_filePath);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }// End Method

        // فعال کردن اتصال و ذخیره آن در فایل JSON (رمز به صورت رمزنگاری‌شده)
        public bool Save(ConnectionSetting setting)
        {
            Connection = setting;

            try
            {
                var fileSetting = new ConnectionSetting
                {
                    Server = setting.Server,
                    Database = setting.Database,
                    User = setting.User,
                    Password = Encrypt(setting.Password)
                };

                using (var stream = new MemoryStream())
                {
                    using (var writer = JsonReaderWriterFactory.CreateJsonWriter(stream, Encoding.UTF8, false, true))
                    {
                        new DataContractJsonSerializer(typeof(ConnectionSetting)).WriteObject(writer, fileSetting);
                    }

                    File.WriteAllBytes(_filePath, stream.ToArray());
                    _loadedFileTime = File.GetLastWriteTimeUtc(_filePath);
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }// End Method

        // اگر پنل فایل تنظیمات را تغییر داده باشد، سرویس بدون راه‌اندازی مجدد آن را می‌خواند
        private void ReloadIfChanged()
        {
            lock (_sync)
            {
                if (File.Exists(_filePath) && File.GetLastWriteTimeUtc(_filePath) != _loadedFileTime)
                    Load();
            }
        }// End Method

        // رمزنگاری متن با DPAPI ویندوز
        private static string Encrypt(string text) =>
            Convert.ToBase64String(ProtectedData.Protect(
                Encoding.UTF8.GetBytes(text ?? string.Empty), null, DataProtectionScope.LocalMachine));// End Method

        // باز کردن متن رمزنگاری‌شده
        private static string Decrypt(string text) =>
            Encoding.UTF8.GetString(ProtectedData.Unprotect(
                Convert.FromBase64String(text ?? string.Empty), null, DataProtectionScope.LocalMachine));// End Method

        #endregion

        #region Helpers

        private static string BuildConnectionString(ConnectionSetting setting, int timeout)
        {
            var sql = new SqlConnectionStringBuilder
            {
                DataSource = setting.Server ?? string.Empty,
                InitialCatalog = setting.Database ?? string.Empty,
                UserID = setting.User ?? string.Empty,
                Password = setting.Password ?? string.Empty,
                MultipleActiveResultSets = true,
                ApplicationName = "EntityFramework",
                ConnectTimeout = timeout
            };

            return new EntityConnectionStringBuilder
            {
                Metadata = "res://*/EntityModel.Model.csdl|res://*/EntityModel.Model.ssdl|res://*/EntityModel.Model.msl",
                Provider = "System.Data.SqlClient",
                ProviderConnectionString = sql.ConnectionString
            }.ConnectionString;
        }// End Method

        #endregion

    }// A.End Class
}
