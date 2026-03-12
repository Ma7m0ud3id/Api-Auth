using Microsoft.AspNetCore.Identity;

namespace Auth_Api.Data.Models
{
    public class ApplicationRole :IdentityRole
    {
        public string? Description { get; set; }
    }
}
