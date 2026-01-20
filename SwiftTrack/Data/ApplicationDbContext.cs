using Microsoft.EntityFrameworkCore;
using DeliveryTrackingSystem.Models;
namespace DeliveryTrackingSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Delivery> Deliveries { get; set; }
        public DbSet<DeliveryRoute> Routes { get; set; }
        public DbSet<ProofOfDelivery> ProofOfDeliveries { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        //public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            //Delivery relationships
            modelBuilder.Entity<Delivery>()
                .HasOne(d => d.Customer)
                .WithMany()
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Delivery>()
                .HasOne(d => d.AssignedAgent)
                .WithMany()
                .HasForeignKey(d => d.AssignedAgentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Delivery Route
            modelBuilder.Entity<DeliveryRoute>()
                .HasOne(r => r.Delivery)
                .WithMany(d => d.Routes)
                .HasForeignKey(r => r.DeliveryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Proof of Delivery
            modelBuilder.Entity<ProofOfDelivery>()
                .HasOne(p => p.Delivery)
                .WithMany(d => d.ProofOfDeliveries)
                .HasForeignKey(p => p.DeliveryId)
                .OnDelete(DeleteBehavior.Cascade);

            ////Notification
            //modelBuilder.Entity<DelNotification>()
            //    .HasOne(n => n.Delivery)
            //    .WithMany(d => d.DelNotifications)
            //    .HasForeignKey(n => n.DeliveryId)
            //    .OnDelete(DeleteBehavior.Cascade);

            //Invoice
            modelBuilder.Entity<Invoice>()
                .HasOne(i => i.Delivery)
                .WithOne(d => d.Invoice)
                .HasForeignKey<Invoice>(i => i.DeliveryId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}