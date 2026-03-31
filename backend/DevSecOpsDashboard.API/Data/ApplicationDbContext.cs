using DevSecOpsDashboard.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DevSecOpsDashboard.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Vulnerability> Vulnerabilities { get; set; }
        public DbSet<Deployment> Deployments { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<EnvironmentHealth> EnvironmentHealth { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User relationships
            modelBuilder.Entity<User>()
                .HasMany(u => u.AuditLogs)
                .WithOne(a => a.User)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Vulnerability relationships
            modelBuilder.Entity<Vulnerability>()
                .HasOne(v => v.AssignedTo)
                .WithMany()
                .HasForeignKey(v => v.AssignedToId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Vulnerability>()
                .HasOne(v => v.ResolvedBy)
                .WithMany()
                .HasForeignKey(v => v.ResolvedById)
                .OnDelete(DeleteBehavior.SetNull);

            // Deployment relationships
            modelBuilder.Entity<Deployment>()
                .HasOne(d => d.DeployedBy)
                .WithMany()
                .HasForeignKey(d => d.DeployedById)
                .OnDelete(DeleteBehavior.SetNull);

            // Indexes for performance
            modelBuilder.Entity<Vulnerability>().HasIndex(v => v.Status);
            modelBuilder.Entity<Vulnerability>().HasIndex(v => v.Severity);
            modelBuilder.Entity<Deployment>().HasIndex(d => d.Environment);
            modelBuilder.Entity<Deployment>().HasIndex(d => d.Status);
            modelBuilder.Entity<AuditLog>().HasIndex(a => a.Timestamp);
        }
    }
}