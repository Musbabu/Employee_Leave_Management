using System.ComponentModel.DataAnnotations;

namespace LeaveMgmt.Application.DTOs;

public record LoginRequestDto(
    [Required(ErrorMessage = "Email is required"), EmailAddress(ErrorMessage = "A valid email is required")]
    string Email,

    [Required(ErrorMessage = "Password is required")]
    string Password);

public record CreateLeaveRequestDto(
    [Range(1, int.MaxValue, ErrorMessage = "Leave type is required")]
    int LeaveTypeId,

    [Required(ErrorMessage = "From date is required")]
    DateTime FromDate,

    [Required(ErrorMessage = "To date is required")]
    DateTime ToDate,

    [Required(ErrorMessage = "Reason is required"), MaxLength(500, ErrorMessage = "Reason cannot exceed 500 characters")]
    string Reason);

public record DecisionDto(
    [Required(ErrorMessage = "Decision is required")]
    string Decision,

    [MaxLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
    string? Remarks);

public record LoginResultDto(string Token, UserDto User);
public record UserDto(int Id, string Name, string Email, string Role);
public record BalanceDto(int LeaveTypeId, string Name, int Used, int Limit, int Remaining);
public record DashboardStatsDto(int Total, int Pending, int Approved, int Rejected, int Employees);

public record LeaveRequestDto(
    int Id, int UserId, string? EmployeeName, int LeaveTypeId, string LeaveTypeName,
    DateTime FromDate, DateTime ToDate, string Reason, string Status,
    string? ManagerRemarks, int? ApprovedBy, string? ApprovedByName,
    DateTime? ActionDate, DateTime CreatedDate);

public record LeaveRequestLogDto(
    int Id, int LeaveRequestId, string Action, string? OldStatus, string NewStatus,
    int ActionBy, string ActionByName, string? Remarks, DateTime ActionDate);