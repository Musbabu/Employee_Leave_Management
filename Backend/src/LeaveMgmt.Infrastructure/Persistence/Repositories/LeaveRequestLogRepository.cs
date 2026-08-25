using LeaveMgmt.Domain.Entities;
using LeaveMgmt.Domain.Interfaces;
using LeaveMgmt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LeaveMgmt.Infrastructure.Persistence.Repositories;

public class LeaveRequestLogRepository : ILeaveRequestLogRepository
{
    private readonly AppDbContext _db;
    public LeaveRequestLogRepository(AppDbContext db) => _db = db;

    public async Task AddAsync(LeaveRequestLog log)
    {
        _db.LeaveRequestLogs.Add(log);
        await _db.SaveChangesAsync();
    }

    public Task<List<LeaveRequestLog>> GetByRequestIdAsync(int leaveRequestId) =>
        _db.LeaveRequestLogs
            .Include(l => l.ActionByUser)
            .Where(l => l.LeaveRequestId == leaveRequestId)
            .OrderBy(l => l.ActionDate)
            .ToListAsync();
}
