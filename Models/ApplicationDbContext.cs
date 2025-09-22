using System.Data.Entity;

namespace CarInsurance.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() : base("DefaultConnection")
        {
        }

        public DbSet<Insurance> Insurances { get; set; }
    }
}
