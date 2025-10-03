namespace WorkRecordPro.Core.Entities;

public class EAD
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string DocumentNumber { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public EADStatus Status { get; set; } = EADStatus.Active;
    public string? DocumentUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual User User { get; set; } = null!;
}

public enum EADStatus
{
    Active,
    Expired,
    Renewed,
    Revoked
}
