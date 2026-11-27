using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EcommerceCatelog
{
    public class CatalogDbContext : DbContext
    {
        public DbSet<ProductEcommerce> ProductEcommerce => Set<ProductEcommerce>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        public CatalogDbContext(DbContextOptions<CatalogDbContext> options)
            : base(options)
        {
        }
           

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductEcommerce>().HasQueryFilter(p => !p.IsDeleted);
        }
    }

}
