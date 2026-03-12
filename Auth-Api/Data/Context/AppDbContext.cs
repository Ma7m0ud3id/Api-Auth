using Auth_Api.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Auth_Api.Data.Context
{
    public class AppDbContext :IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
        public AppDbContext():base() { }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        override protected void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            
        }
    }
}
