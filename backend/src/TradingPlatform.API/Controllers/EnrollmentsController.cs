using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradingPlatform.Application.DTOs.Common;
using TradingPlatform.Application.DTOs.Enrollment;
using TradingPlatform.Application.Interfaces;

namespace TradingPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EnrollmentsController : ControllerBase
{
    private readonly IEnrollmentService _enrollmentService;
    private readonly ILogger<EnrollmentsController> _logger;

    public EnrollmentsController(IEnrollmentService enrollmentService, ILogger<EnrollmentsController> logger)
    {
        _enrollmentService = enrollmentService;
        _logger = logger;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<EnrollmentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Enroll([FromBody] EnrollRequest request)
    {
        try
        {
            var enrollment = await _enrollmentService.EnrollAsync(GetUserId(), request.CourseId);
            return Ok(ApiResponse<EnrollmentDto>.SuccessResponse(enrollment, "Enrolled successfully"));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<EnrollmentDto>.FailureResponse(ex.Message));
        }
    }

    [HttpGet("my-courses")]
    [ProducesResponseType(typeof(ApiResponse<List<EnrollmentDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyEnrollments()
    {
        var enrollments = await _enrollmentService.GetUserEnrollmentsAsync(GetUserId());
        return Ok(ApiResponse<List<EnrollmentDto>>.SuccessResponse(enrollments));
    }

    [HttpGet("{courseId}/progress")]
    [ProducesResponseType(typeof(ApiResponse<List<UserProgressDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCourseProgress(int courseId)
    {
        var progress = await _enrollmentService.GetCourseProgressAsync(GetUserId(), courseId);
        return Ok(ApiResponse<List<UserProgressDto>>.SuccessResponse(progress));
    }

    [HttpPost("progress")]
    [ProducesResponseType(typeof(ApiResponse<UserProgressDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateProgress([FromBody] UpdateProgressRequest request)
    {
        var progress = await _enrollmentService.UpdateProgressAsync(GetUserId(), request);
        return Ok(ApiResponse<UserProgressDto>.SuccessResponse(progress, "Progress updated"));
    }

    [HttpGet("continue-watching")]
    [ProducesResponseType(typeof(ApiResponse<List<ContinueWatchingDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetContinueWatching([FromQuery] int limit = 5)
    {
        var items = await _enrollmentService.GetContinueWatchingAsync(GetUserId(), limit);
        return Ok(ApiResponse<List<ContinueWatchingDto>>.SuccessResponse(items));
    }

    [HttpGet("{courseId}/is-enrolled")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> IsEnrolled(int courseId)
    {
        var isEnrolled = await _enrollmentService.IsEnrolledAsync(GetUserId(), courseId);
        return Ok(ApiResponse<bool>.SuccessResponse(isEnrolled));
    }
}
