using Microsoft.EntityFrameworkCore;
using WebApplication7.Models;

namespace WebApplication7.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<PC> PCs { get; set; }
    public DbSet<PCComponent> PCComponents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        

        modelBuilder.Entity<PC>(opt =>
        {
            opt.HasKey(e => e.Id);
            opt.ToTable("PC");

            opt.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(50);

            opt.Property(e => e.Weight)
                .HasMaxLength(5);

            opt.Property(e => e.Warranty);

            opt.Property(e => e.CreatedAt);

            opt.Property(e => e.Stock);
        });
        
        modelBuilder.Entity<ComponentType>(opt =>
        {
            opt.HasKey(e => e.Id);
            opt.ToTable("ComponentType");

            opt.Property(e => e.Abbreviation)
                .IsRequired()
                .HasMaxLength(30);

            opt.Property(e => e.FullName)
                .IsRequired()
                .HasMaxLength(150);
        });
        
        modelBuilder.Entity<ComponentManufacturer>(opt =>
        {
            opt.HasKey(e => e.Id);
            opt.ToTable("ComponentManufacturer");

            opt.Property(e => e.Abbreviation)
                .IsRequired()
                .HasMaxLength(30);

            opt.Property(e => e.FullName)
                .IsRequired()
                .HasMaxLength(300);

            opt.Property(e => e.FoundationDate)
                .HasColumnType("date");
        });
        
        modelBuilder.Entity<Component>(opt =>
        {
            opt.HasKey(e => e.Code);
            opt.ToTable("Component");

            opt.Property(e => e.Code)
                .HasColumnType("char(10)")
                .HasMaxLength(10);

            opt.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(300);

            opt.Property(e => e.Description)
                .HasColumnType("nvarchar(max)");

            opt.HasOne(e => e.ComponentManufacturer)
                .WithMany(e => e.Componetns)
                .HasForeignKey(e => e.ComponentManufacturedId);

            opt.HasOne(e => e.ComponentType)
                .WithMany(e => e.Componetns)
                .HasForeignKey(e => e.ComponentTypeId);
        });
        
        modelBuilder.Entity<PCComponent>(opt =>
        {
            opt.HasKey(e => new
            {
                e.PCId,
                e.ComponentCode
            });

            opt.ToTable("PCComponent");

            opt.Property(e => e.ComponentCode)
                .HasColumnType("char(10)")
                .HasMaxLength(10);

            opt.Property(e => e.Amount);

            opt.HasOne(e => e.PC)
                .WithMany(e => e.PCComponents)
                .HasForeignKey(e => e.PCId);

            opt.HasOne(e => e.Component)
                .WithMany(e => e.PCComponents)
                .HasForeignKey(e => e.ComponentCode);
        });
        
        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer
            {
                Id = 1,
                Abbreviation = "INTEL",
                FullName = "Intel Corporation",
                FoundationDate = new DateOnly(1968, 7, 18)
            },
            new ComponentManufacturer
            {
                Id = 2,
                Abbreviation = "AMD",
                FullName = "Advanced Micro Devices",
                FoundationDate = new DateOnly(1969, 5, 1)
            },
            new ComponentManufacturer
            {
                Id = 3,
                Abbreviation = "NVIDIA",
                FullName = "NVIDIA Corporation",
                FoundationDate = new DateOnly(1993, 4, 5)
            }
        );

        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType
            {
                Id = 1,
                Abbreviation = "CPU",
                FullName = "Processor"
            },
            new ComponentType
            {
                Id = 2,
                Abbreviation = "GPU",
                FullName = "Graphics Card"
            },
            new ComponentType
            {
                Id = 3,
                Abbreviation = "RAM",
                FullName = "Memory"
            }
        );

        modelBuilder.Entity<Component>().HasData(
            new Component
            {
                Code = "CPU001",
                Name = "Intel Core i7",
                Description = "13th gen processor",
                ComponentManufacturedId = 1,
                ComponentTypeId = 1
            },
            new Component
            {
                Code = "GPU001",
                Name = "RTX 4070",
                Description = "Gaming GPU",
                ComponentManufacturedId = 3,
                ComponentTypeId = 2
            },
            new Component
            {
                Code = "RAM001",
                Name = "Corsair 16GB",
                Description = "DDR5 RAM",
                ComponentManufacturedId = 2,
                ComponentTypeId = 3
            }
        );

        modelBuilder.Entity<PC>().HasData(
            new PC
            {
                Id = 1,
                Name = "Gaming Beast",
                Weight = 8.5f,
                Warranty = 24,
                CreatedAt = new DateTime(2025, 1, 10),
                Stock = 10
            },
            new PC
            {
                Id = 2,
                Name = "Office PC",
                Weight = 5.2f,
                Warranty = 12,
                CreatedAt = new DateTime(2025, 2, 15),
                Stock = 15
            },
            new PC
            {
                Id = 3,
                Name = "Budget Build",
                Weight = 4.8f,
                Warranty = 12,
                CreatedAt = new DateTime(2025, 3, 1),
                Stock = 8
            }
        );

        modelBuilder.Entity<PCComponent>().HasData(
            new PCComponent
            {
                PCId = 1,
                ComponentCode = "CPU001",
                Amount = 1
            },
            new PCComponent
            {
                PCId = 1,
                ComponentCode = "GPU001",
                Amount = 1
            },
            new PCComponent
            {
                PCId = 2,
                ComponentCode = "RAM001",
                Amount = 2
            }
        );
    }
}