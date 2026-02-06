using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradingPlatform.Application.DTOs.Common;
using TradingPlatform.Application.DTOs.Course;
using TradingPlatform.Application.Interfaces;

namespace TradingPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;
    private readonly ILogger<CoursesController> _logger;

    public CoursesController(ICourseService courseService, ILogger<CoursesController> logger)
    {
        _courseService = courseService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<CourseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCourses([FromQuery] CourseFilterRequest filter)
    {
        var result = await _courseService.GetCoursesAsync(filter);
        return Ok(ApiResponse<PagedResponse<CourseDto>>.SuccessResponse(result));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<CourseDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCourse(int id)
    {
        var course = await _courseService.GetCourseByIdAsync(id);
        if (course == null)
            return NotFound(ApiResponse<CourseDetailDto>.FailureResponse("Course not found"));
        return Ok(ApiResponse<CourseDetailDto>.SuccessResponse(course));
    }

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _courseService.GetCategoriesAsync();
        return Ok(ApiResponse<List<string>>.SuccessResponse(categories));
    }

    [HttpPost]
    [Authorize(Policy = "InstructorOrAdmin")]
    [ProducesResponseType(typeof(ApiResponse<CourseDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateCourse([FromBody] CreateCourseRequest request)
    {
        var instructorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var course = await _courseService.CreateCourseAsync(instructorId, request);
        return CreatedAtAction(nameof(GetCourse), new { id = course.Id },
            ApiResponse<CourseDto>.SuccessResponse(course, "Course created"));
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "InstructorOrAdmin")]
    public async Task<IActionResult> UpdateCourse(int id, [FromBody] UpdateCourseRequest request)
    {
        var course = await _courseService.UpdateCourseAsync(id, request);
        if (course == null)
            return NotFound(ApiResponse<CourseDto>.FailureResponse("Course not found"));
        return Ok(ApiResponse<CourseDto>.SuccessResponse(course, "Course updated"));
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var result = await _courseService.DeleteCourseAsync(id);
        if (!result)
            return NotFound(ApiResponse<bool>.FailureResponse("Course not found"));
        return Ok(ApiResponse<bool>.SuccessResponse(true, "Course deleted"));
    }

    // Module endpoints
    [HttpPost("{courseId}/modules")]
    [Authorize(Policy = "InstructorOrAdmin")]
    public async Task<IActionResult> CreateModule(int courseId, [FromBody] CreateModuleRequest request)
    {
        request.CourseId = courseId;
        var module = await _courseService.CreateModuleAsync(request);
        return CreatedAtAction(nameof(GetCourse), new { id = courseId },
            ApiResponse<ModuleDto>.SuccessResponse(module, "Module created"));
    }

    [HttpPut("modules/{moduleId}")]
    [Authorize(Policy = "InstructorOrAdmin")]
    public async Task<IActionResult> UpdateModule(int moduleId, [FromBody] CreateModuleRequest request)
    {
        var module = await _courseService.UpdateModuleAsync(moduleId, request);
        if (module == null)
            return NotFound(ApiResponse<ModuleDto>.FailureResponse("Module not found"));
        return Ok(ApiResponse<ModuleDto>.SuccessResponse(module, "Module updated"));
    }

    [HttpDelete("modules/{moduleId}")]
    [Authorize(Policy = "InstructorOrAdmin")]
    public async Task<IActionResult> DeleteModule(int moduleId)
    {
        var result = await _courseService.DeleteModuleAsync(moduleId);
        if (!result)
            return NotFound(ApiResponse<bool>.FailureResponse("Module not found"));
        return Ok(ApiResponse<bool>.SuccessResponse(true, "Module deleted"));
    }

    // Lesson endpoints
    [HttpPost("modules/{moduleId}/lessons")]
    [Authorize(Policy = "InstructorOrAdmin")]
    public async Task<IActionResult> CreateLesson(int moduleId, [FromBody] CreateLessonRequest request)
    {
        request.ModuleId = moduleId;
        var lesson = await _courseService.CreateLessonAsync(request);
        return Ok(ApiResponse<LessonDto>.SuccessResponse(lesson, "Lesson created"));
    }

    [HttpGet("lessons/{lessonId}")]
    [Authorize]
    public async Task<IActionResult> GetLesson(int lessonId)
    {
        var lesson = await _courseService.GetLessonByIdAsync(lessonId);
        if (lesson == null)
            return NotFound(ApiResponse<LessonDto>.FailureResponse("Lesson not found"));
        return Ok(ApiResponse<LessonDto>.SuccessResponse(lesson));
    }

    [HttpPut("lessons/{lessonId}")]
    [Authorize(Policy = "InstructorOrAdmin")]
    public async Task<IActionResult> UpdateLesson(int lessonId, [FromBody] CreateLessonRequest request)
    {
        var lesson = await _courseService.UpdateLessonAsync(lessonId, request);
        if (lesson == null)
            return NotFound(ApiResponse<LessonDto>.FailureResponse("Lesson not found"));
        return Ok(ApiResponse<LessonDto>.SuccessResponse(lesson, "Lesson updated"));
    }

    [HttpDelete("lessons/{lessonId}")]
    [Authorize(Policy = "InstructorOrAdmin")]
    public async Task<IActionResult> DeleteLesson(int lessonId)
    {
        var result = await _courseService.DeleteLessonAsync(lessonId);
        if (!result)
            return NotFound(ApiResponse<bool>.FailureResponse("Lesson not found"));
        return Ok(ApiResponse<bool>.SuccessResponse(true, "Lesson deleted"));
    }
}
