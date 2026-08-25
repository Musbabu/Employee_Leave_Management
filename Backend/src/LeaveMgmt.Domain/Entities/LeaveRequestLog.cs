namespace LeaveMgmt.Domain.Entities;

public class LeaveRequestLog
{
    public int Id { get; set; }
    public int LeaveRequestId { get; set; }
    public string Action { get; set; } = ""; // Created | Approved | Rejected
    public string? OldStatus { get; set; }
    public string NewStatus { get; set; } = "";
    public int ActionBy { get; set; }
    public User? ActionByUser { get; set; }
    public string? Remarks { get; set; }
    public DateTime ActionDate { get; set; } = DateTime.UtcNow;
}
