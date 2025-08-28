using Microsoft.EntityFrameworkCore;
using ITSRegistrationSystem.Models;

namespace ITSRegistrationSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        
        public DbSet<UserRegistration> UserRegistrations { get; set; }
    }
}
