namespace WorkRecordPro.Core.Entities;

public class Employment
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int EmployerId { get; set; }
    public string Position { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsCurrent { get; set; } = false;
    public string? OfferLetterUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Employer Employer { get; set; } = null!;
    public virtual ICollection<Timesheet> Timesheets { get; set; } = new List<Timesheet>();
    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
}
