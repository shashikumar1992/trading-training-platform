using TradingPlatform.Domain.Common;

namespace TradingPlatform.Domain.Entities;

public class Enrollment : BaseEntity
{
    public int UserId { get; set; }
    public int CourseId { get; set; }
    public DateTime EnrolledDate { get; set; } = DateTime.UtcNow;
    public decimal ProgressPercentage { get; set; } = 0;
    public bool IsCompleted { get; set; } = false;
    public DateTime? CompletedDate { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Course Course { get; set; } = null!;
}
