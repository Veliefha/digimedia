using Digimedia.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace Digimedia.DAL
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        
            public AppDbContext(DbContextOptions<AppDbContext> options)
                : base(options)
            {
            }
        public DbSet<Project> projects { get; set; }
    }
}
