using LeaveMgmt.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LeaveMgmt.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<LeaveRequestLog> LeaveRequestLogs => Set<LeaveRequestLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

        modelBuilder.Entity<LeaveRequest>()
            .HasOne(r => r.User).WithMany().HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<LeaveRequest>()
            .HasOne(r => r.ApprovedByUser).WithMany().HasForeignKey(r => r.ApprovedBy).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<LeaveRequest>()
            .HasOne(r => r.LeaveType).WithMany().HasForeignKey(r => r.LeaveTypeId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<LeaveRequestLog>()
            .HasOne(l => l.ActionByUser).WithMany().HasForeignKey(l => l.ActionBy).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LeaveType>().HasData(
            new LeaveType { Id = 1, Name = "Casual", IsActive = true },
            new LeaveType { Id = 2, Name = "Sick", IsActive = true },
            new LeaveType { Id = 3, Name = "Annual", IsActive = true }
        );
    }
}
