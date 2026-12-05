

namespace LicenseAdmin.BusinessLayer.Services
{
    /// <summary>
    /// Handles user authentication for the License Admin application.
    /// </summary>
    public class AuthenticationService
    {
        private const string Username = "Abolfazl";
        private const string Password = "test";

        /// <summary>
        /// Checks whether the provided username and password are valid.
        /// </summary>
        public bool Login(string username, string password)
        {
            return username == Username && password == Password;
        }
    }
}