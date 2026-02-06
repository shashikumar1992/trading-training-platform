using TradingPlatform.Application.DTOs.Common;
using TradingPlatform.Application.DTOs.Forum;

namespace TradingPlatform.Application.Interfaces;

public interface IForumService
{
    Task<PagedResponse<ForumTopicDto>> GetTopicsAsync(ForumFilterRequest filter);
    Task<ForumTopicDetailDto?> GetTopicByIdAsync(int topicId, int? currentUserId = null);
    Task<ForumTopicDto> CreateTopicAsync(int userId, CreateTopicRequest request);
    Task<bool> DeleteTopicAsync(int topicId);
    Task<ForumReplyDto> CreateReplyAsync(int userId, CreateReplyRequest request);
    Task<bool> DeleteReplyAsync(int replyId);
    Task<bool> UpvoteReplyAsync(int userId, int replyId);
    Task<bool> MarkAsAcceptedAnswerAsync(int topicId, int replyId, int userId);
    Task<List<string>> GetCategoriesAsync();
    Task IncrementViewCountAsync(int topicId);
}
