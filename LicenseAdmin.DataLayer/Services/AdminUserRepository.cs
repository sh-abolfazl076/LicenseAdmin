// System
using System.Linq;

// Internal
using LicenseAdmin.DataLayer.EntityModel;

namespace LicenseAdmin.DataLayer.Services
{
    /// <summary>
    /// Provides database access for admin users.
    /// </summary>
    public class AdminUserRepository
    {
        /// <summary>
        /// Returns an active admin user by username.
        /// </summary>
        public AdminUsers GetByUsername(string username)
        {
            using (LicenseServerDbEntities context = new LicenseServerDbEntities())
            {
                return context.AdminUsers
                    .FirstOrDefault(x =>
                        x.Username == username &&
                        x.IsActive);
            }
        }
    }
}