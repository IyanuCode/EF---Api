using Microsoft.EntityFrameworkCore;

namespace BinarryAss.EntityFramwork
{
    public class FamilyDbContext : DbContext
    {
        public FamilyDbContext(DbContextOptions<FamilyDbContext> options) : base(options)
        {
        }

        public DbSet<Family> Families { get; set; }

        // Optional: You can remove OnConfiguring if you always provide options via DI
        // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        // {
        //     optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=FirstAssignment;Username=postgres;Password=Password");
        // }
    }
}
