using Microsoft.EntityFrameworkCore;
using FulfillmentService.Models;

namespace FulfillmentService.Data;

public class FulfillmentDbContext : DbContext
{
    public FulfillmentDbContext(DbContextOptions<FulfillmentDbContext> options)
        : base(options)
    {
    }

    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<TrackingEvent> TrackingEvents => Set<TrackingEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Shipment>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.TrackingNumber)
                .HasMaxLength(100)
                .IsRequired();
            
            entity.HasIndex(e => e.TrackingNumber)
                .IsUnique();
            
            entity.HasIndex(e => e.OrderId);
            
            entity.HasIndex(e => e.Status);

            entity.HasMany(e => e.TrackingEvents)
                .WithOne()
                .HasForeignKey(t => t.ShipmentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TrackingEvent>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.HasIndex(e => e.ShipmentId);
            
            entity.HasIndex(e => e.Timestamp);
        });
    }
}
