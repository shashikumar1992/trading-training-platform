using TradingPlatform.Domain.Common;

namespace TradingPlatform.Domain.Entities;

public class UserProgress : BaseEntity
{
    public int UserId { get; set; }
    public int LessonId { get; set; }
    public bool IsCompleted { get; set; } = false;
    public int LastPositionSeconds { get; set; } = 0;
    public DateTime LastAccessed { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Lesson Lesson { get; set; } = null!;
}
