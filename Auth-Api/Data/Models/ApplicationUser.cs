using Microsoft.AspNetCore.Identity;

namespace Auth_Api.Data.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
}
