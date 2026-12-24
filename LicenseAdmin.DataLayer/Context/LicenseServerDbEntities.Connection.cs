namespace Accounting.DataLayer.EntityModel
{
    // در فایل جدا است تا با Update Model پاک نشود
    public partial class LicenseServerDbEntities
    {
        public LicenseServerDbEntities(string connectionString)
            : base(connectionString)
        {
        }// End Constructor

    }// A.End Class
}