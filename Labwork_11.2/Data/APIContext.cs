using Microsoft.EntityFrameworkCore;
using Labwork_11._2.Models;
namespace Labwork_11._2.Data
{
    public class APIContext : DbContext
    {
        public DbSet<Region> Region { get; set; }
        public DbSet<CustomerDemographic> CustomerDemographics { get; set; }

        public DbSet<OrderDetail> OrderDetails { get; set; }

        public APIContext(DbContextOptions<APIContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CustomerDemographic>()
                .HasKey(c => c.CustomerTypeId);
        }


    }
}
