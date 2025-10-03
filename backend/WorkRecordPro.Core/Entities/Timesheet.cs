namespace WorkRecordPro.Core.Entities;

public class Timesheet
{
    public int Id { get; set; }
    public int EmploymentId { get; set; }
    public DateTime WeekStarting { get; set; }
    public DateTime WeekEnding { get; set; }
    public decimal TotalHours { get; set; }
    public TimesheetStatus Status { get; set; } = TimesheetStatus.Draft;
    public DateTime? SubmittedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? ApprovedBy { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual Employment Employment { get; set; } = null!;
    public virtual ICollection<TimesheetEntry> Entries { get; set; } = new List<TimesheetEntry>();
}

public enum TimesheetStatus
{
    Draft,
    Submitted,
    Approved,
    Rejected
}
