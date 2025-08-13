using Microsoft.AspNetCore.Identity;

namespace EmployeePortal.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Role { get; set; }  // "Admin" or "Employee"
    }
}
