
using Microsoft.EntityFrameworkCore;
using Smart_Building.Models;

namespace Smart_Building.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Building> Buildings { get; set; }
        public DbSet<Floor> Floors { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<DeviceType> DeviceTypes { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<DeviceReading> DeviceReadings { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<Alert> Alerts { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<AutomationRule> AutomationRules { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Prediction> Predictions { get; set; }
        public DbSet<BuildingScore> BuildingScores { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Building -> Floors
            modelBuilder.Entity<Floor>()
                .HasOne(f => f.Building)
                .WithMany(b => b.Floors)
                .HasForeignKey(f => f.BuildingId);

            // Floor -> Rooms
            modelBuilder.Entity<Room>()
                .HasOne(r => r.Floor)
                .WithMany(f => f.Rooms)
                .HasForeignKey(r => r.FloorId);

            // Room -> Devices
            modelBuilder.Entity<Device>()
                .HasOne(d => d.Room)
                .WithMany(r => r.Devices)
                .HasForeignKey(d => d.RoomId);

            // DeviceType -> Devices
            modelBuilder.Entity<Device>()
                .HasOne(d => d.DeviceType)
                .WithMany(t => t.Devices)
                .HasForeignKey(d => d.TypeId);

            // Device -> DeviceReadings
            modelBuilder.Entity<DeviceReading>()
                .HasOne(r => r.Device)
                .WithMany(d => d.DeviceReadings)
                .HasForeignKey(r => r.DeviceId);

            // Device -> Schedules
            modelBuilder.Entity<Schedule>()
                .HasOne(s => s.Device)
                .WithMany(d => d.Schedules)
                .HasForeignKey(s => s.DeviceId);

            // Device -> Alerts
            modelBuilder.Entity<Alert>()
                .HasOne(a => a.Device)
                .WithMany(d => d.Alerts)
                .HasForeignKey(a => a.DeviceId);

            // User -> AuditLogs
            modelBuilder.Entity<AuditLog>()
                .HasOne(a => a.User)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(a => a.UserId);

            // Device -> AuditLogs
            modelBuilder.Entity<AuditLog>()
                .HasOne(a => a.Device)
                .WithMany(d => d.AuditLogs)
                .HasForeignKey(a => a.DeviceId);

            // Room -> AutomationRules
            modelBuilder.Entity<AutomationRule>()
                .HasOne(a => a.Room)
                .WithMany(r => r.AutomationRules)
                .HasForeignKey(a => a.RoomId);

            // Building -> Reports
            modelBuilder.Entity<Report>()
                .HasOne(r => r.Building)
                .WithMany(b => b.Reports)
                .HasForeignKey(r => r.BuildingId);

            // Building -> Predictions
            modelBuilder.Entity<Prediction>()
                .HasOne(p => p.Building)
                .WithMany(b => b.Predictions)
                .HasForeignKey(p => p.BuildingId);

            // Building -> BuildingScores
            modelBuilder.Entity<BuildingScore>()
                .HasOne(s => s.Building)
                .WithMany(b => b.BuildingScores)
                .HasForeignKey(s => s.BuildingId);

            // Decimal precision
            modelBuilder.Entity<DeviceReading>()
                .Property(r => r.Value)
                .HasPrecision(18, 2);

            modelBuilder.Entity<AutomationRule>()
                .Property(a => a.Threshold)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Report>()
                .Property(r => r.TotalKwh)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Report>()
                .Property(r => r.SavedKwh)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Prediction>()
                .Property(p => p.PredictedKwh)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Prediction>()
                .Property(p => p.ActualKwh)
                .HasPrecision(18, 2);

            modelBuilder.Entity<BuildingScore>()
                .Property(s => s.Score)
                .HasPrecision(5, 2);

            modelBuilder.Entity<BuildingScore>()
                .Property(s => s.ConsumptionPts)
                .HasPrecision(5, 2);

            modelBuilder.Entity<BuildingScore>()
                .Property(s => s.UptimePts)
                .HasPrecision(5, 2);

            modelBuilder.Entity<BuildingScore>()
                .Property(s => s.AlertsPts)
                .HasPrecision(5, 2);
        }
    }
}
