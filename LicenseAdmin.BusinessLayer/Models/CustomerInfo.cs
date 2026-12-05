using System;

namespace LicenseAdmin.BusinessLayer.Models
{
    public class CustomerInfo
    {
        public int CustomerId { get; set; }

        public string CustomerCode { get; set; }

        public long? PackageNumber { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string NationalId { get; set; }

        public string Phone { get; set; }

        public string Mobile { get; set; }

        public string Email { get; set; }

        public string Address { get; set; }

        public string PostalCode { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string FullName
        {
            get
            {
                return (FirstName + " " + LastName).Trim();
            }
        }

        public string Status
        {
            get
            {
                return IsActive
                    ? "Active"
                    : "Inactive";
            }
        }
    }
}