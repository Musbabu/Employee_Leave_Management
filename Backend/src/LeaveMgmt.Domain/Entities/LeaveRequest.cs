namespace LeaveMgmt.Domain.Entities;

public class LeaveRequest
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public int LeaveTypeId { get; set; }
    public LeaveType? LeaveType { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public string Reason { get; set; } = "";
    public string Status { get; set; } = "Pending"; // Pending | Approved | Rejected
    public string? ManagerRemarks { get; set; }
    public int? ApprovedBy { get; set; }
    public User? ApprovedByUser { get; set; }
    public DateTime? ActionDate { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}
