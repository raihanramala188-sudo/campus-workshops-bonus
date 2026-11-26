using Microsoft.EntityFrameworkCore;
using WorkshopsSite.Models;

namespace WorkshopsSite.Data
{
    public class CatalogDB(DbContextOptions<CatalogDB> options) : DbContext(options)
    {


        public DbSet<Workshop> Workshops => Set<Workshop>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Workshop>().HasData(WorkshopSeed.Rows);
        }
    }
}
