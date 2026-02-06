namespace TradingPlatform.Application.DTOs.Forum;

public class ForumTopicDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? UserProfileImage { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Category { get; set; }
    public int Views { get; set; }
    public int ReplyCount { get; set; }
    public bool IsPinned { get; set; }
    public bool IsLocked { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastReplyAt { get; set; }
}

public class ForumTopicDetailDto : ForumTopicDto
{
    public List<ForumReplyDto> Replies { get; set; } = new();
}

public class CreateTopicRequest
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Category { get; set; }
}

public class ForumReplyDto
{
    public int Id { get; set; }
    public int TopicId { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? UserProfileImage { get; set; }
    public string Content { get; set; } = string.Empty;
    public int Upvotes { get; set; }
    public bool IsAcceptedAnswer { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool HasUpvoted { get; set; }
}

public class CreateReplyRequest
{
    public int TopicId { get; set; }
    public string Content { get; set; } = string.Empty;
}

public class ForumFilterRequest
{
    public string? Search { get; set; }
    public string? Category { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string SortBy { get; set; } = "CreatedAt";
    public bool SortDescending { get; set; } = true;
}
