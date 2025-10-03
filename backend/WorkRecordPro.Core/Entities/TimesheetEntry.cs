namespace WorkRecordPro.Core.Entities;

public class TimesheetEntry
{
    public int Id { get; set; }
    public int TimesheetId { get; set; }
    public DateTime Date { get; set; }
    public decimal HoursWorked { get; set; }
    public string? Description { get; set; }

    // Navigation properties
    public virtual Timesheet Timesheet { get; set; } = null!;
}
