using LeaveMgmt.Domain.Entities;

namespace LeaveMgmt.Domain.Interfaces;

public interface ILeaveRequestRepository
{
    Task<LeaveRequest?> GetByIdAsync(int id);
    Task<List<LeaveRequest>> GetByUserIdAsync(int userId);
    Task<List<LeaveRequest>> GetAllAsync(string? status);
    Task<int> CountByUserAndTypeAsync(int userId, int leaveTypeId);
    Task AddAsync(LeaveRequest request);
    Task UpdateAsync(LeaveRequest request);
}
