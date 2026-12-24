// System
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

// Internal
using Accounting.DataLayer.EntityModel;

namespace Accounting.DataLayer.Services.Update
{
    /// <summary>
    /// دسترسی به جدول AppUpdates با دستور SQL پارامتری (بدون تغییر در edmx).
    /// </summary>
    public class AppUpdateRepo
    {
        private const string Columns = "FromVersion,ToVersion,Title,ReleaseDate,DownloadUrl,FileSizeMb,Sha256,Tags,Changes,Target,PackageNumber,IsMandatory,IsActive";

        public List<T> GetAll<T>()
        {
            using (var context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                return context.Database.SqlQuery<T>(
                    "SELECT UpdateId," + Columns + " FROM dbo.AppUpdates ORDER BY ReleaseDate DESC, UpdateId DESC").ToList();
            }
        }// End Method

        // values به ترتیب ستون‌ها ؛ id صفر یعنی ردیف جدید
        public void Save(int id, object[] values)
        {
            string[] names = Columns.Split(',');
            var parameters = names.Select((n, i) => new SqlParameter("@" + n, values[i] ?? System.DBNull.Value)).ToList();
            string sql;

            if (id == 0)
                sql = "INSERT INTO dbo.AppUpdates (" + Columns + ") VALUES (" + string.Join(",", names.Select(n => "@" + n)) + ")";
            else
            {
                sql = "UPDATE dbo.AppUpdates SET " + string.Join(",", names.Select(n => n + "=@" + n)) + " WHERE UpdateId=@Id";
                parameters.Add(new SqlParameter("@Id", id));
            }

            using (var context = LicenseAdmin.DataLayer.Context.ApplicationStore.Instance.CreateContext())
            {
                context.Database.ExecuteSqlCommand(sql, parameters.ToArray());
            }
        }// End Method

    }// A.End Class
}