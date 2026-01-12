using Microsoft.AspNetCore.Identity;

using AssetManagement.DataModel;
using AssetManagement.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AssetManagement.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }


        public DbSet<Asset> Assets { get; set; }
        public DbSet<DistributedAsset> DistributedAssets { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<QRCode> QRCodes { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<MaintenanceRequest> MaintenanceRequests { get; set; }
        public DbSet<MaintenanceAssignment> MaintenanceAssignments { get; set; }
        public DbSet<MaintenanceReport> MaintenanceReports { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<MaintenanceAssignment>()
                .HasOne(ma => ma.MaintenanceRequest)
                .WithMany()
                .HasForeignKey(ma => ma.MaintenanceRequestId)
                .OnDelete(DeleteBehavior.Restrict); // 🔴 IMPORTANT

            modelBuilder.Entity<MaintenanceAssignment>()
                .HasOne(ma => ma.Engineer)
                .WithMany()
                .HasForeignKey(ma => ma.EngineerId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<MaintenanceReport>()
                .HasOne(mr => mr.Engineer)
                .WithMany()
                .HasForeignKey(mr => mr.EngineerId)
                .OnDelete(DeleteBehavior.Restrict);

        }


    }
}
