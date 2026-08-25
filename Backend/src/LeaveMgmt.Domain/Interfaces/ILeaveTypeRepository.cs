using LeaveMgmt.Domain.Entities;

namespace LeaveMgmt.Domain.Interfaces;

public interface ILeaveTypeRepository
{
    Task<List<LeaveType>> GetAllActiveAsync();
    Task<LeaveType?> GetByIdAsync(int id);
}
