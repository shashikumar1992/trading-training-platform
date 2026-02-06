using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradingPlatform.Application.DTOs.Common;
using TradingPlatform.Application.DTOs.Forum;
using TradingPlatform.Application.Interfaces;

namespace TradingPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ForumController : ControllerBase
{
    private readonly IForumService _forumService;
    private readonly ILogger<ForumController> _logger;

    public ForumController(IForumService forumService, ILogger<ForumController> logger)
    {
        _forumService = forumService;
        _logger = logger;
    }

    private int? GetUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return claim != null ? int.Parse(claim) : null;
    }

    [HttpGet("topics")]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<ForumTopicDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTopics([FromQuery] ForumFilterRequest filter)
    {
        var topics = await _forumService.GetTopicsAsync(filter);
        return Ok(ApiResponse<PagedResponse<ForumTopicDto>>.SuccessResponse(topics));
    }

    [HttpGet("topics/{id}")]
    [ProducesResponseType(typeof(ApiResponse<ForumTopicDetailDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTopic(int id)
    {
        await _forumService.IncrementViewCountAsync(id);
        var topic = await _forumService.GetTopicByIdAsync(id, GetUserId());
        if (topic == null)
            return NotFound(ApiResponse<ForumTopicDetailDto>.FailureResponse("Topic not found"));
        return Ok(ApiResponse<ForumTopicDetailDto>.SuccessResponse(topic));
    }

    [HttpGet("categories")]
    [ProducesResponseType(typeof(ApiResponse<List<string>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _forumService.GetCategoriesAsync();
        return Ok(ApiResponse<List<string>>.SuccessResponse(categories));
    }

    [HttpPost("topics")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<ForumTopicDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateTopic([FromBody] CreateTopicRequest request)
    {
        var userId = GetUserId()!.Value;
        var topic = await _forumService.CreateTopicAsync(userId, request);
        return CreatedAtAction(nameof(GetTopic), new { id = topic.Id },
            ApiResponse<ForumTopicDto>.SuccessResponse(topic, "Topic created"));
    }

    [HttpDelete("topics/{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteTopic(int id)
    {
        var result = await _forumService.DeleteTopicAsync(id);
        if (!result)
            return NotFound(ApiResponse<bool>.FailureResponse("Topic not found"));
        return Ok(ApiResponse<bool>.SuccessResponse(true, "Topic deleted"));
    }

    [HttpPost("topics/{topicId}/replies")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<ForumReplyDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateReply(int topicId, [FromBody] CreateReplyRequest request)
    {
        request.TopicId = topicId;
        var userId = GetUserId()!.Value;
        var reply = await _forumService.CreateReplyAsync(userId, request);
        return Ok(ApiResponse<ForumReplyDto>.SuccessResponse(reply, "Reply added"));
    }

    [HttpDelete("replies/{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteReply(int id)
    {
        var result = await _forumService.DeleteReplyAsync(id);
        if (!result)
            return NotFound(ApiResponse<bool>.FailureResponse("Reply not found"));
        return Ok(ApiResponse<bool>.SuccessResponse(true, "Reply deleted"));
    }

    [HttpPost("replies/{id}/upvote")]
    [Authorize]
    public async Task<IActionResult> UpvoteReply(int id)
    {
        var userId = GetUserId()!.Value;
        var result = await _forumService.UpvoteReplyAsync(userId, id);
        return Ok(ApiResponse<bool>.SuccessResponse(result, result ? "Upvoted" : "Upvote removed"));
    }

    [HttpPost("topics/{topicId}/replies/{replyId}/accept")]
    [Authorize]
    public async Task<IActionResult> AcceptAnswer(int topicId, int replyId)
    {
        var userId = GetUserId()!.Value;
        var result = await _forumService.MarkAsAcceptedAnswerAsync(topicId, replyId, userId);
        if (!result)
            return BadRequest(ApiResponse<bool>.FailureResponse("Cannot accept this answer"));
        return Ok(ApiResponse<bool>.SuccessResponse(true, "Answer accepted"));
    }
}
