using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {}
    // Make DbSet properties public so other classes (seeders, services) can access them
    public DbSet<Product> Products { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().Property(p => p.name).HasMaxLength(100);

        modelBuilder.Entity<Product>().HasOne(p => p.supplier).WithMany(p => p.products)
            .HasForeignKey(p => p.supplierid);
        
        base.OnModelCreating(modelBuilder);
    }
}