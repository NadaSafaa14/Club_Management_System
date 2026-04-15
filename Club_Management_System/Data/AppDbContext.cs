using Club_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Club_Management_System.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Member> Members { get; set; }
        public DbSet<ClubActivity> ClubActivities { get; set; }
        public DbSet<Registration> Registrations { get; set; }
    }
}
