using TradingPlatform.Domain.Common;

namespace TradingPlatform.Domain.Entities;

public class Certificate : BaseEntity
{
    public int UserId { get; set; }
    public int CourseId { get; set; }
    public string CertificateNumber { get; set; } = string.Empty;
    public DateTime IssuedDate { get; set; } = DateTime.UtcNow;
    public string? CertificateUrl { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Course Course { get; set; } = null!;
}
