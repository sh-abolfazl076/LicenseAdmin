// System
using System.Data.Entity;


namespace LicenseAdmin.DataLayer.Context
{
    /// <summary>
    /// Provides access to the License database.
    /// </summary>
    public class LicenseContext : DbContext
    {
        public LicenseContext()
            : base("name=LicenseConnection")
        {
        }

        // DbSet properties will be added here
        // after the database tables are mapped.
    }
}