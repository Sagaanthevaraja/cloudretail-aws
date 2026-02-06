using Microsoft.EntityFrameworkCore;
using TransactionService.Models;

namespace TransactionService.Data;

public class TransactionDbContext : DbContext
{
    public TransactionDbContext(DbContextOptions<TransactionDbContext> options)
        : base(options)
    {
    }

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.OrderNumber)
                .HasMaxLength(50);
            
            entity.Property(e => e.UserId)
                .HasMaxLength(100)
                .IsRequired();
            
            entity.HasIndex(e => e.OrderNumber)
                .IsUnique();
            
            entity.HasIndex(e => e.UserId);
            
            entity.HasIndex(e => e.Status);
            
            entity.HasIndex(e => e.CreatedAt);

            entity.OwnsOne(e => e.ShippingAddress);
            entity.OwnsOne(e => e.PaymentInfo);

            entity.HasMany(e => e.Items)
                .WithOne()
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.ProductId)
                .HasMaxLength(100)
                .IsRequired();
            
            entity.Property(e => e.ProductName)
                .HasMaxLength(500);
        });
    }
}
