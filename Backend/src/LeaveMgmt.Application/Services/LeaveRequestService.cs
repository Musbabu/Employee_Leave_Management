using LeaveMgmt.Application.DTOs;
using LeaveMgmt.Application.Interfaces;
using LeaveMgmt.Domain.Entities;
using LeaveMgmt.Domain.Interfaces;

namespace LeaveMgmt.Application.Services;

public class LeaveRequestService : ILeaveRequestService
{
    private readonly ILeaveRequestRepository _requests;
    private readonly ILeaveRequestLogRepository _logs;
    private readonly ILeaveTypeRepository _leaveTypes;
    private readonly IUserRepository _users;
    private const int MaxRequestsPerType = 5;

    public LeaveRequestService(
        ILeaveRequestRepository requests,
        ILeaveRequestLogRepository logs,
        ILeaveTypeRepository leaveTypes,
        IUserRepository users)
    {
        _requests = requests;
        _logs = logs;
        _leaveTypes = leaveTypes;
        _users = users;
    }

    private static LeaveRequestDto ToDto(LeaveRequest r) => new(
        r.Id, r.UserId, r.User?.Name, r.LeaveTypeId, r.LeaveType?.Name ?? "",
        r.FromDate, r.ToDate, r.Reason, r.Status,
        r.ManagerRemarks, r.ApprovedBy, r.ApprovedByUser?.Name,
        r.ActionDate, r.CreatedDate);

    private static LeaveRequestLogDto ToDto(LeaveRequestLog l) => new(
        l.Id, l.LeaveRequestId, l.Action, l.OldStatus, l.NewStatus,
        l.ActionBy, l.ActionByUser?.Name ?? "", l.Remarks, l.ActionDate);

    public async Task<LeaveRequestDto> CreateAsync(int userId, CreateLeaveRequestDto dto)
    {
        if (dto.ToDate < dto.FromDate)
            throw new InvalidOperationException("To date cannot be before From date");

        var leaveType = await _leaveTypes.GetByIdAsync(dto.LeaveTypeId);
        if (leaveType == null || !leaveType.IsActive)
            throw new InvalidOperationException("Selected leave type is invalid");

        var count = await _requests.CountByUserAndTypeAsync(userId, dto.LeaveTypeId);
        if (count >= MaxRequestsPerType)
            throw new InvalidOperationException($"Limit of {MaxRequestsPerType} requests reached for this leave type");

        var entity = new LeaveRequest
        {
            UserId = userId,
            LeaveTypeId = dto.LeaveTypeId,
            FromDate = dto.FromDate,
            ToDate = dto.ToDate,
            Reason = dto.Reason,
            Status = "Pending"
        };
        await _requests.AddAsync(entity);

        await _logs.AddAsync(new LeaveRequestLog
        {
            LeaveRequestId = entity.Id,
            Action = "Created",
            OldStatus = null,
            NewStatus = "Pending",
            ActionBy = userId
        });

        // Re-fetch with includes so the DTO has LeaveTypeName etc. populated
        var full = await _requests.GetByIdAsync(entity.Id);
        return ToDto(full!);
    }

    public async Task<LeaveRequestDto> DecideAsync(int requestId, int managerId, DecisionDto dto)
    {
        if (dto.Decision != "Approved" && dto.Decision != "Rejected")
            throw new InvalidOperationException("Decision must be Approved or Rejected");

        var req = await _requests.GetByIdAsync(requestId)
            ?? throw new KeyNotFoundException("Request not found");
        if (req.Status != "Pending")
            throw new InvalidOperationException("Request already actioned");
        if (dto.Decision == "Rejected" && string.IsNullOrWhiteSpace(dto.Remarks))
            throw new InvalidOperationException("Remarks are required when rejecting a request");

        var oldStatus = req.Status;
        req.Status = dto.Decision;
        req.ApprovedBy = managerId;
        req.ManagerRemarks = dto.Remarks;
        req.ActionDate = DateTime.UtcNow;
        await _requests.UpdateAsync(req);

        await _logs.AddAsync(new LeaveRequestLog
        {
            LeaveRequestId = req.Id,
            Action = dto.Decision,
            OldStatus = oldStatus,
            NewStatus = dto.Decision,
            ActionBy = managerId,
            Remarks = dto.Remarks
        });

        var full = await _requests.GetByIdAsync(req.Id);
        return ToDto(full!);
    }

    public async Task<List<BalanceDto>> GetBalanceAsync(int userId)
    {
        var types = await _leaveTypes.GetAllActiveAsync();
        var result = new List<BalanceDto>();
        foreach (var t in types)
        {
            var used = await _requests.CountByUserAndTypeAsync(userId, t.Id);
            result.Add(new BalanceDto(t.Id, t.Name, used, MaxRequestsPerType, MaxRequestsPerType - used));
        }
        return result;
    }

    public async Task<List<LeaveRequestDto>> GetMineAsync(int userId) =>
        (await _requests.GetByUserIdAsync(userId)).Select(ToDto).ToList();

    public async Task<List<LeaveRequestDto>> GetAllAsync(string? status) =>
        (await _requests.GetAllAsync(status)).Select(ToDto).ToList();

    public async Task<List<LeaveRequestLogDto>> GetLogsAsync(int requestId) =>
        (await _logs.GetByRequestIdAsync(requestId)).Select(ToDto).ToList();

    public async Task<DashboardStatsDto> GetStatsAsync()
    {
        var all = await _requests.GetAllAsync(null);
        var employees = await _users.CountByRoleAsync("Employee");
        return new DashboardStatsDto(
            all.Count,
            all.Count(r => r.Status == "Pending"),
            all.Count(r => r.Status == "Approved"),
            all.Count(r => r.Status == "Rejected"),
            employees
        );
    }
}
