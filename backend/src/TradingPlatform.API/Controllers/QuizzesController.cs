using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradingPlatform.Application.DTOs.Common;
using TradingPlatform.Application.DTOs.Quiz;
using TradingPlatform.Application.Interfaces;

namespace TradingPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class QuizzesController : ControllerBase
{
    private readonly IQuizService _quizService;
    private readonly ILogger<QuizzesController> _logger;

    public QuizzesController(IQuizService quizService, ILogger<QuizzesController> logger)
    {
        _quizService = quizService;
        _logger = logger;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("lesson/{lessonId}")]
    [ProducesResponseType(typeof(ApiResponse<QuizDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetQuizByLesson(int lessonId)
    {
        var quiz = await _quizService.GetQuizByLessonIdAsync(lessonId);
        if (quiz == null)
            return NotFound(ApiResponse<QuizDto>.FailureResponse("Quiz not found"));
        return Ok(ApiResponse<QuizDto>.SuccessResponse(quiz));
    }

    [HttpPost]
    [Authorize(Policy = "InstructorOrAdmin")]
    [ProducesResponseType(typeof(ApiResponse<QuizDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateQuiz([FromBody] CreateQuizRequest request)
    {
        var quiz = await _quizService.CreateQuizAsync(request);
        return CreatedAtAction(nameof(GetQuizByLesson), new { lessonId = quiz.LessonId },
            ApiResponse<QuizDto>.SuccessResponse(quiz, "Quiz created"));
    }

    [HttpPut("{quizId}")]
    [Authorize(Policy = "InstructorOrAdmin")]
    public async Task<IActionResult> UpdateQuiz(int quizId, [FromBody] CreateQuizRequest request)
    {
        var quiz = await _quizService.UpdateQuizAsync(quizId, request);
        if (quiz == null)
            return NotFound(ApiResponse<QuizDto>.FailureResponse("Quiz not found"));
        return Ok(ApiResponse<QuizDto>.SuccessResponse(quiz, "Quiz updated"));
    }

    [HttpDelete("{quizId}")]
    [Authorize(Policy = "InstructorOrAdmin")]
    public async Task<IActionResult> DeleteQuiz(int quizId)
    {
        var result = await _quizService.DeleteQuizAsync(quizId);
        if (!result)
            return NotFound(ApiResponse<bool>.FailureResponse("Quiz not found"));
        return Ok(ApiResponse<bool>.SuccessResponse(true, "Quiz deleted"));
    }

    [HttpPost("{quizId}/submit")]
    [ProducesResponseType(typeof(ApiResponse<QuizResultDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SubmitQuiz(int quizId, [FromBody] SubmitQuizRequest request)
    {
        request.QuizId = quizId;
        var result = await _quizService.SubmitQuizAsync(GetUserId(), request);
        return Ok(ApiResponse<QuizResultDto>.SuccessResponse(result, "Quiz submitted"));
    }

    [HttpGet("{quizId}/attempts")]
    [ProducesResponseType(typeof(ApiResponse<List<QuizAttemptDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyAttempts(int quizId)
    {
        var attempts = await _quizService.GetUserAttemptsAsync(GetUserId(), quizId);
        return Ok(ApiResponse<List<QuizAttemptDto>>.SuccessResponse(attempts));
    }

    [HttpGet("attempts/{attemptId}/result")]
    [ProducesResponseType(typeof(ApiResponse<QuizResultDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAttemptResult(int attemptId)
    {
        var result = await _quizService.GetAttemptResultAsync(attemptId);
        if (result == null)
            return NotFound(ApiResponse<QuizResultDto>.FailureResponse("Attempt not found"));
        return Ok(ApiResponse<QuizResultDto>.SuccessResponse(result));
    }
}
