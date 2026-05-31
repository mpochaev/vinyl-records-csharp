using Microsoft.EntityFrameworkCore;
using vinyl_store.net.model;

namespace vinyl_store.net.database;

/// <summary>
/// Контекст базы данных магазина.
/// DbSet-поля соответствуют таблицам PostgreSQL.
/// </summary>
public class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options)
{
    public DbSet<VinylRecord> VinylRecords { get; set; } = null!;
    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<VinylOrder> Orders { get; set; } = null!;
    public DbSet<OrderItem> OrderItems { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VinylRecord>(entity =>
        {
            entity.ToTable("vinyl_records");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Artist).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Genre).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Pressing).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Condition).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Price).HasPrecision(18, 2);
            entity.HasIndex(x => x.Genre);
            entity.HasIndex(x => new { x.Artist, x.Title });
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("customers");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(300).IsRequired();
            entity.Property(x => x.FavoriteGenre).HasMaxLength(80).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<VinylOrder>(entity =>
        {
            entity.ToTable("vinyl_orders");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.CustomerName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Total).HasPrecision(18, 2);
            entity.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();
            entity.Property(x => x.Comment).HasMaxLength(500);
            entity.HasIndex(x => x.CustomerId);

            entity.HasOne(x => x.Customer)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("order_items");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Quantity).IsRequired();
            entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
            entity.Property(x => x.RecordTitle).HasMaxLength(200).IsRequired();
            entity.Property(x => x.RecordArtist).HasMaxLength(200).IsRequired();
            entity.HasIndex(x => x.OrderId);
            entity.HasIndex(x => x.RecordId);
            entity.HasOne(x => x.Order)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Record)
                .WithMany(x => x.OrderItems)
                .HasForeignKey(x => x.RecordId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
