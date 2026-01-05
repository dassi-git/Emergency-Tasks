using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<TaskItem> Tasks { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TaskItem>(b =>
            {
                b.ToTable("UrgentTasks");
                b.HasKey(t => t.Id);
                b.Property(t => t.Description).IsRequired().HasMaxLength(1000);
                b.Property(t => t.Priority).IsRequired();
                b.Property(t => t.IsHandled).IsRequired();
                b.Property(t => t.Location).HasMaxLength(255);

                // CreatedAt is non-nullable DateTime in the model — mark as required
                // and give a SQL Server default so DB can populate when needed.
                b.Property(t => t.CreatedAt)
                 .IsRequired()
                 .HasDefaultValueSql("GETUTCDATE()");
            });

            // Seed 5 rows (some Priority = 5, some IsHandled = true)
            modelBuilder.Entity<TaskItem>().HasData(
                new TaskItem { Id = 1, Description = "Power outage in server room", Priority = 5, IsHandled = false, Location = "Data Center - Rack 3", CreatedAt = new DateTime(2026, 1, 05, 08, 0, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 2, Description = "Leaking pipe in 2nd floor restroom", Priority = 4, IsHandled = true, Location = "2nd Floor Restroom", CreatedAt = new DateTime(2026, 1, 04, 09, 30, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 3, Description = "Critical security alarm triggered", Priority = 5, IsHandled = true, Location = "Main Entrance", CreatedAt = new DateTime(2026, 1, 03, 12, 15, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 4, Description = "Elevator stuck between floors", Priority = 5, IsHandled = false, Location = "Building A - Elevator 2", CreatedAt = new DateTime(2026, 1, 05, 07, 45, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 5, Description = "Printer jam blocking shipments", Priority = 2, IsHandled = false, Location = "Shipping Department", CreatedAt = new DateTime(2026, 1, 02, 10, 0, 0, DateTimeKind.Utc) }
            );
        }
    }
}