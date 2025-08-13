using System.ComponentModel.DataAnnotations;

namespace EmployeePortal.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Designation { get; set; }

        public string? Department { get; set; }

        public string? ProfileImagePath { get; set; }

        // Nav property for documents 
        public ICollection<EmployeeDocument>? Documents { get; set; }
    }
}
