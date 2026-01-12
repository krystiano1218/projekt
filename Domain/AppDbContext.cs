using Microsoft.EntityFrameworkCore;
using Api.Domain.Models;

namespace Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Property> Properties => Set<Property>();
    public DbSet<PropertyPhoto> PropertyPhotos => Set<PropertyPhoto>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<TaskItem> TaskItems => Set<TaskItem>();
    public DbSet<MessageTemplate> MessageTemplates => Set<MessageTemplate>();
    public DbSet<PaymentIntent> PaymentIntents => Set<PaymentIntent>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // PROPERTY → RESERVATIONS
        modelBuilder.Entity<Property>()
            .HasMany(p => p.Reservations)
            .WithOne(r => r.Property!)
            .HasForeignKey(r => r.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);

        // PROPERTY → PHOTOS
        modelBuilder.Entity<Property>()
            .HasMany(p => p.Photos)
            .WithOne(ph => ph.Property!)
            .HasForeignKey(ph => ph.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);

        // RESERVATION → TASKS
        modelBuilder.Entity<Reservation>()
            .HasMany(r => r.Tasks)
            .WithOne(t => t.Reservation!)
            .HasForeignKey(t => t.ReservationId)
            .OnDelete(DeleteBehavior.Cascade);

        // TASKITEM → RESERVATION
        modelBuilder.Entity<TaskItem>()
            .HasOne(t => t.Reservation)
            .WithMany(r => r.Tasks)
            .HasForeignKey(t => t.ReservationId);

        // PAYMENT INTENT
        modelBuilder.Entity<PaymentIntent>()
            .HasOne(p => p.Reservation)
            .WithOne()
            .HasForeignKey<PaymentIntent>(p => p.ReservationId);
    }
}