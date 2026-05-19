using Cw7.Models;
using Microsoft.EntityFrameworkCore;

namespace Cw7.Infrastructure;

public class DatabaseContext(DbContextOptions opt) : DbContext(opt)
{
    public DbSet<Pc> Pcs { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<PcComponent> PcComponents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Pc>(opt =>
        {
            opt.Property(e => e.Weight).HasColumnType("float(5)");
            opt.Property(e => e.CreatedAt).HasColumnType("datetime");
        });
        
        modelBuilder.Entity<ComponentManufacturer>(opt =>
        {
            opt.Property(e => e.FoundationDate).HasColumnType("date");
        });
        
        modelBuilder.Entity<Component>(opt =>
        {
            opt.Property(e => e.Code).HasColumnType("char(10)");
            opt.Property(e => e.Description).HasColumnType("nvarchar(max)");
        
            opt.HasOne(c => c.ComponentType)
               .WithMany(ct => ct.Components)
               .HasForeignKey(c => c.ComponentTypesId);
        
            opt.HasOne(c => c.ComponentManufacturer)
               .WithMany(cm => cm.Components)
               .HasForeignKey(c => c.ComponentManufacturersId);
        });
        
        modelBuilder.Entity<PcComponent>(opt =>
        {
            // Klucz złożony dla tabeli pośredniczącej
            opt.HasKey(e => new { e.PcId, e.ComponentCode });
            
            opt.Property(e => e.ComponentCode).HasColumnType("char(10)");
        
            opt.HasOne(pc => pc.Pc)
               .WithMany(p => p.PcComponents)
               .HasForeignKey(pc => pc.PcId);
        
            opt.HasOne(pc => pc.Component)
               .WithMany(c => c.PcComponents)
               .HasForeignKey(pc => pc.ComponentCode);
        });
        
        modelBuilder.Entity<Pc>().HasData([
            new Pc { Id = 1, Name = "Gaming Beast X", Weight = 12.5f, Warranty = 36, CreatedAt = new DateTime(2026, 5, 8, 9, 0, 0), Stock = 5 },
            new Pc { Id = 2, Name = "Office Mini Pro", Weight = 4.2f, Warranty = 24, CreatedAt = new DateTime(2026, 4, 15, 13, 30, 0), Stock = 12 },
            new Pc { Id = 3, Name = "Home Media Center", Weight = 6.0f, Warranty = 12, CreatedAt = new DateTime(2026, 5, 10, 10, 15, 0), Stock = 3 }
        ]);

        modelBuilder.Entity<ComponentType>().HasData([
            new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Central Processing Unit" },
            new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Graphics Processing Unit" },
            new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Random Access Memory" }
        ]);

        modelBuilder.Entity<ComponentManufacturer>().HasData([
            new ComponentManufacturer { Id = 1, Abbreviation = "INT", FullName = "Intel Corporation", FoundationDate = new DateTime(1968, 7, 18) },
            new ComponentManufacturer { Id = 2, Abbreviation = "AMD", FullName = "Advanced Micro Devices", FoundationDate = new DateTime(1969, 5, 1) },
            new ComponentManufacturer { Id = 3, Abbreviation = "COR", FullName = "Corsair Gaming", FoundationDate = new DateTime(1994, 1, 1) }
        ]);

        modelBuilder.Entity<Component>().HasData([
            new Component { Code = "COMP-00001", Name = "Intel Core i9-14900K", Description = "High-end Processor", ComponentTypesId = 1, ComponentManufacturersId = 1 },
            new Component { Code = "COMP-00002", Name = "AMD Ryzen 9 7950X", Description = "Powerful AMD CPU", ComponentTypesId = 1, ComponentManufacturersId = 2 },
            new Component { Code = "COMP-00003", Name = "Corsair Vengeance 32GB", Description = "DDR5 High Speed RAM", ComponentTypesId = 3, ComponentManufacturersId = 3 }
        ]);

        modelBuilder.Entity<PcComponent>().HasData([
            new PcComponent { PcId = 1, ComponentCode = "COMP-00001", Amount = 1 },
            new PcComponent { PcId = 1, ComponentCode = "COMP-00003", Amount = 2 },
            new PcComponent { PcId = 2, ComponentCode = "COMP-00002", Amount = 1 }
        ]);
    }
}