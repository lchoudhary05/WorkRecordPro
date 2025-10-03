using Microsoft.AspNetCore.Identity;

namespace WorkRecordPro.Core.Entities;

public class User : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsEmailVerified { get; set; } = false;

    // Navigation properties
    public virtual ICollection<Employment> Employments { get; set; } = new List<Employment>();
    public virtual ICollection<EAD> EADs { get; set; } = new List<EAD>();
}
