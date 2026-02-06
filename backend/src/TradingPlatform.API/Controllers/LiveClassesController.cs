using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradingPlatform.Application.DTOs.Common;
using TradingPlatform.Application.DTOs.LiveClass;
using TradingPlatform.Application.Interfaces;

namespace TradingPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LiveClassesController : ControllerBase
{
    private readonly ILiveClassService _liveClassService;
    private readonly ILogger<LiveClassesController> _logger;

    public LiveClassesController(ILiveClassService liveClassService, ILogger<LiveClassesController> logger)
    {
        _liveClassService = liveClassService;
        _logger = logger;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("upcoming")]
    [ProducesResponseType(typeof(ApiResponse<List<LiveClassDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUpcomingClasses([FromQuery] int? courseId = null)
    {
        var classes = await _liveClassService.GetUpcomingClassesAsync(courseId);
        return Ok(ApiResponse<List<LiveClassDto>>.SuccessResponse(classes));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<LiveClassDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetClass(int id)
    {
        var liveClass = await _liveClassService.GetClassByIdAsync(id);
        if (liveClass == null)
            return NotFound(ApiResponse<LiveClassDto>.FailureResponse("Class not found"));
        return Ok(ApiResponse<LiveClassDto>.SuccessResponse(liveClass));
    }

    [HttpPost]
    [Authorize(Policy = "InstructorOrAdmin")]
    [ProducesResponseType(typeof(ApiResponse<LiveClassDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateClass([FromBody] CreateLiveClassRequest request)
    {
        var instructorId = GetUserId();
        var liveClass = await _liveClassService.CreateClassAsync(instructorId, request);
        return CreatedAtAction(nameof(GetClass), new { id = liveClass.Id },
            ApiResponse<LiveClassDto>.SuccessResponse(liveClass, "Class scheduled"));
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "InstructorOrAdmin")]
    public async Task<IActionResult> UpdateClass(int id, [FromBody] UpdateLiveClassRequest request)
    {
        var liveClass = await _liveClassService.UpdateClassAsync(id, request);
        if (liveClass == null)
            return NotFound(ApiResponse<LiveClassDto>.FailureResponse("Class not found"));
        return Ok(ApiResponse<LiveClassDto>.SuccessResponse(liveClass, "Class updated"));
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "InstructorOrAdmin")]
    public async Task<IActionResult> DeleteClass(int id)
    {
        var result = await _liveClassService.DeleteClassAsync(id);
        if (!result)
            return NotFound(ApiResponse<bool>.FailureResponse("Class not found"));
        return Ok(ApiResponse<bool>.SuccessResponse(true, "Class deleted"));
    }

    [HttpPost("{id}/join")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<JoinClassResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> JoinClass(int id)
    {
        try
        {
            var response = await _liveClassService.JoinClassAsync(GetUserId(), id);
            return Ok(ApiResponse<JoinClassResponse>.SuccessResponse(response));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<JoinClassResponse>.FailureResponse(ex.Message));
        }
    }

    [HttpGet("my-classes")]
    [Authorize(Policy = "InstructorOrAdmin")]
    [ProducesResponseType(typeof(ApiResponse<List<LiveClassDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyClasses()
    {
        var classes = await _liveClassService.GetInstructorClassesAsync(GetUserId());
        return Ok(ApiResponse<List<LiveClassDto>>.SuccessResponse(classes));
    }
}
