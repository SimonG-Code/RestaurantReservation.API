using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Domain.Entities;

namespace RestaurantReservation.DataAccess.Context;

public class RestaurantDbContext : DbContext
{
    public RestaurantDbContext(
        DbContextOptions<RestaurantDbContext> options)
        : base(options)
    {
    }

    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<Table> Tables => Set<Table>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Restaurant
        modelBuilder.Entity<Restaurant>(entity =>
        {
            entity.HasKey(r => r.Id);

            entity.Property(r => r.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(r => r.Address)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(r => r.Phone)
                  .HasMaxLength(30);
        });

        // Table
        modelBuilder.Entity<Table>(entity =>
        {
            entity.HasKey(t => t.Id);

            entity.Property(t => t.Number)
                  .IsRequired();

            entity.Property(t => t.Capacity)
                  .IsRequired();

            entity.HasOne(t => t.Restaurant)
                  .WithMany(r => r.Tables)
                  .HasForeignKey(t => t.RestaurantId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Customer
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.FirstName)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(c => c.LastName)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(c => c.Email)
                  .HasMaxLength(150);

            entity.Property(c => c.Phone)
                  .HasMaxLength(30);
        });

        // Reservation
        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.HasKey(r => r.Id);

            entity.Property(r => r.NumberOfGuests)
                  .IsRequired();

            entity.Property(r => r.ReservationDate)
                  .IsRequired();

            entity.HasOne(r => r.Customer)
                  .WithMany(c => c.Reservations)
                  .HasForeignKey(r => r.CustomerId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(r => r.Table)
                  .WithMany(t => t.Reservations)
                  .HasForeignKey(r => r.TableId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // MenuItem
        modelBuilder.Entity<MenuItem>(entity =>
        {
            entity.HasKey(m => m.Id);

            entity.Property(m => m.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(m => m.Price)
                  .HasColumnType("decimal(18,2)");

            entity.HasOne(m => m.Restaurant)
                  .WithMany(r => r.MenuItems)
                  .HasForeignKey(m => m.RestaurantId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Order
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);

            entity.Property(o => o.TotalAmount)
                  .HasColumnType("decimal(18,2)");

            entity.HasOne(o => o.Reservation)
                  .WithOne(r => r.Order)
                  .HasForeignKey<Order>(o => o.ReservationId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // OrderItem
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(oi => oi.Id);

            entity.Property(oi => oi.UnitPrice)
                  .HasColumnType("decimal(18,2)");

            entity.Property(oi => oi.SubTotal)
                  .HasColumnType("decimal(18,2)");

            entity.HasOne(oi => oi.Order)
                  .WithMany(o => o.OrderItems)
                  .HasForeignKey(oi => oi.OrderId);

            entity.HasOne(oi => oi.MenuItem)
                  .WithMany(m => m.OrderItems)
                  .HasForeignKey(oi => oi.MenuItemId);
        });
    }
}