using LeaveMgmt.Domain.Entities;
using LeaveMgmt.Domain.Interfaces;
using LeaveMgmt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LeaveMgmt.Infrastructure.Persistence.Repositories;

public class LeaveRequestRepository : ILeaveRequestRepository
{
    private readonly AppDbContext _db;
    public LeaveRequestRepository(AppDbContext db) => _db = db;

    public Task<LeaveRequest?> GetByIdAsync(int id) =>
        _db.LeaveRequests
            .Include(r => r.User)
            .Include(r => r.LeaveType)
            .Include(r => r.ApprovedByUser)
            .FirstOrDefaultAsync(r => r.Id == id);

    public Task<List<LeaveRequest>> GetByUserIdAsync(int userId) =>
        _db.LeaveRequests
            .Include(r => r.LeaveType)
            .Include(r => r.ApprovedByUser)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedDate)
            .ToListAsync();

    public Task<List<LeaveRequest>> GetAllAsync(string? status)
    {
        var q = _db.LeaveRequests
            .Include(r => r.User)
            .Include(r => r.LeaveType)
            .Include(r => r.ApprovedByUser)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
            q = q.Where(r => r.Status == status);

        return q.OrderByDescending(r => r.CreatedDate).ToListAsync();
    }

    public Task<int> CountByUserAndTypeAsync(int userId, int leaveTypeId) =>
        _db.LeaveRequests.CountAsync(r => r.UserId == userId && r.LeaveTypeId == leaveTypeId);

    public async Task AddAsync(LeaveRequest request)
    {
        _db.LeaveRequests.Add(request);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(LeaveRequest request)
    {
        _db.LeaveRequests.Update(request);
        await _db.SaveChangesAsync();
    }
}
