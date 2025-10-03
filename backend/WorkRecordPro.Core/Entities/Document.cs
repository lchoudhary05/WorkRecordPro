namespace WorkRecordPro.Core.Entities;

public class Document
{
    public int Id { get; set; }
    public int EmploymentId { get; set; }
    public DocumentType Type { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string MimeType { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual Employment Employment { get; set; } = null!;
}

public enum DocumentType
{
    Timesheet,
    Paystub,
    OfferLetter,
    EAD,
    Other
}
