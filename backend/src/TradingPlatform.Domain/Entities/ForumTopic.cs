using TradingPlatform.Domain.Common;

namespace TradingPlatform.Domain.Entities;

public class ForumTopic : BaseEntity
{
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Category { get; set; }
    public int Views { get; set; } = 0;
    public bool IsPinned { get; set; } = false;
    public bool IsLocked { get; set; } = false;

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual ICollection<ForumReply> Replies { get; set; } = new List<ForumReply>();
}
