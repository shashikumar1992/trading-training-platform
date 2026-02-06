using TradingPlatform.Domain.Common;

namespace TradingPlatform.Domain.Entities;

public class ForumReply : BaseEntity
{
    public int TopicId { get; set; }
    public int UserId { get; set; }
    public string Content { get; set; } = string.Empty;
    public int Upvotes { get; set; } = 0;
    public bool IsAcceptedAnswer { get; set; } = false;

    // Navigation properties
    public virtual ForumTopic Topic { get; set; } = null!;
    public virtual User User { get; set; } = null!;
}
