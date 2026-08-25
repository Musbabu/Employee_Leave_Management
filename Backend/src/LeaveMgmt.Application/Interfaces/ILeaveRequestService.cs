using LeaveMgmt.Application.DTOs;
using LeaveMgmt.Domain.Entities;

namespace LeaveMgmt.Application.Interfaces;

public interface ILeaveRequestService
{
    Task<LeaveRequestDto> CreateAsync(int userId, CreateLeaveRequestDto dto);
    Task<LeaveRequestDto> DecideAsync(int requestId, int managerId, DecisionDto dto);
    Task<List<BalanceDto>> GetBalanceAsync(int userId);
    Task<List<LeaveRequestDto>> GetMineAsync(int userId);
    Task<List<LeaveRequestDto>> GetAllAsync(string? status);
    Task<List<LeaveRequestLogDto>> GetLogsAsync(int requestId);
    Task<DashboardStatsDto> GetStatsAsync();
}
