using LeaveMgmt.Domain.Entities;

namespace LeaveMgmt.Domain.Interfaces;

public interface ILeaveRequestLogRepository
{
    Task AddAsync(LeaveRequestLog log);
    Task<List<LeaveRequestLog>> GetByRequestIdAsync(int leaveRequestId);
}
