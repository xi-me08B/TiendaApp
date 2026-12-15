using LaEconomicaMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace LaEconomicaMVC.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Producto> Productos => Set<Producto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("Productos");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Descripcion).HasMaxLength(250);
            entity.Property(p => p.Precio).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(p => p.Stock).IsRequired();
            entity.Property(p => p.Categoria).IsRequired().HasMaxLength(60);
            entity.Property(p => p.FechaRegistro).IsRequired().HasDefaultValueSql("NOW() AT TIME ZONE 'UTC'");
        });
    }
}
