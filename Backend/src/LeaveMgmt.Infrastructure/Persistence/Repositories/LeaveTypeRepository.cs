using LeaveMgmt.Domain.Entities;
using LeaveMgmt.Domain.Interfaces;
using LeaveMgmt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LeaveMgmt.Infrastructure.Persistence.Repositories;

public class LeaveTypeRepository : ILeaveTypeRepository
{
    private readonly AppDbContext _db;
    public LeaveTypeRepository(AppDbContext db) => _db = db;

    public Task<List<LeaveType>> GetAllActiveAsync() =>
        _db.LeaveTypes.Where(t => t.IsActive).ToListAsync();

    public Task<LeaveType?> GetByIdAsync(int id) =>
        _db.LeaveTypes.FirstOrDefaultAsync(t => t.Id == id);
}
